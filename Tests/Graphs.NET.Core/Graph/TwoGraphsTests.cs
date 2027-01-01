using Graphs.NET.Core;
using Tests.Data;

namespace Tests.Graphs.NET.Core
{
	public class TwoGraphsTests
	{
		[Theory]
		[ClassData<TwoGraphsTestData>]
		public void EqualityTests (Graph graph1, Graph graph2, ExpectedGraph expected1, ExpectedGraph expected2)
		{
			Assert.Equal(expected1.Equals(expected2), graph1.Equals(graph2));
			Assert.Equal(expected1 == expected2, graph1 == graph2);
			Assert.Equal(expected1 != expected2, graph1 != graph2);
			Assert.Equal(expected1.Equals((object) expected2), graph1.Equals((object) graph2));
		}
	}
}
