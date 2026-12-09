// <copyright file="VectorMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// The vector arithmetic of the knowledge index and the semantic signal of the reconciliation.
/// </summary>
public static class VectorMath
{
    /// <summary>Gets the cosine similarity of two vectors.</summary>
    /// <param name="a">The first vector.</param>
    /// <param name="b">The second vector; a missing component counts as zero.</param>
    /// <returns>The similarity from -1 to 1; zero when a vector has no length.</returns>
    public static double Cosine(IReadOnlyList<double> a, IReadOnlyList<double> b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);
        double dot = 0;
        double normA = 0;
        double normB = 0;
        for (var i = 0; i < a.Count; i++)
        {
            var other = i < b.Count ? b[i] : 0.0;
            dot += a[i] * other;
            normA += a[i] * a[i];
            normB += other * other;
        }

        return normA > 0 && normB > 0 ? dot / (Math.Sqrt(normA) * Math.Sqrt(normB)) : 0.0;
    }
}
