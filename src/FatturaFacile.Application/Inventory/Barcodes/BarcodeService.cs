// <copyright file="BarcodeService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Common.Interfaces;

namespace FatturaFacile.Application.Inventory.Barcodes;

/// <summary>
/// Generates 1D (EAN-13, EAN-8, Code 128, Code 39) and 2D (QR Code) barcodes as SVG or PNG. Values are validated first so
/// callers always get a typed <see cref="BarcodeGenerationException"/>.
/// </summary>
/// <param name="qrEncoder">The QR code encoder.</param>
public sealed class BarcodeService(IQrCodeEncoder qrEncoder)
{
    /// <summary>
    /// The default width of a module in pixels.
    /// </summary>
    public const int DefaultScale = 2;

    /// <summary>
    /// The default height of a one-dimensional symbol in pixels.
    /// </summary>
    public const int DefaultHeight = 40;

    /// <summary>
    /// The pixel edge length a QR code is enlarged to.
    /// </summary>
    public const int QrPixelSize = 300;

    private const int QrMaxLength = 1000;
    private const byte Black = 0;
    private const byte White = 255;

    /// <summary>
    /// Validates a value for a barcode type and returns the final value to encode. EAN values get their check digit: twelve
    /// digits become a valid EAN-13 and seven digits a valid EAN-8; complete values must carry a correct check digit.
    /// </summary>
    /// <param name="type">The barcode type.</param>
    /// <param name="value">The value.</param>
    /// <returns>The value to encode.</returns>
    /// <exception cref="BarcodeGenerationException">The value cannot be encoded with the type.</exception>
    public static string Normalize(BarcodeType type, string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return type switch
        {
            _ when value.Length == 0 => throw BarcodeGenerationException.Because(BarcodeFailure.EmptyValue, value),
            BarcodeType.Ean13 => NormalizeEan(value, EanSymbology.Ean13Payload),
            BarcodeType.Ean8 => NormalizeEan(value, EanSymbology.Ean8Payload),
            BarcodeType.Code128 => NormalizeCode128(value),
            BarcodeType.Code39 => NormalizeCode39(value),
            BarcodeType.QrCode => NormalizeQr(value),
            _ => throw BarcodeGenerationException.Because(BarcodeFailure.UnsupportedType, value),
        };
    }

    /// <summary>
    /// Renders a symbol as SVG markup.
    /// </summary>
    /// <param name="symbol">The symbol.</param>
    /// <param name="scale">The width of a module in pixels (ignored by QR codes).</param>
    /// <param name="height">The height in pixels (ignored by QR codes).</param>
    /// <returns>The SVG document.</returns>
    public static string RenderSvg(BarcodeSymbol symbol, int scale, int height)
    {
        ArgumentNullException.ThrowIfNull(symbol);
        return symbol.Matrix is null ? LinearSvg(symbol.Linear!, scale, height) : MatrixSvg(symbol.Matrix);
    }

    /// <summary>
    /// Renders a symbol as a grayscale PNG.
    /// </summary>
    /// <param name="symbol">The symbol.</param>
    /// <param name="scale">The width of a module in pixels (ignored by QR codes).</param>
    /// <param name="height">The height in pixels (ignored by QR codes).</param>
    /// <returns>The PNG file.</returns>
    public static byte[] RenderPng(BarcodeSymbol symbol, int scale, int height)
    {
        ArgumentNullException.ThrowIfNull(symbol);
        return symbol.Matrix is null ? LinearPng(symbol.Linear!, scale, height) : MatrixPng(symbol.Matrix);
    }

    /// <summary>
    /// Encodes a value.
    /// </summary>
    /// <param name="type">The barcode type.</param>
    /// <param name="value">The value.</param>
    /// <returns>The symbol.</returns>
    /// <exception cref="BarcodeGenerationException">The value cannot be encoded with the type.</exception>
    public BarcodeSymbol Encode(BarcodeType type, string value)
    {
        var normalized = Normalize(type, value);
        return type switch
        {
            BarcodeType.Ean13 => new BarcodeSymbol(normalized, EanSymbology.EncodeEan13(normalized), Matrix: null),
            BarcodeType.Ean8 => new BarcodeSymbol(normalized, EanSymbology.EncodeEan8(normalized), Matrix: null),
            BarcodeType.Code128 => new BarcodeSymbol(normalized, Code128Symbology.Encode(normalized), Matrix: null),
            BarcodeType.Code39 => new BarcodeSymbol(normalized, Code39Symbology.Encode(normalized), Matrix: null),
            BarcodeType.QrCode => EncodeQr(normalized),
            _ => throw BarcodeGenerationException.Because(BarcodeFailure.UnsupportedType, value),
        };
    }

    /// <summary>
    /// Renders a value in the requested format.
    /// </summary>
    /// <param name="type">The barcode type.</param>
    /// <param name="value">The value.</param>
    /// <param name="format">The format, "svg" or "png".</param>
    /// <param name="scale">The width of a module in pixels (ignored by QR codes).</param>
    /// <param name="height">The height in pixels (ignored by QR codes).</param>
    /// <returns>The image.</returns>
    /// <exception cref="BarcodeGenerationException">The value cannot be encoded or the format is not supported.</exception>
    public BarcodeImage Render(BarcodeType type, string value, string format, int scale = DefaultScale, int height = DefaultHeight)
    {
        ArgumentNullException.ThrowIfNull(format);
        var isSvg = string.Equals(format, BarcodeFormats.Svg, StringComparison.OrdinalIgnoreCase);
        var isPng = string.Equals(format, BarcodeFormats.Png, StringComparison.OrdinalIgnoreCase);
        if (!isSvg && !isPng)
        {
            throw BarcodeGenerationException.Because(BarcodeFailure.UnsupportedFormat, format);
        }

        var symbol = Encode(type, value);
        var typeName = BarcodeTypes.NameOf(type);
        return isSvg
            ? new BarcodeImage(Encoding.UTF8.GetBytes(RenderSvg(symbol, scale, height)), "image/svg+xml; charset=UTF-8", symbol.Value, typeName)
            : new BarcodeImage(RenderPng(symbol, scale, height), "image/png", symbol.Value, typeName);
    }

