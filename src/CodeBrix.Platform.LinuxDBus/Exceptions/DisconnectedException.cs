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
/// Exception thrown when an operation fails because the connection was disconnected.
/// </summary>
/// <remarks>
/// The <see cref="Exception.InnerException"/> indicates the reason for the disconnect.
/// </remarks>
[Obsolete("Use DBusConnectionClosedException instead.")]
public class DisconnectedException : DBusConnectionClosedException
{
    internal DisconnectedException(Exception innerException) : base(innerException.Message, innerException)
    { }

    internal DisconnectedException(string message) : base(message)
    { }
}
