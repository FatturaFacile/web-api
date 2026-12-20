// <copyright file="OcrPageBundler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;
using System.Globalization;
using System.Text;
using FatturaFacile.Application.DocumentManagement;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Joins the pictures of the pages of a document into one PDF file; the pictures are embedded as they are.</summary>
public static class OcrPageBundler
{
    private const double PointsPerPixel = 72d / 150d;
    private const int PngHeaderLength = 8;
    private const int PngChunkOverhead = 12;
    private const int PngHeaderChunkLength = 13;

    private static readonly byte[] StandaloneMarkers = [0xFF, 0x01, 0xD8];
    private static readonly byte[] NonFrameMarkers = [0xC4, 0xC8, 0xCC];

    /// <summary>Reads the size and the colour of a picture.</summary>
    /// <param name="page">The uploaded picture.</param>
    /// <param name="image">The picture, when it can be embedded.</param>
    /// <returns>True for a JPEG picture in grey or colour, and for a PNG picture of 8 bits per channel in grey or colour that is not interlaced.</returns>
    public static bool TryDescribe(DmsUpload page, out OcrPageImage? image)
    {
        ArgumentNullException.ThrowIfNull(page);
        var content = page.Content.Span;
        image = content.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]) ? DescribeJpeg(page.Content) : DescribePng(page.Content);
        return image is not null;
    }

    /// <summary>Builds the PDF file.</summary>
    /// <param name="pages">The pictures, one per page.</param>
    /// <returns>The PDF file.</returns>
    public static byte[] ToPdf(IReadOnlyList<OcrPageImage> pages)
    {
        ArgumentNullException.ThrowIfNull(pages);
        using var stream = new MemoryStream();
        var offsets = new List<long>();
        Write(stream, "%PDF-1.4\n");
        var kids = string.Join(' ', Enumerable.Range(0, pages.Count).Select(index => string.Create(CultureInfo.InvariantCulture, $"{3 + (3 * index)} 0 R")));
        Object(stream, offsets, "<< /Type /Catalog /Pages 2 0 R >>");
        Object(stream, offsets, string.Create(CultureInfo.InvariantCulture, $"<< /Type /Pages /Kids [{kids}] /Count {pages.Count} >>"));
        for (var index = 0; index < pages.Count; index++)
        {
            var page = pages[index];
            var width = Math.Max(1, (int)Math.Round(page.Width * PointsPerPixel, MidpointRounding.AwayFromZero));
            var height = Math.Max(1, (int)Math.Round(page.Height * PointsPerPixel, MidpointRounding.AwayFromZero));
            var pageNumber = 3 + (3 * index);
            Object(stream, offsets, string.Create(CultureInfo.InvariantCulture, $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {width} {height}] /Resources << /XObject << /Im0 {pageNumber + 2} 0 R >> >> /Contents {pageNumber + 1} 0 R >>"));
            var drawing = string.Create(CultureInfo.InvariantCulture, $"q {width} 0 0 {height} 0 0 cm /Im0 Do Q");
            Object(stream, offsets, string.Create(CultureInfo.InvariantCulture, $"<< /Length {drawing.Length} >>\nstream\n{drawing}\nendstream"));
            Image(stream, offsets, page);
        }

        var xref = stream.Position;
        Write(stream, string.Create(CultureInfo.InvariantCulture, $"xref\n0 {offsets.Count + 1}\n0000000000 65535 f \n"));
        foreach (var offset in offsets)
        {
            Write(stream, string.Create(CultureInfo.InvariantCulture, $"{offset:D10} 00000 n \n"));
        }

        Write(stream, string.Create(CultureInfo.InvariantCulture, $"trailer\n<< /Size {offsets.Count + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n"));
        return stream.ToArray();
    }

    private static bool IsStandalone(byte marker) => StandaloneMarkers.Contains(marker) || marker is >= 0xD0 and <= 0xD7;

    private static bool IsFrame(byte marker) => marker is >= 0xC0 and <= 0xCF && !NonFrameMarkers.Contains(marker);

    private static bool IsSupportedPngHeader(ReadOnlySpan<byte> body)
    {
        var isGreyOrColour = body.Length == PngHeaderChunkLength && body[9] is 0 or 2;
        return isGreyOrColour && body[8] == 8 && body[12] == 0;
    }

    private static bool IsComplete(int width, int height, int components, long pixels) => width > 0 && height > 0 && components > 0 && pixels > 0;

    private static void Image(MemoryStream stream, List<long> offsets, OcrPageImage page)
    {
        var space = page.Components == 1 ? "/DeviceGray" : "/DeviceRGB";
        var filter = page.IsJpeg
            ? "/Filter /DCTDecode"
            : string.Create(CultureInfo.InvariantCulture, $"/Filter /FlateDecode /DecodeParms << /Predictor 15 /Colors {page.Components} /BitsPerComponent 8 /Columns {page.Width} >>");
        offsets.Add(stream.Position);
        Write(stream, string.Create(CultureInfo.InvariantCulture, $"{offsets.Count} 0 obj\n<< /Type /XObject /Subtype /Image /Width {page.Width} /Height {page.Height} /ColorSpace {space} /BitsPerComponent 8 {filter} /Length {page.Data.Length} >>\nstream\n"));
        stream.Write(page.Data.Span);
        Write(stream, "\nendstream\nendobj\n");
    }

    private static void Object(MemoryStream stream, List<long> offsets, string body)
    {
        offsets.Add(stream.Position);
        Write(stream, string.Create(CultureInfo.InvariantCulture, $"{offsets.Count} 0 obj\n{body}\nendobj\n"));
    }

    private static void Write(MemoryStream stream, string text) => stream.Write(Encoding.ASCII.GetBytes(text));

    private static OcrPageImage? DescribeJpeg(ReadOnlyMemory<byte> data)
    {
        var bytes = data.Span;
        var position = 2;
        while (position + 9 < bytes.Length)
        {
            if (bytes[position] != 0xFF)
            {
                position++;
                continue;
            }

            var marker = bytes[position + 1];
            if (IsStandalone(marker))
            {
                position += marker == 0xFF ? 1 : 2;
                continue;
            }

            if (IsFrame(marker))
            {
                var height = BinaryPrimitives.ReadUInt16BigEndian(bytes[(position + 5)..]);
                var width = BinaryPrimitives.ReadUInt16BigEndian(bytes[(position + 7)..]);
                var components = bytes[position + 9];
                return width > 0 && height > 0 && components is 1 or 3 ? new OcrPageImage(width, height, components, IsJpeg: true, data) : null;
            }

            position += 2 + BinaryPrimitives.ReadUInt16BigEndian(bytes[(position + 2)..]);
        }

        return null;
    }

    private static OcrPageImage? DescribePng(ReadOnlyMemory<byte> data)
    {
        var bytes = data.Span;
        if (!bytes.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]))
        {
            return null;
        }

        var width = 0;
        var height = 0;
        var components = 0;
        var pixels = new MemoryStream();
        using (pixels)
        {
            var position = PngHeaderLength;
            while (position + PngChunkOverhead <= bytes.Length)
            {
                var length = (int)BinaryPrimitives.ReadUInt32BigEndian(bytes[position..]);
                var type = bytes.Slice(position + 4, 4);
                if (length < 0 || position + PngChunkOverhead + length > bytes.Length)
                {
                    return null;
                }

                var body = bytes.Slice(position + 8, length);
                if (type.SequenceEqual("IHDR"u8))
                {
                    if (!IsSupportedPngHeader(body))
                    {
                        return null;
                    }

                    width = (int)BinaryPrimitives.ReadUInt32BigEndian(body);
                    height = (int)BinaryPrimitives.ReadUInt32BigEndian(body[4..]);
                    components = body[9] == 0 ? 1 : 3;
                }
                else if (type.SequenceEqual("IDAT"u8))
                {
                    pixels.Write(body);
                }
                else if (type.SequenceEqual("IEND"u8))
                {
                    break;
                }

                position += PngChunkOverhead + length;
            }

            return IsComplete(width, height, components, pixels.Length) ? new OcrPageImage(width, height, components, IsJpeg: false, pixels.ToArray()) : null;
        }
    }
}
