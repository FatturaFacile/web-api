// <copyright file="TaxSettlementLipeBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class TaxSettlementLipeBuilderTests
{
    [Fact]
    public void Build_MakesTheMonthlyCommunication()
    {
        var file = TaxSettlementLipeBuilder.Build(Settlement("monthly", 3), Tenant("RSSMRA80A01H501U", "IT 12345678901"), Settings());

        var xml = Encoding.UTF8.GetString(file.Content.Span);
        Assert.Equal(("application/xml", "ITRSSMRA80A01H501U_LI_26M03.xml"), (file.ContentType, file.FileName));
        Assert.Contains("12345678901", xml, StringComparison.Ordinal);
        Assert.Contains("RSSMRA80A01H501U", xml, StringComparison.Ordinal);
    }

    [Fact]
    public void Build_UsesTheVatNumberAndTheQuarterWithoutAFiscalCode()
    {
        var file = TaxSettlementLipeBuilder.Build(Settlement("quarterly", 2), Tenant(null, "12345678901"), Settings() with { DeclarantTaxCode = "dcl 123", DeclarantRoleCode = "2" });

        var xml = Encoding.UTF8.GetString(file.Content.Span);
        Assert.Equal("IT12345678901_LI_26T02.xml", file.FileName);
        Assert.Contains("DCL123", xml, StringComparison.Ordinal);
    }

    [Fact]
    public void Build_LeavesOutADeclarantThatIsTheCompany()
    {
        var file = TaxSettlementLipeBuilder.Build(Settlement("monthly", 1), Tenant(null, "12345678901"), Settings() with { DeclarantTaxCode = "12345678901" });

        Assert.Equal("IT12345678901_LI_26M01.xml", file.FileName);
    }

    [Fact]
    public void Build_RefusesASemiannualSettlement()
    {
        var error = Assert.Throws<RequestValidationException>(() => TaxSettlementLipeBuilder.Build(Settlement("semiannual", 1), Tenant(null, "12345678901"), Settings()));

        Assert.Contains("period_type", error.Errors.Keys);
    }

    [Fact]
    public void Build_RefusesACompanyWithoutAVatNumber()
    {
        var error = Assert.Throws<RequestValidationException>(() => TaxSettlementLipeBuilder.Build(Settlement("monthly", 3), Tenant(null, null), Settings()));

        Assert.Contains("vat_number", error.Errors.Keys);
    }

    [Fact]
    public void Build_RefusesMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => TaxSettlementLipeBuilder.Build(null!, Tenant(null, "1"), Settings()));
        Assert.Throws<ArgumentNullException>(() => TaxSettlementLipeBuilder.Build(Settlement("monthly", 1), null!, Settings()));
        Assert.Throws<ArgumentNullException>(() => TaxSettlementLipeBuilder.Build(Settlement("monthly", 1), Tenant(null, "1"), null!));
    }

    private static VatTaxSettingValues Settings() => new VatTaxSetting().ToValues();

    private static Tenant Tenant(string? fiscalCode, string? vatNumber)
    {
        var tenant = new Tenant("Acme", "Acme S.r.l.");
        tenant.SetFiscalIdentifiers(fiscalCode, vatNumber, null);
        return tenant;
    }

    private static VatSettlement Settlement(string type, int period)
    {
        var range = VatPeriodRange.Calendar(type, 2026, period)!;
        var settlement = new VatSettlement(type, 2026, period, range.From, range.To, "IT", "EUR", null);
        settlement.ApplyCalculation(new VatSettlementFigures { OutputVat = 220m, InputVat = 110m, TaxableTurnover = 1000m, PassiveOperations = 500m, PayableAmount = 110m }, null);
        return settlement;
    }
}
