// <copyright file="TestDays.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Builds calendar days from "yyyy-MM-dd" texts for the tests.
/// </summary>
public static class TestDays
{
    public static DateOnly Of(string text) => DateOnly.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
}
