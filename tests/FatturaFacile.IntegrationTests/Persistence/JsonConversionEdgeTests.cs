// <copyright file="JsonConversionEdgeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// The JSON columns read empty, null and missing values, compare their content, and date times are turned into UTC.
/// </summary>
public sealed class JsonConversionEdgeTests
{
    [Fact]
    public void ArubaColumns_ReadNullAsEmptyAndCompareContent()
    {
        Assert.Empty((IReadOnlyList<Guid>)ArubaJsonConversions.GuidListConverter.ConvertFromProvider("null")!);
        Assert.Empty((IReadOnlyList<string>)ArubaJsonConversions.StringListConverter.ConvertFromProvider("null")!);
        Assert.Empty((System.Collections.IEnumerable)ArubaJsonConversions.AsyncErrorListConverter.ConvertFromProvider("null")!);
        Assert.Empty((IReadOnlyDictionary<string, string?>)ArubaJsonConversions.StringMapConverter.ConvertFromProvider("null")!);
        Assert.Single((IReadOnlyDictionary<string, string?>)ArubaJsonConversions.StringMapConverter.ConvertFromProvider("""{"a":"1"}""")!);

        var comparer = ArubaJsonConversions.StringMapComparer;
        var one = Map("a", "1");
        Assert.True(comparer.Equals(one, one));
        Assert.True(comparer.Equals(one, Map("a", "1")));
        Assert.False(comparer.Equals(one, Map("a", "2")));
        Assert.False(comparer.Equals(one, Map("b", "1")));
        Assert.False(comparer.Equals(one, new Dictionary<string, string?>(StringComparer.Ordinal)));
        Assert.False(comparer.Equals(one, null));
        Assert.False(comparer.Equals(null, one));
        Assert.Equal(comparer.GetHashCode(one), comparer.GetHashCode(comparer.Snapshot(one)));
    }

    [Fact]
    public void PrivacyColumns_ReadBlankAsEmptyAndTolerateNull()
    {
        Assert.Empty((IReadOnlyList<string>)PrivacyJsonConversions.StringListConverter.ConvertFromProvider(" ")!);
        Assert.Empty((IReadOnlyList<string>)PrivacyJsonConversions.OptionalStringListConverter.ConvertFromProvider("null")!);
        var comparer = PrivacyJsonConversions.OptionalStringListComparer;
        Assert.True(comparer.Equals(null, []));
        Assert.True(comparer.Equals([], null));
        Assert.False(comparer.Equals(null, ["a"]));
        Assert.Equal(comparer.GetHashCode(null), comparer.GetHashCode([]));
        Assert.Null(comparer.Snapshot(null));
        Assert.Equal(["a"], comparer.Snapshot(["a"])!);

        Assert.Empty((List<RopaCrossBorderTransfer>)PrivacyGovernanceJsonConversions.TransfersConverter.ConvertFromProvider(string.Empty)!);
        Assert.Empty((List<RetentionRunDetail>)PrivacyGovernanceJsonConversions.RunDetailsConverter.ConvertFromProvider("null")!);
    }

    [Fact]
    public void ModelColumns_RefuseAJsonColumnWithoutValue()
    {
        var builder = new ModelBuilder();
        Assert.Empty(new Probe().Snake);
        Assert.Empty(new Probe().Academy);
        var snake = builder.Entity<Probe>().Property(p => p.Snake).HasSnakeCaseJsonConversion().Metadata;
        var academy = builder.Entity<Probe>().Property(p => p.Academy).HasAcademyJsonConversion().Metadata;

        foreach (var property in new[] { snake, academy })
        {
            var converter = property.GetValueConverter()!;
            _ = Assert.Throws<InvalidOperationException>(() => converter.ConvertFromProvider("null"));
            Assert.Equal(["x"], (List<string>)converter.ConvertFromProvider("""["x"]""")!);
        }

        _ = Assert.Throws<ArgumentNullException>(() => SnakeCaseJsonConversions.HasSnakeCaseJsonConversion<List<string>>(null!));
        _ = Assert.Throws<ArgumentNullException>(() => AcademyJsonConversions.HasAcademyJsonConversion<List<string>>(null!));
    }

    [Fact]
    public void DateTimes_AreTurnedIntoUtc()
    {
        var local = new DateTime(2026, 5, 6, 12, 0, 0, DateTimeKind.Local);
        var unspecified = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
        var utc = DateTime.SpecifyKind(local, DateTimeKind.Utc);

        Assert.Equal((local.ToUniversalTime(), DateTimeKind.Utc), (UtcDateTimeConverter.ToUtc(local), UtcDateTimeConverter.ToUtc(local).Kind));
        Assert.Equal((utc, DateTimeKind.Utc), (UtcDateTimeConverter.ToUtc(unspecified), UtcDateTimeConverter.ToUtc(unspecified).Kind));
        Assert.Equal(utc, UtcDateTimeConverter.ToUtc(utc));
    }

    private static Dictionary<string, string?> Map(string key, string value) => new(StringComparer.Ordinal) { [key] = value };

    private sealed class Probe
    {
        public List<string> Snake { get; set; } = [];

        public List<string> Academy { get; set; } = [];
    }
}
