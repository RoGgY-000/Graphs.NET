using Graphs.NET.Additional;

namespace Tests.Graphs.NET.Additional
{
	public class OneBitArrayTests
	{
		[Fact]
		public void Length_OneBitArrayTest ()
		{
			for ( int i = 0; i < 100; i++ )
			{
				OneBitArray oneBitArray = new(i);
				Assert.Equal(i, oneBitArray.Length);
			}
		}

		[Fact]
		public void ReadingZero_OneBitArrayTest ()
		{
			OneBitArray oneBitArray = new(100);

			for ( int i = 0; i < oneBitArray.Length; i++ )
			{
				Assert.Equal(0, oneBitArray[i]);
			}
		}

		[Fact]
		public void WritingOneInPlace_OneBitArrayTest ()
		{
			OneBitArray oneBitArray = new(100);

			for ( int i = 0; i < oneBitArray.Length; i++ )
			{
				oneBitArray[i] = 1;
				Assert.Equal(1, oneBitArray[i]);
			}
		}

		[Fact]
		public void WritingOne_OneBitArrayTest ()
		{
			OneBitArray oneBitArray = new(100);

			for ( int i = 0; i < oneBitArray.Length; i++ )
			{
				oneBitArray[i] = 1;
			}
			for ( int i = 0; i < oneBitArray.Length; i++ )
			{
				Assert.Equal(1, oneBitArray[i]);
			}
		}

		[Fact]
		public void WritingZero_OneBitArrayTest ()
		{
			OneBitArray oneBitArray = new(100);

			for ( int i = 0; i < oneBitArray.Length; i++ )
			{
				oneBitArray[i] = 1;
			}
			for ( int i = 0; i < oneBitArray.Length; i++ )
			{
				oneBitArray[i] = 0;
			}
			for ( int i = 0; i < oneBitArray.Length; i++ )
			{
				Assert.Equal(0, oneBitArray[i]);
			}
		}

		[Fact]
		public void WritingOnesAndZeros_OneBitArrayTest ()
		{
			OneBitArray oneBitArray = new(100);

			for ( int i = 0; i < oneBitArray.Length; i++ )
			{
				oneBitArray[i] = i & 1;
			}
			for ( int i = 0; i < oneBitArray.Length; i++ )
			{
				Assert.Equal(i & 1, oneBitArray[i]);
			}
		}

		[Fact]
		public void Resize_OneBitArrayTest ()
		{
			OneBitArray arr = null;

			OneBitArray.Resize(ref arr, 0);
			Assert.True(ReferenceEquals(OneBitArray.Empty, arr));

			OneBitArray.Resize(ref arr, 1);
			Assert.Equal(1, arr.Length);

			for ( int length = 2; length < 100; length++ )
			{
				arr[length - 2] = 1;
				OneBitArray.Resize(ref arr, length);
				Assert.Equal(length, arr.Length);
				Assert.Equal(1, arr[length - 2]);
			}
		}

		[Fact]
		public void AsSpan_OneBitArrayTest ()
		{
			OneBitArray arr = OneBitArray.Empty;
			for ( int length = 1; length < 100; length++ )
			{
				OneBitArray.Resize(ref arr, length);
				Span<int> span = arr.AsSpan();
				Assert.Equal(arr._array.Length, span.Length);
				Assert.True(arr._array.SequenceEqual(span));
				arr[length - 1] = 1;
			}
		}

		[Fact]
		public void SequenceEqual_OneBitArrayTest ()
		{
			OneBitArray arr1 = OneBitArray.Empty;
			OneBitArray arr2 = OneBitArray.Empty;
			OneBitArray arr3 = OneBitArray.Empty;
			for ( int length = 1; length < 100; length++ )
			{
				OneBitArray.Resize(ref arr1, length);
				OneBitArray.Resize(ref arr2, length);
				OneBitArray.Resize(ref arr3, length);

				arr1[length - 1] = length % 2;
				arr2[length - 1] = length % 2;
				arr3[length - 1] = length % 2 == 1 ? 0 : 1;

				Assert.True(arr1.SequenceEqual(arr2));
				Assert.False(arr1.SequenceEqual(arr3));
			}
		}
	}
}
