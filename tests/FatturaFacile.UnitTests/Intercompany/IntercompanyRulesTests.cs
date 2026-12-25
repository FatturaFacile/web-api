// <copyright file="IntercompanyRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Intercompany;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Intercompany;

/// <summary>Tests of the pure rules of the intercompany module.</summary>
public sealed class IntercompanyRulesTests
{
    [Theory]
    [InlineData(InvoiceTypes.CreditNote, "credit_note")]
    [InlineData(InvoiceTypes.Standard, "invoice")]
    public void KindOf_ReadsTheInvoiceType(string type, string expected)
    {
        var invoice = new Invoice(Guid.NewGuid(), "A-1", type, new DateOnly(2026, 1, 1), "EUR");

        Assert.Equal(expected, IntercompanyMirrorService.KindOf(invoice));
    }

    [Fact]
    public void IdempotencyKey_IsStable_AndDependsOnTheKind()
    {
        var tenant = Guid.NewGuid();
        var document = Guid.NewGuid();

        var key = IntercompanyMirrorService.IdempotencyKey(tenant, document, "invoice");

        Assert.Equal(43, key.Length);
        Assert.StartsWith("ic:", key, StringComparison.Ordinal);
        Assert.Equal(key, IntercompanyMirrorService.IdempotencyKey(tenant, document, "invoice"));
        Assert.NotEqual(key, IntercompanyMirrorService.IdempotencyKey(tenant, document, "credit_note"));
    }

    [Fact]
    public void Numbers_HaveFixedDecimals()
    {
        Assert.Equal("12.5000", IntercompanyNumbers.Amount(12.5m));
        Assert.Equal("1.05000000", IntercompanyNumbers.Rate(1.05m));
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("    ", false)]
    [InlineData("no", false)]
    [InlineData("A real reason", true)]
    public void Reverse_NeedsAReason(string? reason, bool valid)
    {
        var command = new ReverseIntercompanyTransactionCommand(Guid.NewGuid()) { Reason = reason };

        Assert.Equal(valid, new ReverseIntercompanyTransactionCommandValidator().Validate(command).IsValid);
    }

    [Theory]
    [InlineData("2026-01-01", "2026-01-01", true)]
    [InlineData("2026-02-01", "2026-01-01", false)]
    public void Scan_RefusesAReversedRange(string from, string to, bool valid)
    {
        var command = new ScanIntercompanyTransactionsCommand(Guid.NewGuid())
        {
            From = DateOnly.ParseExact(from, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            To = DateOnly.ParseExact(to, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
        };

        Assert.Equal(valid, new ScanIntercompanyTransactionsCommandValidator().Validate(command).IsValid);
    }

    [Fact]
    public void PartyLink_NeedsTwoDifferentEntities()
    {
        var entity = Guid.NewGuid();
        var command = new CreateIntercompanyPartyLinkCommand(Guid.NewGuid()) { EntityTenantId = entity, CounterpartyTenantId = entity, ContactId = Guid.NewGuid(), Role = "owner" };

        var errors = new CreateIntercompanyPartyLinkCommandValidator().Validate(command).Errors.Select(e => e.PropertyName);

        Assert.Equal(["counterparty_tenant_id", "role"], errors.Order(StringComparer.Ordinal));
    }
}
