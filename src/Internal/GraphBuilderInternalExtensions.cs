using Graphs.NET.Core;

namespace Graphs.NET.Internal
{
	/// <summary>
	/// Provides low-level extension methods for direct read-only access to the internal Forward Star buffers of a <see cref="GraphBuilder"/>.
	/// </summary>
	public static class GraphBuilderInternalExtensions
	{
		/// <summary>
		/// Returns a read-only span over the internal array storing the head arc indices for each vertex in the <paramref name="builder"/>.
		/// </summary>
		/// <param name="builder">The source <see cref="GraphBuilder"/> instance.</param>
		/// <returns>A <see cref="ReadOnlySpan{T}"/> representing the internal <c>_tails</c> array.</returns>
		public static ReadOnlySpan<int> GetTails (this GraphBuilder builder)
		{
			return builder._tails;
		}

		/// <summary>
		/// Returns a read-only span over the internal array linking consecutive outgoing arcs or free-list slots in the <paramref name="builder"/>.
		/// </summary>
		/// <param name="builder">The source <see cref="GraphBuilder"/> instance.</param>
		/// <returns>A <see cref="ReadOnlySpan{T}"/> representing the internal <c>_nexts</c> array.</returns>
		public static ReadOnlySpan<int> GetNexts (this GraphBuilder builder)
		{
			return builder._nexts;
		}

		/// <summary>
		/// Returns a read-only span over the internal array storing target vertex indices for each arc slot in the <paramref name="builder"/>.
		/// </summary>
		/// <param name="builder">The source <see cref="GraphBuilder"/> instance.</param>
		/// <returns>A <see cref="ReadOnlySpan{T}"/> representing the internal <c>_targets</c> array.</returns>
		public static ReadOnlySpan<int> GetTargets (this GraphBuilder builder)
		{
			return builder._targets;
		}

		/// <summary>
		/// Returns a read-only span over the internal bit array representing active vertices in the <paramref name="builder"/>.
		/// </summary>
		/// <param name="builder">The source <see cref="GraphBuilder"/> instance.</param>
		/// <returns>A <see cref="ReadOnlySpan{T}"/> of packed 32-bit integers storing the active vertex bitmask.</returns>
		public static ReadOnlySpan<int> GetActiveVerticesBitArray (this GraphBuilder builder)
		{
			return builder._activeVertices.AsSpan();
		}
	}
}
