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

interface IMethodHandlerDictionary
{
    void AddMethodHandlers(IReadOnlyList<IPathMethodHandler> methodHandlers);
    void AddMethodHandler(IPathMethodHandler methodHandler);
    void RemoveMethodHandler(string path);
    void RemoveMethodHandlers(IEnumerable<string> paths);
}
