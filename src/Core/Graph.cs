using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Graphs.NET.Additional;
using Graphs.NET.Algorithms;

namespace Graphs.NET.Core
{
	/// <summary>
	/// Represents an immutable, cache-friendly directed graph stored in Compressed Sparse Row (CSR) format.
	/// </summary>
	public class Graph : IEquatable<Graph>
	{
		internal byte _isAcyclic = 0; // 0 - not calculated, 1 - false, 2 - true
		internal bool _isHashCodeCalculated = false;

		internal readonly OneBitArray _activeVertices;
		internal readonly int _maxVertexIndex;
		internal int _hashCode;
		internal readonly int[] _offsets;
		internal readonly int[] _targets;
		private protected readonly GraphBuildingOptionsFixed _options;

		/// <summary>
		/// Gets a singleton empty <see cref="Graph"/> instance containing zero vertices and arcs.
		/// </summary>
		public static Graph Empty { get; } = new(0, -1, 0, [0], [], OneBitArray.Empty, GraphBuildingOptions.Default);

		/// <summary>
		/// Gets the total number of directed arcs in the graph.
		/// </summary>
		public int ArcCount { get; }

		/// <summary>
		/// Gets the total number of active vertices in the graph.
		/// </summary>
		public int VertexCount { get; }

		/// <summary>
		/// Gets a value indicating whether duplicate parallel arcs were allowed when building the graph.
		/// </summary>
		public bool IsAllowingDuplicateArcs => _options.enableDuplicateArcs;

		/// <summary>
		/// Gets a value indicating whether reflexive arcs (self-loops) were allowed when building the graph.
		/// </summary>
		public bool IsAllowingReflexiveArcs => _options.enableReflexiveArcs;

		/// <summary>
		/// Gets the average total degree (in-degree + out-degree) per vertex, computed lazily and cached.
		/// </summary>
		public float AverageVertexDegree
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get => field > -1 ? field : field = CalculateAverageVertexDegree();
		} = -1f;

