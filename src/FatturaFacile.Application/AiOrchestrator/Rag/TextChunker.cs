// <copyright file="TextChunker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.AiOrchestrator.Rag;

/// <summary>
/// Cuts a business text into chunks for embedding (Laravel "TextChunker"): paragraphs are kept together up to the chunk size, a
/// paragraph longer than the size is cut in windows that overlap, so that a sentence at a boundary is found from both sides.
/// </summary>
public static partial class TextChunker
{
    /// <summary>The default size of a chunk in characters.</summary>
    public const int DefaultChunkChars = 1200;

    /// <summary>The default overlap of two windows in characters.</summary>
    public const int DefaultOverlapChars = 150;

    private const int MinimumSize = 200;
    private const int MatchTimeoutMilliseconds = 2000;

    [GeneratedRegex("\r\n?", RegexOptions.CultureInvariant, MatchTimeoutMilliseconds)]
    private static partial Regex LineBreaks { get; }

    [GeneratedRegex("\n{2,}", RegexOptions.CultureInvariant, MatchTimeoutMilliseconds)]
    private static partial Regex Paragraphs { get; }

    /// <summary>Cuts a text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="chunkChars">The size of a chunk; at least 200.</param>
    /// <param name="overlapChars">The overlap of two windows; at most half the size.</param>
    /// <returns>The chunks, empty for a blank text.</returns>
    public static IReadOnlyList<string> Chunk(string text, int chunkChars = DefaultChunkChars, int overlapChars = DefaultOverlapChars)
    {
        ArgumentNullException.ThrowIfNull(text);
        var normalized = LineBreaks.Replace(text, "\n").Trim();
        if (normalized.Length == 0)
        {
            return [];
        }

        var size = Math.Max(MinimumSize, chunkChars);
        var overlap = Math.Max(0, Math.Min(overlapChars, size / 2));
        var chunks = new List<string>();
        var current = string.Empty;
        foreach (var raw in Paragraphs.Split(normalized))
        {
            var paragraph = raw.Trim();
            if (paragraph.Length == 0)
            {
                continue;
            }

            if (paragraph.Length > size)
            {
                if (current.Length > 0)
                {
                    chunks.Add(current);
                    current = string.Empty;
                }

                chunks.AddRange(Windows(paragraph, size, overlap));
            }
            else if (current.Length > 0 && current.Length + 2 + paragraph.Length > size)
            {
                chunks.Add(current);
                current = paragraph;
            }
            else
            {
                current = current.Length == 0 ? paragraph : current + "\n\n" + paragraph;
            }
        }

        if (current.Length > 0)
        {
            chunks.Add(current);
        }

        return chunks;
    }

    private static List<string> Windows(string text, int size, int overlap)
    {
        var step = Math.Max(1, size - overlap);
        var windows = new List<string>();
        for (var start = 0; start < text.Length; start += step)
        {
            var window = text.Substring(start, Math.Min(size, text.Length - start)).Trim();
            if (window.Length > 0)
            {
                windows.Add(window);
            }

            if (start + size >= text.Length)
            {
                break;
            }
        }

        return windows;
    }
}
