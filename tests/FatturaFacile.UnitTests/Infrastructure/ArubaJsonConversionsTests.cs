// <copyright file="ArubaJsonConversionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Infrastructure.Persistence.Conventions;

namespace FatturaFacile.UnitTests.Infrastructure;

/// <summary>The JSON columns of the Aruba e-invoicing tables.</summary>
public sealed class ArubaJsonConversionsTests
{
    /// <summary>Lists of identifiers, texts and errors survive the trip to the column and compare by content.</summary>
    [Fact]
    public void Lists_RoundTripAndCompareByContent()
    {
        var ids = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
        var texts = new List<string> { "xml", "zip" };
        var errors = new List<ArubaAsyncError> { new("E1", "Broken") };

        var idsJson = (string)ArubaJsonConversions.GuidListConverter.ConvertToProvider(ids)!;
        var textsJson = (string)ArubaJsonConversions.StringListConverter.ConvertToProvider(texts)!;
        var errorsJson = (string)ArubaJsonConversions.AsyncErrorListConverter.ConvertToProvider(errors)!;

        Assert.Equal(ids, (IReadOnlyList<Guid>)ArubaJsonConversions.GuidListConverter.ConvertFromProvider(idsJson)!);
        Assert.Equal(texts, (IReadOnlyList<string>)ArubaJsonConversions.StringListConverter.ConvertFromProvider(textsJson)!);
        Assert.Equal(errors, (IReadOnlyList<ArubaAsyncError>)ArubaJsonConversions.AsyncErrorListConverter.ConvertFromProvider(errorsJson)!);
        Assert.Empty((IReadOnlyList<Guid>)ArubaJsonConversions.GuidListConverter.ConvertFromProvider("null")!);
        Assert.Empty((IReadOnlyList<string>)ArubaJsonConversions.StringListConverter.ConvertFromProvider("null")!);
        Assert.Empty((IReadOnlyList<ArubaAsyncError>)ArubaJsonConversions.AsyncErrorListConverter.ConvertFromProvider("null")!);
        Assert.True(ArubaJsonConversions.GuidListComparer.Equals(ids, [.. ids]));
        Assert.False(ArubaJsonConversions.GuidListComparer.Equals(ids, [ids[0]]));
        Assert.True(ArubaJsonConversions.StringListComparer.Equals(texts, ["xml", "zip"]));
        Assert.True(ArubaJsonConversions.AsyncErrorListComparer.Equals(errors, [new("E1", "Broken")]));
        Assert.Equal(ArubaJsonConversions.StringListComparer.GetHashCode(texts), ArubaJsonConversions.StringListComparer.GetHashCode(["xml", "zip"]));
        Assert.Equal(ArubaJsonConversions.GuidListComparer.GetHashCode(ids), ArubaJsonConversions.GuidListComparer.GetHashCode([.. ids]));
        Assert.Equal(ArubaJsonConversions.AsyncErrorListComparer.GetHashCode(errors), ArubaJsonConversions.AsyncErrorListComparer.GetHashCode([new("E1", "Broken")]));
        Assert.Equal(texts, ArubaJsonConversions.StringListComparer.Snapshot(texts));
        Assert.Equal(ids, ArubaJsonConversions.GuidListComparer.Snapshot(ids));
        Assert.Equal(errors, ArubaJsonConversions.AsyncErrorListComparer.Snapshot(errors));
    }
}
