using System;
using System.IO;
using System.Runtime.InteropServices;

// CleanEDI v1.0.0 — .NET 8 P/Invoke Integration Example
// Download native library from: https://renderlabels.com/cleanedi/cleanedi-sdk-1.0.0.zip
class Program
{
    [DllImport("cleanedi_ffi", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr cleanedi_parse_json([MarshalAs(UnmanagedType.LPUTF8Str)] string input);

    static void Main()
    {
        string samplePath = Path.Combine("samples", "inputs", "sample_desadv.edi");
        Console.WriteLine("CleanEDI v1.0.0 (.NET 8 Demo)");
        Console.WriteLine($"Synthetic fixture: {samplePath} (exists={File.Exists(samplePath)})");
        Console.WriteLine("Docs: https://renderlabels.com/cleanedi/manual.html");
    }
}
