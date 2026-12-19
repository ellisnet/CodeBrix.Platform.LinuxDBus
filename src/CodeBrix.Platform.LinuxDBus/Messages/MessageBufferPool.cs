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

class MessageBufferPool
{
    private const int MinimumSpanLength = 512;

    public static readonly MessageBufferPool Shared = new MessageBufferPool(Environment.ProcessorCount * 2);

    private readonly int _maxSize;
    private readonly Lock _gate = new();
    private readonly Stack<MessageBuffer> _pool = new Stack<MessageBuffer>();

    internal MessageBufferPool(int maxSize)
    {
        _maxSize = maxSize;
    }

    public MessageBuffer Rent()
    {
        lock (_gate)
        {
            if (_pool.Count > 0)
            {
                return _pool.Pop();
            }
        }

        var sequence = new Sequence<byte>(ArrayPool<byte>.Shared) { MinimumSpanLength = MinimumSpanLength };

        return new MessageBuffer(this, sequence);
    }

    internal void Return(MessageBuffer value)
    {
        lock (_gate)
        {
            if (_pool.Count < _maxSize)
            {
                _pool.Push(value);
            }
        }
    }
}
