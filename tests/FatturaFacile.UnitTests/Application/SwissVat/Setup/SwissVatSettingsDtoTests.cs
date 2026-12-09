// <copyright file="SwissVatSettingsDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.UnitTests.Application.SwissVat.Setup;

public sealed class SwissVatSettingsDtoTests
{
    [Fact]
    public void Default_ShowsTheDefaultsWithoutAnId()
    {
        var tenant = Guid.NewGuid();

        var dto = SwissVatSettingsDto.Default(tenant);

        Assert.Null(dto.Id);
        Assert.Equal(tenant, dto.TenantId);
        Assert.Equal(("effective", "agreed", "quarterly", "chf_005", true, "10000.00", "CHF"), (dto.AccountingMethod, dto.ConsiderationBasis, dto.ReportingFrequency, dto.RoundingMode, dto.AutoDetectBezugsteuer, dto.BezugsteuerThresholdChf, dto.DefaultCurrency));
        Assert.Equal(JsonValueKind.Array, dto.GlAccounts.ValueKind);
        Assert.Equal(0, dto.GlAccounts.GetArrayLength());
        Assert.Null(dto.SssRatePrimary);
        Assert.Null(dto.UpdatedAt);
    }

    [Fact]
    public void From_ShowsTheStoredRowWithFormattedRatesAndTheMapping()
    {
        var config = new SwissVatConfig(SwissVatConfigValues.Defaults with { SssRatePrimary = 6.2m, SssRateSecondary = 1.3m, SssSectorPrimary = "a", GlAccountsJson = /*lang=json,strict*/ "{\"vat\":\"1170\"}", UidMwst = "CHE-1", Canton = "ZH" });

        var dto = SwissVatSettingsDto.From(config);

        Assert.Equal((config.Id, "6.20", "1.30", "a", "CHE-1", "ZH"), (dto.Id, dto.SssRatePrimary, dto.SssRateSecondary, dto.SssSectorPrimary, dto.UidMwst, dto.Canton));
        Assert.Equal("1170", dto.GlAccounts.GetProperty("vat").GetString());
    }

    [Fact]
    public void From_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => SwissVatSettingsDto.From(null!));
}
