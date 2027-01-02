using Graphs.NET.Core;

namespace Graphs.NET.Internal
{
	/// <summary>
	/// Provides low-level extension methods for direct read-only access to the internal Compressed Sparse Row (CSR) buffers of a <see cref="Graph"/>.
	/// </summary>
	public static class GraphInternalExtensions
	{
		/// <summary>
		/// Returns a read-only span over the internal CSR offsets array of the <paramref name="graph"/>.
		/// </summary>
		/// <param name="graph">The source <see cref="Graph"/> instance.</param>
		/// <returns>A <see cref="ReadOnlySpan{T}"/> representing the internal <c>_offsets</c> array.</returns>
		public static ReadOnlySpan<int> GetOffsets (this Graph graph)
		{
			return graph._offsets;
		}

		/// <summary>
		/// Returns a read-only span over the internal CSR targets array of the <paramref name="graph"/>.
		/// </summary>
		/// <param name="graph">The source <see cref="Graph"/> instance.</param>
		/// <returns>A <see cref="ReadOnlySpan{T}"/> representing the internal <c>_targets</c> array.</returns>
		public static ReadOnlySpan<int> GetTargets (this Graph graph)
		{
			return graph._targets;
		}

		/// <summary>
		/// Returns a read-only span over the internal bit array representing active vertices of the <paramref name="graph"/>.
		/// </summary>
		/// <param name="graph">The source <see cref="Graph"/> instance.</param>
		/// <returns>A <see cref="ReadOnlySpan{T}"/> of packed 32-bit integers storing the active vertex bitmask.</returns>
		public static ReadOnlySpan<int> GetActiveVerticesBitArray (this Graph graph)
		{
			return graph._activeVertices.AsSpan();
		}
	}
}
