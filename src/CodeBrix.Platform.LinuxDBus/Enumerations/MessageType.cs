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
/// Represents the type of a D-Bus message.
/// </summary>
public enum MessageType : byte
{
    /// <summary>
    /// A method call message.
    /// </summary>
    MethodCall = 1,
    /// <summary>
    /// A method return message containing the result of a method call.
    /// </summary>
    MethodReturn = 2,
    /// <summary>
    /// An error message indicating a method call failure.
    /// </summary>
    Error = 3,
    /// <summary>
    /// A signal emission.
    /// </summary>
    Signal = 4
}