    private static string LinearSvg(IReadOnlyList<bool> modules, int scale, int height)
    {
        var width = modules.Count * scale;
        var svg = new StringBuilder();
        _ = svg.Append(CultureInfo.InvariantCulture, $"<svg xmlns=\"http://www.w3.org/2000/svg\" version=\"1.1\" width=\"{width}\" height=\"{height}\" viewBox=\"0 0 {width} {height}\">");
        var index = 0;
        while (index < modules.Count)
        {
            if (!modules[index])
            {
                index++;
                continue;
            }

            var start = index;
            while (index < modules.Count && modules[index])
            {
                index++;
            }

            _ = svg.Append(CultureInfo.InvariantCulture, $"<rect x=\"{start * scale}\" y=\"0\" width=\"{(index - start) * scale}\" height=\"{height}\" fill=\"#000000\"/>");
        }

        return svg.Append("</svg>").ToString();
    }

    private static string MatrixSvg(Common.Models.QrCodeMatrix matrix)
    {
        var side = matrix.Size;
        var pixels = side * ModulePixels(side);
        var svg = new StringBuilder();
        _ = svg.Append(CultureInfo.InvariantCulture, $"<svg xmlns=\"http://www.w3.org/2000/svg\" version=\"1.1\" width=\"{pixels}\" height=\"{pixels}\" viewBox=\"0 0 {side} {side}\" shape-rendering=\"crispEdges\">");
        for (var row = 0; row < side; row++)
        {
            var column = 0;
            while (column < side)
            {
                if (!matrix.IsDark(row, column))
                {
                    column++;
                    continue;
                }

                var start = column;
                while (column < side && matrix.IsDark(row, column))
                {
                    column++;
                }

                _ = svg.Append(CultureInfo.InvariantCulture, $"<rect x=\"{start}\" y=\"{row}\" width=\"{column - start}\" height=\"1\" fill=\"#000000\"/>");
            }
        }

        return svg.Append("</svg>").ToString();
    }

    private static byte[] LinearPng(IReadOnlyList<bool> modules, int scale, int height)
    {
        var width = modules.Count * scale;
        var row = new byte[width];
        for (var x = 0; x < width; x++)
        {
            row[x] = modules[x / scale] ? Black : White;
        }

        var image = new byte[width * height];
        for (var y = 0; y < height; y++)
        {
            row.CopyTo(image, y * width);
        }

        return GrayscalePng.Encode(width, height, image);
    }

    private static byte[] MatrixPng(Common.Models.QrCodeMatrix matrix)
    {
        var module = ModulePixels(matrix.Size);
        var side = matrix.Size * module;
        var pixels = new byte[side * side];
        for (var y = 0; y < side; y++)
        {
            for (var x = 0; x < side; x++)
            {
                pixels[(y * side) + x] = matrix.IsDark(y / module, x / module) ? Black : White;
            }
        }

        return GrayscalePng.Encode(side, side, pixels);
    }

    private static int ModulePixels(int modules) => (QrPixelSize + modules - 1) / modules;

    private static string NormalizeEan(string value, int payloadLength) => value switch
    {
        _ when !value.All(char.IsAsciiDigit) => throw BarcodeGenerationException.Because(BarcodeFailure.InvalidCharacters, value),
        _ when value.Length == payloadLength => value + EanSymbology.CheckDigit(value).ToString(CultureInfo.InvariantCulture),
        _ when value.Length != payloadLength + 1 => throw BarcodeGenerationException.Because(BarcodeFailure.InvalidLength, value),
        _ when EanSymbology.CheckDigit(value[..^1]) != value[^1] - '0' => throw BarcodeGenerationException.Because(BarcodeFailure.InvalidChecksum, value),
        _ => value,
    };

    private static string NormalizeCode128(string value) => value switch
    {
        _ when !value.All(c => c is >= ' ' and <= '~') => throw BarcodeGenerationException.Because(BarcodeFailure.InvalidCharacters, value),
        _ when value.Length > Code128Symbology.MaxLength => throw BarcodeGenerationException.Because(BarcodeFailure.InvalidLength, value),
        _ => value,
    };

    private static string NormalizeCode39(string value)
    {
        var upper = value.ToUpperInvariant();
        return upper switch
        {
            _ when !upper.All(Code39Symbology.IsEncodable) => throw BarcodeGenerationException.Because(BarcodeFailure.InvalidCharacters, value),
            _ when upper.Length > Code39Symbology.MaxLength => throw BarcodeGenerationException.Because(BarcodeFailure.InvalidLength, value),
            _ => upper,
        };
    }

    private static string NormalizeQr(string value) => value switch
    {
        _ when value.Length > QrMaxLength => throw BarcodeGenerationException.Because(BarcodeFailure.InvalidLength, value),
        _ when value.Any(IsControlCharacter) => throw BarcodeGenerationException.Because(BarcodeFailure.InvalidCharacters, value),
        _ => value,
    };

    private static bool IsControlCharacter(char character) =>
        character is < ' ' and not ('\t' or '\n' or '\r');

    private BarcodeSymbol EncodeQr(string value)
    {
        try
        {
            return new BarcodeSymbol(value, Linear: null, qrEncoder.Encode(value));
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw BarcodeGenerationException.Because(BarcodeFailure.RenderingFailed, value);
        }
    }
}
