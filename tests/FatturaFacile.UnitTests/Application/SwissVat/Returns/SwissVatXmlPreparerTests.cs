// <copyright file="SwissVatXmlPreparerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Returns;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Returns;

public sealed class SwissVatXmlPreparerTests
{
    private readonly SwissVatHarness _world = new();

    [Fact]
    public async Task Prepare_FallsBackToTheTenantIdentifierButStillRequiresAConfiguredUid()
    {
        _world.Tenant.SetFiscalIdentifiers(null, null, "CHE-116.281.710");
        _world.Translator
            .Setup(t => t.TranslateAsync("swiss_vat.errors.uid_mwst_missing", It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("UID mancante");
        var swissReturn = await _world.CalculateAsync();

        var document = await _world.Preparer.PrepareAsync(swissReturn, CancellationToken.None);

        Assert.Contains(SwissVatHarness.ValidUid, document.Xml, StringComparison.Ordinal);
        Assert.Contains("declarationForm>050<", document.Xml, StringComparison.Ordinal);
        Assert.Equal(["UID mancante"], document.Validation.Errors);
        Assert.True(document.Quadratura.Checks.Single(c => string.Equals(c.Code, "Q8_UID_MWST_PRESENT", StringComparison.Ordinal)).Passed);
    }

    [Fact]
    public async Task Prepare_ChecksTheDigitOfTheConfiguredUid()
    {
        _world.Configure(SwissVatConfigValues.Defaults with { UidMwst = "CHE-123.456.789 MWST" });
        var swissReturn = await _world.CalculateAsync();

        var document = await _world.Preparer.PrepareAsync(swissReturn, CancellationToken.None);

        Assert.False(document.Validation.Valid);
        Assert.Single(document.Validation.BusinessErrors);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _world.Preparer.PrepareAsync(null!, CancellationToken.None));
    }

    [Fact]
    public void FileName_UsesThePeriod() => Assert.Equal("suissetax-ech0217-2026-S1.xml", SwissVatXmlPreparer.FileName("2026-S1"));
}
