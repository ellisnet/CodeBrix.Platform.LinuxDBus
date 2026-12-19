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
/// Provides D-Bus addresses for the system and session bus.
/// </summary>
[Obsolete("Use DBusAddress instead.")]
public static class Address
{
    /// <summary>
    /// Gets the D-Bus system bus address.
    /// </summary>
    public static string System
        => DBusAddress.System;

    /// <summary>
    /// Gets the D-Bus session bus address.
    /// </summary>
    public static string Session
        => DBusAddress.Session;
}
