// <copyright file="RfqRecipientResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqRecipientResolverTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task ResolveAsync_UsesTheTrimmedEmailOfTheContactAndTheNameOfTheSupplier()
    {
        var supplier = _harness.AddSupplier(name: "Acme SA");
        ContactOf(supplier).SetChannels("  buyer@acme.test ", null);

        var recipient = await ResolveAsync(supplier);

        Assert.Equal(("buyer@acme.test", "Acme SA"), (recipient.Email, recipient.SupplierName));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ResolveAsync_HasNoEmailWhenTheContactHasNone(string? email)
    {
        var supplier = _harness.AddSupplier();
        ProcurementHarness.SetProperty(ContactOf(supplier), nameof(Contact.Email), email);

        Assert.Null((await ResolveAsync(supplier)).Email);
    }

    [Fact]
    public async Task ResolveAsync_HasNoEmailWhenTheContactIsGone()
    {
        var supplier = _harness.AddSupplier();
        _ = _harness.Repository<Contact>().Items.Remove(ContactOf(supplier));
        _ = _harness.UseTenantRecord("EUR");

        var recipient = await ResolveAsync(supplier);

        Assert.Null(recipient.Email);
        Assert.Equal("de", recipient.Locale);
    }

    [Fact]
    public async Task ResolveAsync_FindsTheContactOfTheSupplierByItsOwnIdentifierWithoutALink()
    {
        var supplier = _harness.AddSupplier();
        ContactOf(supplier).SetChannels("buyer@acme.test", null);
        supplier.SetContact(null);

        Assert.Equal("buyer@acme.test", (await ResolveAsync(supplier)).Email);
    }

    [Theory]
    [InlineData("DE", "de")]
    [InlineData("AT", "de")]
    [InlineData("CH", "de")]
    [InlineData("FR", "fr")]
    [InlineData("BE", "fr")]
    [InlineData("LU", "fr")]
    [InlineData("IT", "it")]
    [InlineData("SM", "it")]
    [InlineData("VA", "it")]
    [InlineData("US", "en")]
    [InlineData("JP", "en")]
    public async Task ResolveAsync_DerivesTheLanguageFromTheCountryOfTheContact(string country, string expected)
    {
        var supplier = _harness.AddSupplier();
        ContactOf(supplier).ChangeCountry(country);

        Assert.Equal(expected, (await ResolveAsync(supplier)).Locale);
    }

    [Fact]
    public async Task ResolveAsync_FallsBackToItalianWithoutAContactOrATenant()
    {
        var supplier = _harness.AddSupplier();
        _ = _harness.Repository<Contact>().Items.Remove(ContactOf(supplier));

        var recipient = await ResolveAsync(supplier);

        Assert.Equal("it", recipient.Locale);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ "{\"locale\":\"FR\"}", "fr")]
    [InlineData(/*lang=json,strict*/ "{\"locale\":\"es\",\"language\":\"de\"}", "de")]
    [InlineData(/*lang=json,strict*/ "{\"language\":\"en\"}", "en")]
    [InlineData(/*lang=json,strict*/ "{\"locale\":\"it\",\"language\":\"fr\"}", "it")]
    public async Task ResolveAsync_PrefersTheLanguageOfTheMetadataOfTheSupplier(string metadata, string expected)
    {
        var supplier = _harness.AddSupplier();
        ContactOf(supplier).ChangeCountry("US");
        supplier.SetMetadata(metadata);

        Assert.Equal(expected, (await ResolveAsync(supplier)).Locale);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData(/*lang=json,strict*/ "{\"locale\":\"es\"}")]
    [InlineData(/*lang=json,strict*/ "{\"locale\":5}")]
    [InlineData(/*lang=json,strict*/ "{\"locale\":null}")]
    [InlineData("[]")]
    [InlineData("\"de\"")]
    [InlineData("not json")]
    public async Task ResolveAsync_IgnoresMetadataThatNamesNoSupportedLanguage(string metadata)
    {
        var supplier = _harness.AddSupplier();
        ContactOf(supplier).ChangeCountry("FR");
        supplier.SetMetadata(metadata);

        Assert.Equal("fr", (await ResolveAsync(supplier)).Locale);
    }

    [Fact]
    public Task ResolveAsync_RejectsAMissingSupplier() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<RfqRecipientResolver>().ResolveAsync(null!, CancellationToken.None));

    private Contact ContactOf(Supplier supplier) => _harness.Repository<Contact>().Items.Single(c => c.Id == supplier.Id);

    private Task<RfqRecipient> ResolveAsync(Supplier supplier) => _harness.Service<RfqRecipientResolver>().ResolveAsync(supplier, CancellationToken.None);
}
