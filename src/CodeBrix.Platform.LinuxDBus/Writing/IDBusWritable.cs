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
/// Internal interface that enables serializing composite types.
/// </summary>
public interface IDBusWritable
{
    /// <summary>
    /// Writes this instance to the specified message writer.
    /// </summary>
    /// <param name="writer">The message writer to write to.</param>
    void WriteTo(ref MessageWriter writer);
}
