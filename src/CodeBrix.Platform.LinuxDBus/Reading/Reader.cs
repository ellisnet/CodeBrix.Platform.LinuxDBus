using System;
using System.Buffers;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Nerdbank.Streams;

namespace CodeBrix.Platform.LinuxDBus; //was previously: Tmds.DBus.Protocol;

/// <summary>
/// Provides methods for reading a D-Bus message.
/// </summary>
public ref partial struct Reader
{
    private readonly bool _isBigEndian;
    private readonly UnixFdCollection _handles;
    private readonly int _handleCount;
    private SequenceReader<byte> _reader;

    internal ReadOnlySequence<byte> UnreadSequence => _reader.Sequence.Slice(_reader.Position);

    internal void Advance(long count)
    {
        if (_reader.Remaining < count)
        {
            ThrowHelper.ThrowReaderUnexpectedEndOfData();
        }
        _reader.Advance(count);
    }

    internal Reader(bool isBigEndian, ReadOnlySequence<byte> sequence) : this(isBigEndian, sequence, handles: null, 0) { }

    internal Reader(bool isBigEndian, ReadOnlySequence<byte> sequence, UnixFdCollection handles, int handleCount)
    {
        _reader = new(sequence);

        _isBigEndian = isBigEndian;
        _handles = handles;
        _handleCount = handleCount;
    }

    /// <summary>
    /// Aligns the reader to a struct boundary.
    /// </summary>
    public void AlignStruct()
        => AlignReader(ProtocolConstants.StructAlignment);

    private void AlignReader(int alignment)
    {
        long pad = ProtocolConstants.GetPadding((int)_reader.Consumed, alignment);
        if (pad != 0)
        {
            Advance(pad);
        }
    }

    /// <summary>
    /// Reads the start of an array and returns a position for detecting the end.
    /// </summary>
    /// <param name="elementType">The type of array elements.</param>
    public ArrayEnd ReadArrayStart(DBusType elementType)
        => ReadArrayStart(ProtocolConstants.GetTypeAlignment(elementType));

    internal ArrayEnd ReadArrayStart(int alignment)
    {
        uint arrayLength = ReadUInt32();
        if (arrayLength > ProtocolConstants.MaxArrayLength)
        {
            ThrowHelper.ThrowReaderArrayLengthExceeded(arrayLength);
        }
        AlignReader(alignment);
        if (_reader.Remaining < arrayLength)
        {
            ThrowHelper.ThrowReaderUnexpectedEndOfData();
        }
        int endOfArray = (int)(_reader.Consumed + arrayLength);
        return new ArrayEnd(alignment, endOfArray);
    }

    /// <summary>
    /// Checks if there are more elements to read in the array.
    /// </summary>
    /// <param name="iterator">The <see cref="ArrayEnd"/> iterator returned by <see cref="ReadArrayStart(DBusType)"/>.</param>
    /// <returns><see langword="true"/> if there are more elements to read; otherwise, <see langword="false"/>.</returns>
    public bool HasNext(ArrayEnd iterator)
    {
        int consumed = (int)_reader.Consumed;
        int nextElement = ProtocolConstants.Align(consumed, iterator.Alignment);
        if (nextElement >= iterator.EndOfArray)
        {
            return false;
        }
        int advance = nextElement - consumed;
        if (advance != 0)
        {
            _reader.Advance(advance); // array bounds validated in ReadArrayStart
        }
        return true;
    }

    /// <summary>
    /// Skips to the end of the array.
    /// </summary>
    /// <param name="end">The <see cref="ArrayEnd"/> iterator returned by <see cref="ReadArrayStart(DBusType)"/>.</param>
    public void SkipTo(ArrayEnd end)
    {
        int advance = end.EndOfArray - (int)_reader.Consumed;
        _reader.Advance(advance); // array bounds validated in ReadArrayStart
    }
}

/// <summary>
/// Represents the end position of an array being read.
/// </summary>
public ref struct ArrayEnd
{
    internal readonly int Alignment;
    internal readonly int EndOfArray;

    internal ArrayEnd(int alignment, int endOfArray)
    {
        Alignment = alignment;
        EndOfArray = endOfArray;
    }
}
