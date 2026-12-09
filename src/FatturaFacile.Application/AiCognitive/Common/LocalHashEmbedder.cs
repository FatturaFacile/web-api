// <copyright file="LocalHashEmbedder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// Model-less embedding by feature hashing (Laravel "LocalHashEmbeddingProvider"): the lowercase word tokens (accents folded) and their
/// character trigrams are hashed into a fixed number of buckets and the vector is normalised. It is deterministic, multilingual by
/// construction (it only compares surface forms) and sends nothing outside the installation; it finds lexically similar passages, not
/// synonyms.
/// </summary>
public sealed class LocalHashEmbedder : IAiEmbedder
{
    /// <summary>The size of the vectors.</summary>
    public const int Dimensions = 256;

    /// <summary>The name of the model.</summary>
    public const string ModelName = "local-hash-256";

    /// <inheritdoc/>
    public string Model => ModelName;

    /// <summary>Embeds a text.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The normalised vector of <see cref="Dimensions"/> numbers; all zeros for a text without letters or digits.</returns>
    public static double[] Vectorize(string? text)
    {
        var vector = new double[Dimensions];
        foreach (var token in Tokens(Fold(text ?? string.Empty)))
        {
            vector[Bucket("w:" + token)] += 2.0;
            var padded = "^" + token + "$";
            for (var i = 0; i + 3 <= padded.Length; i++)
            {
                vector[Bucket($"t:{padded.AsSpan(i, 3)}")]++;
            }
        }

        var norm = Math.Sqrt(vector.Sum(value => value * value));
        if (norm > 0.0)
        {
            for (var i = 0; i < vector.Length; i++)
            {
                vector[i] /= norm;
            }
        }

        return vector;
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<double>> EmbedAsync(string text, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(text);
        return Task.FromResult<IReadOnlyList<double>>(Vectorize(text));
    }

    private static string Fold(string text)
    {
        var builder = new StringBuilder(text.Length);
        foreach (var character in text.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                _ = builder.Append(char.ToLowerInvariant(character));
            }
        }

        return builder.ToString();
    }

    private static IEnumerable<string> Tokens(string folded)
    {
        var token = new StringBuilder();
        foreach (var character in folded)
        {
            if (character is (>= 'a' and <= 'z') or (>= '0' and <= '9'))
            {
                _ = token.Append(character);
                continue;
            }

            if (token.Length > 0)
            {
                yield return token.ToString();
                _ = token.Clear();
            }
        }

        if (token.Length > 0)
        {
            yield return token.ToString();
        }
    }

    private static int Bucket(string feature) => SHA256.HashData(Encoding.UTF8.GetBytes(feature))[0] % Dimensions;
}
