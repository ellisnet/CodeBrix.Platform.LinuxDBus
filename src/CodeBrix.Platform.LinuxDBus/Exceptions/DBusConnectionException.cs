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
/// Base exception class for D-Bus connection-related exceptions.
/// </summary>
public class DBusConnectionException : DBusExceptionBase
{
    /// <summary>
    /// Initializes a new instance of the DBusConnectionException class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public DBusConnectionException(string message) : base(message)
    { }

    /// <summary>
    /// Initializes a new instance of the DBusConnectionException class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception that caused this exception.</param>
    public DBusConnectionException(string message, Exception innerException) : base(message, innerException)
    { }
}
