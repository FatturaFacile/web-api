// <copyright file="PrintLogoRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The rules of the logos a company stores for its letterhead profiles: the formats, the size, the names and the folder.</summary>
public static partial class PrintLogoRules
{
    /// <summary>The folder of the logos inside the directory of a company.</summary>
    public const string Folder = "logos";

    /// <summary>The largest logo, in bytes (2048 kilobytes).</summary>
    public const int MaxBytes = 2048 * 1024;

    /// <summary>The most logos a company may store.</summary>
    public const int MaxLogos = 50;

    /// <summary>Gets the file extensions that are accepted for an upload.</summary>
    public static IReadOnlyList<string> Extensions { get; } = ["png", "jpg", "jpeg", "gif", "svg"];

    [GeneratedRegex(@"^[0-9a-f]{32}\.(?:png|jpg|gif|svg)$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex StoredName { get; }

    /// <summary>Recognises the format of a file by its first bytes.</summary>
    /// <param name="content">The bytes of the file.</param>
    /// <returns>The extension used to store the file (png, jpg, gif or svg), or <see langword="null"/> when it is none of them.</returns>
    public static string? Detect(ReadOnlySpan<byte> content)
    {
        var isJpeg = content.Length > 2 && content[0] == 0xFF && content[1] == 0xD8;
        return (isJpeg, PrintPngDecoder.Matches(content), PrintGifDecoder.Matches(content), PrintSvgRasterizer.Matches(content)) switch
        {
            (true, _, _, _) => "jpg",
            (_, true, _, _) => "png",
            (_, _, true, _) => "gif",
            (_, _, _, true) => "svg",
            _ => null,
        };
    }

    /// <summary>Gets a value indicating whether a name is the name of a stored logo (32 hexadecimal digits and a known extension).</summary>
    /// <param name="name">The file name.</param>
    /// <returns><see langword="true"/> for a name this module generated.</returns>
    public static bool IsStoredName(string? name) => name is not null && StoredName.IsMatch(name);

    /// <summary>Gets the media type of a stored logo.</summary>
    /// <param name="name">The file name.</param>
    /// <returns>The media type.</returns>
    public static string ContentTypeOf(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return System.IO.Path.GetExtension(name).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".svg" => "image/svg+xml",
            _ => "image/jpeg",
        };
    }

    /// <summary>Builds the relative path of a stored logo.</summary>
    /// <param name="name">The file name.</param>
    /// <returns>The path (logos/name).</returns>
    public static string PathOf(string name) => Folder + "/" + name;
}
