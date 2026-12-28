// <copyright file="ApiKeyRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Integrations;
using FatturaFacile.Application.Integrations.PublicApi;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Integrations;

/// <summary>Tokens, scopes, key usability, draft numbers and the public validators.</summary>
public sealed class ApiKeyRulesTests
{
    /// <summary>Tokens are random, prefixed and hashed.</summary>
    [Fact]
    public void Tokens_AreRandomAndHashed()
    {
        var first = ApiKeyTokens.Generate();

        Assert.StartsWith(ApiKeyTokens.Prefix, first, StringComparison.Ordinal);
        Assert.NotEqual(first, ApiKeyTokens.Generate());
        Assert.Equal(64, ApiKeyTokens.Hash(first).Length);
        Assert.True(ApiKeyTokens.IsCandidate(first));
        Assert.False(ApiKeyTokens.IsCandidate(null));
        Assert.False(ApiKeyTokens.IsCandidate("sk_nope"));
        Assert.False(ApiKeyTokens.IsCandidate(ApiKeyTokens.Prefix + new string('a', 200)));
    }

    /// <summary>Every scope is bounded by a module; write implies read.</summary>
    [Fact]
    public void Scopes_ResolveAndGrant()
    {
        Assert.All(ApiKeyScopes.All, scope => Assert.NotNull(ApiKeyScopes.Resolve(scope)));
        Assert.Null(ApiKeyScopes.Resolve("payroll:write"));
        Assert.Equal(("invoicing", ModuleAccessLevel.Write), ApiKeyScopes.Resolve(ApiKeyScopes.InvoicesWrite));
        Assert.True(ApiKeyScopes.Grants([ApiKeyScopes.InvoicesWrite], ApiKeyScopes.InvoicesRead));
        Assert.False(ApiKeyScopes.Grants([ApiKeyScopes.InvoicesRead], ApiKeyScopes.InvoicesWrite));
        Assert.False(ApiKeyScopes.Grants([ApiKeyScopes.InvoicesWrite], ApiKeyScopes.ClientsRead));
    }

    /// <summary>A revoked or expired key is unusable.</summary>
    [Fact]
    public void Key_UsableUntilRevokedOrExpired()
    {
        var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        Assert.True(new ApiKey().IsUsable(now));
        Assert.True(new ApiKey { ExpiresAt = now.AddSeconds(1) }.IsUsable(now));
        Assert.False(new ApiKey { ExpiresAt = now }.IsUsable(now));
        Assert.False(new ApiKey { RevokedAt = now }.IsUsable(now));
    }

    /// <summary>Only a provisional number is replaced.</summary>
    [Fact]
    public void DraftNumber_IsReplacedOnce()
    {
        var invoice = new Invoice(Guid.NewGuid(), Invoice.DraftNumberPrefix + "ABC", InvoiceTypes.Standard, new DateOnly(2026, 1, 1), "EUR");

        invoice.AssignIssueNumber("INV-2026-1", 2026, 1);

        Assert.False(invoice.HasDraftNumber());
        Assert.Equal("INV-2026-1", invoice.InvoiceNumber);
        Assert.Equal(1, invoice.SequentialNumber);
        _ = Assert.Throws<InvalidOperationException>(() => invoice.AssignIssueNumber("INV-2026-2", 2026, 2));
    }

    /// <summary>The list validators refuse unknown values.</summary>
    [Fact]
    public void PublicQueries_AreValidated()
    {
        var invoices = new ListPublicInvoicesQueryValidator().Validate(new ListPublicInvoicesQuery("x", "x", "x", null, new string('1', 101), null, null, 0, 201));
        var clients = new ListPublicClientsQueryValidator().Validate(new ListPublicClientsQuery("a", 0, 0));
        var deadlines = new ListPublicF24DeadlinesQueryValidator().Validate(new ListPublicF24DeadlinesQuery(0, null));

        Assert.Equal(7, invoices.Errors.Count);
        Assert.Equal(3, clients.Errors.Count);
        _ = Assert.Single(deadlines.Errors);
    }
}
