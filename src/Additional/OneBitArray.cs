using System.Numerics;
using System.Runtime.CompilerServices;

namespace Graphs.NET.Additional
{
	internal class OneBitArray
	{
		internal readonly int[] _array;

		public static readonly OneBitArray Empty = new(0);

		public int Length { get; private set; }

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public OneBitArray (int length)
		{
			_array = new int[GetRequiredLengthFor(length)];
			Length = length;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public OneBitArray (OneBitArray other, int length)
		{
			Length = length;
			int intLength = GetRequiredLengthFor(length);
			_array = new int[intLength];
			other._array.AsSpan(0, intLength).CopyTo(_array.AsSpan());
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetRequiredLengthFor (int itemCount) => (itemCount + 31) >> 5;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Resize (ref OneBitArray array, int newCapacity)
		{
			if ( array == null )
			{
				array = newCapacity == 0 ? Empty : new OneBitArray(newCapacity);
			}
			else if ( array.Length < newCapacity )
			{
				OneBitArray newArray = new(newCapacity);
				array.CopyTo(newArray);
				array = newArray;
			}
		}

		public int this[int index]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				int intIndex = index >> 5;
				int bitOffset = index & 31;
				return (_array[intIndex] >> bitOffset) & 1;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				int intIndex = index >> 5;
				int bitOffset = index & 31;
				int clearingMask = ~(1 << bitOffset);
				_array[intIndex] = (_array[intIndex] & clearingMask) | (value << bitOffset);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Span<int> AsSpan ()
		{
			return _array.AsSpan();
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool SequenceEqual (OneBitArray other)
		{
			return _array.SequenceEqual(other._array);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void CopyTo (OneBitArray other)
		{
			_array.AsSpan().CopyTo(other._array.AsSpan());
		}
	}
}
