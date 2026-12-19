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

#pragma warning disable CS0618 // the library uses its own [Obsolete] legacy API, kept for 0.21.3 compatibility

public ref partial struct MessageWriter
{
    /// <summary>Write Variant.</summary>
    public void WriteVariant(Variant value)
    {
        value.WriteTo(ref this);
    }

    /// <summary>
    /// Writes a variant.
    /// </summary>
    /// <param name="value">The variant value to write.</param>
    public void WriteVariant(VariantValue value)
    {
        value.WriteVariantTo(ref this);
    }
}
