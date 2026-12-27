// <copyright file="CollaborationTextTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Collaboration;

namespace FatturaFacile.UnitTests.Collaboration;

/// <summary>The texts of the search results.</summary>
public sealed class CollaborationTextTests
{
    /// <summary>Empty parts are left out.</summary>
    [Fact]
    public void Join_SkipsEmptyParts()
    {
        Assert.Equal("Acme - IT123", CollaborationText.Join(" - ", " Acme ", null, "  ", "IT123"));
        Assert.Null(CollaborationText.Join(" ", null, string.Empty));
    }

    /// <summary>Dates and amounts do not depend on the culture.</summary>
    [Fact]
    public void Formats_AreInvariant()
    {
        Assert.Equal("2026-03-01", CollaborationText.Day(new DateOnly(2026, 3, 1)));
        Assert.Equal("1234.50", CollaborationText.Amount(1234.5m));
    }
}
