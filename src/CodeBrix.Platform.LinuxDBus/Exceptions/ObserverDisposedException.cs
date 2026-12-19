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

sealed class ObserverDisposedException : ObjectDisposedException
{
    public ObserverDisposedException() : base("CodeBrix.Platform.LinuxDBus.Observer") //was previously: base("Tmds.DBus.Protocol.Observer")
    { }
}
