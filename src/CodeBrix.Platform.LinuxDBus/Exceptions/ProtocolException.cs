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
/// Exception thrown when the peer gives an unexpected response.
/// </summary>
[Obsolete("Use DBusUnexpectedValueException instead.")]
public class ProtocolException : DBusUnexpectedValueException
{
    /// <summary>
    /// Initializes a new instance of the ProtocolException class.
    /// </summary>
    /// <param name="message">The error message describing the error .</param>
    public ProtocolException(string message) : base(message)
    { }
}