		/// <summary>
		/// Gets the number of duplicate parallel arcs in the graph, computed lazily and cached.
		/// </summary>
		public int DuplicateArcCount
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get => field > -1 ? field : field = CalculateDuplicateArcCount();
		} = -1;

		/// <summary>
		/// Gets a value indicating whether the directed graph contains no cycles, computed lazily and cached.
		/// </summary>
		public bool IsAcyclic
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				if ( _isAcyclic > 0 )
				{
					return _isAcyclic == 2;
				}
				bool isAcyclic = GraphAlgorithmsExtensions.CalculateIsAcyclic(this);
				_isAcyclic = isAcyclic ? (byte) 2 : (byte) 1;
				return isAcyclic;
			}
		}

		/// <summary>
		/// Gets the number of reflexive arcs (self-loops) in the graph, computed lazily and cached.
		/// </summary>
		public int ReflexiveArcCount
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get => field > -1 ? field : field = CalculateReflexiveArcCount();
		} = -1;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal Graph (int vertexCount, int maxVertexIndex, int arcCount, int[] offsets, int[] targets, OneBitArray _active, GraphBuildingOptionsFixed options)
		{
			VertexCount = vertexCount;
			ArcCount = arcCount;

			_offsets = offsets;
			_targets = targets;

			_activeVertices = _active;

			_options = options;

			_maxVertexIndex = maxVertexIndex;
		}

		/// <summary>
		/// Determines whether the specified <see cref="Graph"/> instances are index-equal using <see cref="Equals(Graph?)"/> method.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator == (Graph? left, Graph? right)
		{
			return left is null ? right is null : left.Equals(right);
		}

		/// <summary>
		/// Determines whether the specified <see cref="Graph"/> instances are not index-equal using <see cref="Equals(Graph?)"/> method.
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator != (Graph? left, Graph? right)
		{
			return !(left == right);
		}

		/// <inheritdoc/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override bool Equals (object? obj)
		{
			return Equals(obj as Graph);
		}

		/// <inheritdoc/>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override int GetHashCode ()
		{
			if ( Volatile.Read(ref _isHashCodeCalculated) )
			{
				return _hashCode;
			}
			HashCode hash = new();
			hash.Add(VertexCount);
			hash.Add(ArcCount);
			hash.Add(_maxVertexIndex);
			if ( VertexCount > 0 )
			{
				hash.AddBytes(MemoryMarshal.AsBytes(_offsets.AsSpan()));
				hash.AddBytes(MemoryMarshal.AsBytes(_activeVertices.AsSpan()));
			}
			if ( ArcCount > 0 )
			{
				hash.AddBytes(MemoryMarshal.AsBytes(_targets.AsSpan()));
			}
			_hashCode = hash.ToHashCode();
			Volatile.Write(ref _isHashCodeCalculated, true);
			return _hashCode;
		}

		/// <summary>
		/// Determines whether the specified <see cref="Graph"/> is index-equal to the current <see cref="Graph"/>.
		/// For example, if current graph is "0->1->2" : for <paramref name="other"/> "0->1->2" it will return <see langword="true"/>, but for <paramref name="other"/> "1->2->3" it will return <see langword="false"/>!
		/// </summary>
		/// <param name="other">The <see cref="Graph"/> to compare with the current <see cref="Graph"/>.</param>
		/// <returns><see langword="true"/>, if <paramref name="other"/> is equal to the current <see cref="Graph"/> instance. Otherwise, false.</returns>
		public bool Equals (Graph? other)
		{
			if ( other == null )
			{
				return false;
			}
			if ( ReferenceEquals(this, other) )
			{
				return true;
			}
			if ( ArcCount != other.ArcCount 
				|| VertexCount != other.VertexCount 
				|| _maxVertexIndex != other._maxVertexIndex )
			{
				return false;
			}
			if ( (AverageVertexDegree > -1 && other.AverageVertexDegree > -1
					&& AverageVertexDegree != other.AverageVertexDegree)
				|| (DuplicateArcCount > -1 && other.DuplicateArcCount > -1
					&& DuplicateArcCount != other.DuplicateArcCount)
				|| (ReflexiveArcCount > -1 && other.ReflexiveArcCount > -1
					&& ReflexiveArcCount != other.ReflexiveArcCount) )
			{
				return false;
			}
			if ( _isAcyclic > 0 && other._isAcyclic > 0
				&& _isAcyclic != other._isAcyclic )
			{
				return false;
			}

			return _activeVertices.SequenceEqual(other._activeVertices)
				&& _offsets.SequenceEqual(other._offsets)
				&& _targets.SequenceEqual(other._targets);
		}

		/// <summary>
		/// Returns a read-only span of sorted target vertex indices adjacent to <paramref name="vertex"/>. Time complexity: O(1).
		/// </summary>
		/// <param name="vertex">The source vertex index.</param>
		/// <returns>A sorted <see cref="ReadOnlySpan{T}"/> of adjacent target vertex indices.</returns>
		/// <exception cref="ArgumentOutOfRangeException">
		/// Thrown when <paramref name="vertex"/> is negative, exceeds the maximum vertex index, or does not exist in the graph.
		/// </exception>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ReadOnlySpan<int> GetNeighbors (int vertex)
		{
			ArgumentOutOfRangeException.ThrowIfNegative(vertex);
			ArgumentOutOfRangeException.ThrowIfGreaterThan(vertex, _maxVertexIndex);

			return HasVertexUnckecked(vertex)
				? _targets.AsSpan(_offsets[vertex], _offsets[vertex + 1] - _offsets[vertex])
				: throw new ArgumentOutOfRangeException(nameof(vertex), "The vertex does not exists in the graph");
		}

		/// <summary>
		/// Determines whether a directed arc exists from <paramref name="from"/> to <paramref name="to"/>. Time complexity: O(log(deg(from))).
		/// </summary>
		/// <param name="from">The source vertex index.</param>
		/// <param name="to">The target vertex index.</param>
		/// <returns><see langword="true"/> if the arc exists; otherwise, <see langword="false"/>.</returns>
		/// <exception cref="ArgumentOutOfRangeException">
		/// Thrown when <paramref name="from"/> or <paramref name="to"/> is negative or exceeds the maximum vertex index.
		/// </exception>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool HasArc (int from, int to)
		{
			ArgumentOutOfRangeException.ThrowIfNegative(from);
			ArgumentOutOfRangeException.ThrowIfGreaterThan(from, _maxVertexIndex);
			ArgumentOutOfRangeException.ThrowIfNegative(to);
			ArgumentOutOfRangeException.ThrowIfGreaterThan(to, _maxVertexIndex);

			return HasVertexUnckecked(from)
				&& HasVertexUnckecked(to)
				&& _targets.AsSpan(_offsets[from], _offsets[from + 1] - _offsets[from]).BinarySearch(to) >= 0;
		}

		/// <summary>
		/// Determines whether a vertex with the specified index exists in the graph. Time complexity: O(1).
		/// </summary>
		/// <param name="vertex">The vertex index to check.</param>
		/// <returns><see langword="true"/> if the vertex is active; otherwise, <see langword="false"/>.</returns>
		/// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="vertex"/> is negative.</exception>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool HasVertex (int vertex)
		{
			ArgumentOutOfRangeException.ThrowIfNegative(vertex);

			return vertex <= _maxVertexIndex && HasVertexUnckecked(vertex);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal ReadOnlySpan<int> GetNeighborsUnckecked (int vertex)
		{
			return _targets.AsSpan(_offsets[vertex], _offsets[vertex + 1] - _offsets[vertex]);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal bool HasArcUnckecked (int from, int to)
		{
			return HasVertexUnckecked(from)
				&& HasVertexUnckecked(to)
				&& _targets.AsSpan(_offsets[from], _offsets[from + 1] - _offsets[from]).BinarySearch(to) >= 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal bool HasVertexUnckecked (int vertex)
		{
			return _activeVertices[vertex] == 1;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private float CalculateAverageVertexDegree ()
		{
			return VertexCount == 0 ? 0f : 2f * ArcCount / VertexCount;
		}

		private int CalculateDuplicateArcCount ()
		{
			if ( !_options.enableDuplicateArcs || ArcCount < 2 )
			{
				return 0;
			}

			int res = 0;
			for ( int vertex = 0; vertex <= _maxVertexIndex; vertex++ )
			{
				if ( HasVertexUnckecked(vertex) )
				{
					int currentNeighbor = -1;
					ReadOnlySpan<int> neighbors = GetNeighborsUnckecked(vertex);
					foreach ( int neighbor in neighbors )
					{
						if ( currentNeighbor != neighbor )
						{
							currentNeighbor = neighbor;
						}
						else
						{
							res++;
						}
					}
				}
			}
			return res;
		}

		private int CalculateReflexiveArcCount ()
		{
			if ( !_options.enableReflexiveArcs || ArcCount == 0 )
			{
				return 0;
			}

			int res = 0;
			for ( int vertex = 0; vertex <= _maxVertexIndex; vertex++ )
			{
				if ( HasVertexUnckecked(vertex) )
				{
					ReadOnlySpan<int> neighbors = GetNeighborsUnckecked(vertex);
					int firstReflexiveOccuredIndex = neighbors.BinarySearch(vertex);
					
					if ( firstReflexiveOccuredIndex >= 0 )
					{
						while ( firstReflexiveOccuredIndex > 0
							&& neighbors[firstReflexiveOccuredIndex - 1] == vertex )
						{
							firstReflexiveOccuredIndex--;
						}
						ReadOnlySpan<int> startsWithReflexive = neighbors.Slice(firstReflexiveOccuredIndex);
						int reflexiveCount = 0;
						while ( reflexiveCount < startsWithReflexive.Length
							&& startsWithReflexive[reflexiveCount] == vertex )
						{
							reflexiveCount++;
						}
						res += reflexiveCount;
					}
				}
			}
			return res;
		}
	}
}