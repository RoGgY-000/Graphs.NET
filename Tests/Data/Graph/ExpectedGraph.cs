using Graphs.NET.Core;

namespace Tests.Data
{
	public class ExpectedGraph : IEquatable<ExpectedGraph>
	{
		public int ArcCount { get; set; }
		public int VertexCount { get; set; }
		public float AverageVertexDegree { get; set; }
		public int DuplicateArcCount { get; set; }
		public bool IsAcyclic { get; set; }
		public int ReflexiveArcsCount { get; set; }
		public Dictionary<int, int[]> VerticesAndArcs { get; set; } = [];

		public ExpectedGraph () { }

		public ExpectedGraph (Graph graph)
		{
			ArcCount = graph.ArcCount;
			VertexCount = graph.VertexCount;
			AverageVertexDegree = graph.AverageVertexDegree;
			DuplicateArcCount = graph.DuplicateArcCount;
			IsAcyclic = graph.IsAcyclic;
			ReflexiveArcsCount = graph.ReflexiveArcCount;
			
			for ( int vertex = 0; vertex <= graph._maxVertexIndex; vertex++ )
			{
				if ( graph.HasVertex(vertex) )
				{
					VerticesAndArcs.Add(vertex, graph.GetNeighbors(vertex).ToArray());
				}
			}
		}

		public override bool Equals (object? obj)
		{
			return Equals(obj as ExpectedGraph);
		}

		public bool Equals (ExpectedGraph? other)
		{
			if ( other is null
				|| ArcCount != other.ArcCount
				|| VertexCount != other.VertexCount
				|| AverageVertexDegree != other.AverageVertexDegree
				|| DuplicateArcCount != other.DuplicateArcCount
				|| IsAcyclic != other.IsAcyclic
				|| ReflexiveArcsCount != other.ReflexiveArcsCount
				|| VerticesAndArcs.Count != other.VerticesAndArcs.Count )
			{
				return false;
			}

			foreach ( (int vertex, int[]? neighbors) in VerticesAndArcs )
			{
				if ( !other.VerticesAndArcs.TryGetValue(vertex, out int[]? otherNeighbors)
					|| !neighbors.AsSpan().SequenceEqual(otherNeighbors) )
				{
					return false;
				}
			}

			return true;
		}

		public static bool operator == (ExpectedGraph? left, ExpectedGraph? right)
		{
			return left is null ? right is null : left.Equals(right);
		}

		public static bool operator != (ExpectedGraph? left, ExpectedGraph? right)
		{
			return !(left == right);
		}
	}
}
