// <copyright file="SequenceAssert.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Sequence assertions that avoid the span based overloads of the assertion library.
/// </summary>
internal static class SequenceAssert
{
    /// <summary>Asserts that two sequences hold the same values in the same order.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="expected">The expected values.</param>
    /// <param name="actual">The actual values.</param>
    public static void Equal<T>(IReadOnlyList<T> expected, IReadOnlyList<T> actual) => Assert.Equal<IEnumerable<T>>(expected, actual);
}
