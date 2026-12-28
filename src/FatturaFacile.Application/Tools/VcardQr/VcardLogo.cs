// <copyright file="VcardLogo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Tools.VcardQr;

/// <summary>A JPEG logo, which a PDF embeds as it is.</summary>
/// <param name="Content">The file.</param>
/// <param name="Width">The width in pixels.</param>
/// <param name="Height">The height in pixels.</param>
/// <param name="Components">1 for grayscale, 3 for colour.</param>
public sealed record VcardLogo(ReadOnlyMemory<byte> Content, int Width, int Height, int Components)
{
    /// <summary>The longest accepted data address, about 150 KB of image.</summary>
    public const int MaximumLength = 200_000;

    private const string Prefix = "data:image/jpeg;base64,";
    private const byte Marker = 0xFF;

    private static ReadOnlySpan<byte> FrameStarts => [0xC0, 0xC1, 0xC2, 0xC3, 0xC5, 0xC6, 0xC7, 0xC9, 0xCA, 0xCB, 0xCD, 0xCE, 0xCF];

    /// <summary>Reads a logo.</summary>
    /// <param name="address">The "data:image/jpeg;base64," address.</param>
    /// <param name="logo">The logo.</param>
    /// <returns>Whether it is a JPEG with a readable frame.</returns>
    public static bool TryParse(string? address, [NotNullWhen(true)] out VcardLogo? logo)
    {
        logo = null;
        if (address is null || address.Length > MaximumLength || !address.StartsWith(Prefix, StringComparison.Ordinal))
        {
            return false;
        }

        var buffer = new byte[address.Length];
        if (!Convert.TryFromBase64String(address[Prefix.Length..], buffer, out var written) || written < 4 || buffer[0] != Marker || buffer[1] != 0xD8)
        {
            return false;
        }

        logo = Frame(buffer.AsMemory(0, written));
        return logo is not null;
    }

    private static VcardLogo? Frame(ReadOnlyMemory<byte> content)
    {
        // The size of a JPEG is in its "start of frame" segment, after the other segments.
        var bytes = content.Span;
        var index = 2;
        while (index + 9 < bytes.Length && bytes[index] == Marker)
        {
            var kind = bytes[index + 1];
            if (FrameStarts.Contains(kind))
            {
                var height = (bytes[index + 5] << 8) | bytes[index + 6];
                var width = (bytes[index + 7] << 8) | bytes[index + 8];
                var components = bytes[index + 9];
                return width > 0 && height > 0 && components is 1 or 3 ? new VcardLogo(content, width, height, components) : null;
            }

            index += 2 + ((bytes[index + 2] << 8) | bytes[index + 3]);
        }

        return null;
    }
}
