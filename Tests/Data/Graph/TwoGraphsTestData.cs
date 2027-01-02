using Graphs.NET.Core;

namespace Tests.Data
{
	public class TwoGraphsTestData : TheoryData<Graph, Graph, ExpectedGraph, ExpectedGraph>
	{
		public TwoGraphsTestData ()
		{
			GraphTestData graphs = new();
			foreach ( TheoryDataRow<Graph, ExpectedGraph> row in graphs )
			{
				foreach ( TheoryDataRow<Graph, ExpectedGraph> column in graphs )
				{
					Add(row.Data.Item1, column.Data.Item1, row.Data.Item2, column.Data.Item2);
				}
			}
		}
	}
}
