// <copyright file="OpenApiDocumentNewlines.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.RegularExpressions;

namespace FatturaFacile.Api.Documentation;

/// <summary>
/// Makes the exported OpenAPI document independent of the operating system that built it: the XML comment generator joins
/// the lines of a comment with the newline of the build machine, so the descriptions hold CRLF after a Windows build and LF
/// after a Linux build, and the CI check of the committed document fails.
/// </summary>
public static partial class OpenApiDocumentNewlines
{
    /// <summary>An escaped CRLF; the leading group keeps escaped backslashes apart, after which an "r" is plain text.</summary>
    [GeneratedRegex(@"(?<!\\)(?<backslashes>(?:\\\\)*)\\r\\n", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 10_000)]
    private static partial Regex EscapedCrLf { get; }

    /// <summary>Replaces the escaped CRLF newlines inside the strings of a JSON document with LF newlines.</summary>
    /// <param name="document">The JSON text.</param>
    /// <returns>The JSON text with LF newlines inside its strings; everything else is unchanged.</returns>
    public static string Normalize(string document)
    {
        ArgumentNullException.ThrowIfNull(document);
        return EscapedCrLf.Replace(document, "${backslashes}\\n");
    }

    /// <summary>Normalizes a JSON file in place; a file that is already normalized is not touched.</summary>
    /// <param name="path">The path of the file.</param>
    public static void NormalizeFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var document = File.ReadAllText(path, Encoding.UTF8);
        var normalized = Normalize(document);
        if (!string.Equals(document, normalized, StringComparison.Ordinal))
        {
            File.WriteAllText(path, normalized, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }
    }
}
