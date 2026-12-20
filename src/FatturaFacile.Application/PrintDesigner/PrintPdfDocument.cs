// <copyright file="PrintPdfDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// The numbered objects of a PDF 1.4 file and its cross-reference table. The object bodies are Latin-1 text; a stream carries its own bytes, so
/// pictures and embedded files can be written beside the text of the pages.
/// </summary>
public sealed class PrintPdfDocument
{
    private readonly List<byte[]> _objects = [];

    /// <summary>Reserves the number of an object whose body is written later.</summary>
    /// <returns>The number of the object, from 1.</returns>
    public int Reserve()
    {
        _objects.Add([]);
        return _objects.Count;
    }

    /// <summary>Adds an object.</summary>
    /// <param name="body">The text of the object.</param>
    /// <returns>The number of the object.</returns>
    public int Add(string body)
    {
        ArgumentNullException.ThrowIfNull(body);
        _objects.Add(Encoding.Latin1.GetBytes(body));
        return _objects.Count;
    }

    /// <summary>Writes the body of a reserved object.</summary>
    /// <param name="id">The number of the object.</param>
    /// <param name="body">The text of the object.</param>
    public void Set(int id, string body)
    {
        ArgumentNullException.ThrowIfNull(body);
        _objects[id - 1] = Encoding.Latin1.GetBytes(body);
    }

    /// <summary>Adds a stream object.</summary>
    /// <param name="entries">The entries of the stream dictionary besides /Length, for example /Type /XObject.</param>
    /// <param name="data">The bytes of the stream.</param>
    /// <returns>The number of the object.</returns>
    public int AddStream(string entries, ReadOnlySpan<byte> data)
    {
        ArgumentNullException.ThrowIfNull(entries);
        var head = Encoding.Latin1.GetBytes(string.Create(CultureInfo.InvariantCulture, $"<< {entries} /Length {data.Length} >>\nstream\n"));
        var tail = Encoding.Latin1.GetBytes("\nendstream");
        var body = new byte[head.Length + data.Length + tail.Length];
        head.CopyTo(body, 0);
        data.CopyTo(body.AsSpan(head.Length));
        tail.CopyTo(body, head.Length + data.Length);
        _objects.Add(body);
        return _objects.Count;
    }

    /// <summary>Writes the file.</summary>
    /// <param name="rootId">The number of the catalog object.</param>
    /// <returns>The bytes of the PDF file.</returns>
    public byte[] Build(int rootId)
    {
        using var output = new MemoryStream();
        Write(output, "%PDF-1.4\n%âãÏÓ\n");
        var offsets = new List<long>(_objects.Count);
        for (var index = 0; index < _objects.Count; index++)
        {
            offsets.Add(output.Position);
            Write(output, string.Create(CultureInfo.InvariantCulture, $"{index + 1} 0 obj\n"));
            output.Write(_objects[index]);
            Write(output, "\nendobj\n");
        }

        var xref = output.Position;
        var table = new StringBuilder();
        _ = table.Append(CultureInfo.InvariantCulture, $"xref\n0 {_objects.Count + 1}\n0000000000 65535 f \n");
        foreach (var offset in offsets)
        {
            _ = table.Append(CultureInfo.InvariantCulture, $"{offset:0000000000} 00000 n \n");
        }

        _ = table.Append(CultureInfo.InvariantCulture, $"trailer\n<< /Size {_objects.Count + 1} /Root {rootId} 0 R >>\nstartxref\n{xref}\n%%EOF\n");
        Write(output, table.ToString());
        return output.ToArray();
    }

    private static void Write(Stream output, string text) => output.Write(Encoding.Latin1.GetBytes(text));
}
