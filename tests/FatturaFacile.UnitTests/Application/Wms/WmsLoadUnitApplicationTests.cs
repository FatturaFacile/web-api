// <copyright file="WmsLoadUnitApplicationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.LoadUnits;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Wms;

public sealed class WmsLoadUnitApplicationTests
{
    [Fact]
    public void TheCheckDigit_FollowsTheGs1Rule()
    {
        Assert.Equal(8, LoadUnitIdentifiers.CheckDigit("30000000000000001"));
        Assert.Equal(0, LoadUnitIdentifiers.CheckDigit("0"));
        Assert.Equal(7, LoadUnitIdentifiers.CheckDigit("1"));
        Assert.Throws<ArgumentException>(() => LoadUnitIdentifiers.CheckDigit(string.Empty));
        Assert.Throws<ArgumentNullException>(() => LoadUnitIdentifiers.CheckDigit(null!));
    }

    [Fact]
    public void TheSscc_PadsTheSerialAndAppendsTheCheckDigit()
    {
        var sscc = LoadUnitIdentifiers.Sscc("0000000", 12, 3);
        var longer = LoadUnitIdentifiers.Sscc("123456789", 7, 0);

        Assert.Equal(18, sscc.Length);
        Assert.StartsWith("30000000000000012", sscc, StringComparison.Ordinal);
        Assert.Equal(LoadUnitIdentifiers.CheckDigit(sscc[..17]).ToString(System.Globalization.CultureInfo.InvariantCulture), sscc[17..]);
        Assert.StartsWith("01234567890000007", longer, StringComparison.Ordinal);
        Assert.Throws<ArgumentException>(() => LoadUnitIdentifiers.Sscc("123456", 1, 3));
        Assert.Throws<ArgumentException>(() => LoadUnitIdentifiers.Sscc("12345678X", 1, 3));
        Assert.Throws<ArgumentException>(() => LoadUnitIdentifiers.Sscc("0000000", -1, 3));
        Assert.Throws<ArgumentException>(() => LoadUnitIdentifiers.Sscc("0000000", 1_000_000_000, 3));
        Assert.Throws<ArgumentNullException>(() => LoadUnitIdentifiers.Sscc(null!, 1, 3));
    }

    [Fact]
    public void TheEnvelopeVolume_NeedsEveryDimension()
    {
        var identity = new LoadUnitIdentity("LPN-1", "300000000000000011");
        var boxed = new LoadUnit(Guid.CreateVersion7(), null, identity, WmsContainerTypes.Custom, new LoadUnitDimensions(0m, null, 120m, 80m, 150m));
        var flat = new LoadUnit(Guid.CreateVersion7(), null, identity, WmsContainerTypes.Custom, new LoadUnitDimensions(0m, null, 120m, 80m, null));
        var tiny = new LoadUnit(Guid.CreateVersion7(), null, identity, WmsContainerTypes.Custom, new LoadUnitDimensions(0m, null, 0.01m, 0.01m, 0.01m));

        Assert.Equal(1.44m, LoadUnitMetricsBuilder.EnvelopeVolume(boxed));
        Assert.Null(LoadUnitMetricsBuilder.EnvelopeVolume(flat));
        Assert.Equal(0m, LoadUnitMetricsBuilder.EnvelopeVolume(tiny));
        Assert.Throws<ArgumentNullException>(() => LoadUnitMetricsBuilder.EnvelopeVolume(null!));
    }

    [Fact]
    public void TheFilterRules_ReportOnlyWhatIsSentAndWrong()
    {
        var failures = new List<ValidationFailure>();

        WmsRules.UuidFilter(failures, "warehouse_id", null);
        WmsRules.UuidFilter(failures, "warehouse_id", string.Empty);
        WmsRules.UuidFilter(failures, "warehouse_id", Guid.NewGuid().ToString());
        WmsRules.ChoiceFilter(failures, "status", null, ["a"]);
        WmsRules.ChoiceFilter(failures, "status", "a", ["a", "b"]);
        WmsRules.MaxLengthFilter(failures, "search", null, 3);
        WmsRules.MaxLengthFilter(failures, "search", "abc", 3);
        Assert.Empty(failures);

        WmsRules.UuidFilter(failures, "warehouse_id", "nope");
        WmsRules.ChoiceFilter(failures, "status", "c", ["a", "b"]);
        WmsRules.MaxLengthFilter(failures, "search", "abcd", 3);

        Assert.Equal(["warehouse_id", "status", "search"], failures.Select(f => f.PropertyName));
        Assert.Throws<ArgumentNullException>(() => WmsRules.UuidFilter(null!, "x", "y"));
        Assert.Throws<ArgumentNullException>(() => WmsRules.ChoiceFilter(null!, "x", "y", []));
        Assert.Throws<ArgumentNullException>(() => WmsRules.ChoiceFilter(failures, "x", "y", null!));
        Assert.Throws<ArgumentNullException>(() => WmsRules.MaxLengthFilter(null!, "x", "y", 1));
    }

    [Fact]
    public void TheLoadUnitRules_CheckTheForm()
    {
        var valid = new List<ValidationFailure>();
        var invalid = new List<ValidationFailure>();

        LoadUnitRules.Check(valid, new CreateLoadUnitCommand
        {
            WarehouseId = new Optional<Guid?>(Guid.NewGuid()),
            ContainerType = new Optional<string?>("tote"),
            Lpn = new Optional<string?>("OK-1.a"),
            TareWeightKg = new Optional<decimal?>(0m),
            MaxWeightKg = new Optional<decimal?>(1m),
        });
        LoadUnitRules.Check(invalid, new CreateLoadUnitCommand { ContainerType = new Optional<string?>("bag"), Lpn = new Optional<string?>("no way"), MaxWeightKg = new Optional<decimal?>(0m) });

        Assert.Empty(valid);
        Assert.Contains(invalid, f => string.Equals(f.PropertyName, "warehouse_id", StringComparison.Ordinal));
        Assert.Contains(invalid, f => string.Equals(f.PropertyName, "container_type", StringComparison.Ordinal));
        Assert.Contains(invalid, f => string.Equals(f.PropertyName, "lpn", StringComparison.Ordinal));
        Assert.Contains(invalid, f => string.Equals(f.PropertyName, "max_weight_kg", StringComparison.Ordinal));
        Assert.Throws<ArgumentNullException>(() => LoadUnitRules.Check(valid, null!));
    }
}
