// <copyright file="BlanketAgreementLineStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.BlanketAgreements;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.BlanketAgreements;

public sealed class BlanketAgreementLineStoreTests
{
    private readonly BlanketAgreementHarness _harness = new();

    [Fact]
    public async Task List_ReturnsTheLinesOfTheAgreementInOrder()
    {
        var agreement = _harness.AddAgreement();
        _ = _harness.AddLine(agreement, "Third", 3);
        _ = _harness.AddLine(agreement, "First", 1);
        _ = _harness.AddLine(agreement, "Second", 2);
        _ = _harness.AddLine(_harness.AddAgreement(number: "BA-2026-0002"), "Foreign", 1);

        var lines = await _harness.Store.ListAsync(agreement.Id, CancellationToken.None);

        Assert.Equal(["First", "Second", "Third"], lines.Select(l => l.Description));
    }

    [Fact]
    public Task Write_NullArguments_Throw()
    {
        var agreement = _harness.AddAgreement();

        return Task.WhenAll(
            Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Store.WriteAsync(null!, [], null, replace: false, CancellationToken.None)),
            Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Store.WriteAsync(agreement, null!, null, replace: false, CancellationToken.None)));
    }

    [Fact]
    public async Task Write_Replace_RemovesTheStaleLinesOfTheAgreementOnly()
    {
        var agreement = _harness.AddAgreement();
        var stale = _harness.AddLine(agreement, "Stale");
        var foreign = _harness.AddLine(_harness.AddAgreement(number: "BA-2026-0002"), "Foreign");

        await _harness.Store.WriteAsync(agreement, [Input("Fresh")], null, replace: true, CancellationToken.None);

        Assert.DoesNotContain(stale, _harness.Lines.Items);
        Assert.Contains(foreign, _harness.Lines.Items);
        Assert.Equal(["Foreign", "Fresh"], _harness.Lines.Items.Select(l => l.Description).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Write_WithoutReplace_KeepsTheExistingLines()
    {
        var agreement = _harness.AddAgreement();
        var existing = _harness.AddLine(agreement, "Existing");

        await _harness.Store.WriteAsync(agreement, [Input("Added")], null, replace: false, CancellationToken.None);

        Assert.Contains(existing, _harness.Lines.Items);
        Assert.Equal(2, _harness.Lines.Items.Count);
    }

    [Fact]
    public async Task Write_NumbersTheLinesFromOneAndUsesTheTenantOfTheAgreement()
    {
        var tenant = Guid.NewGuid();
        var agreement = _harness.AddAgreement();
        agreement.AssignTenant(tenant);

        await _harness.Store.WriteAsync(agreement, [Input("A"), Input("B")], null, replace: false, CancellationToken.None);

        Assert.Equal([1, 2], _harness.Lines.Added.Select(l => l.LineNumber));
        Assert.All(_harness.Lines.Added, l => Assert.Equal((tenant, agreement.Id), (l.TenantId, l.BlanketAgreementId)));
    }

    [Fact]
    public async Task Write_AnAgreementWithoutTenant_UsesTheCurrentTenant()
    {
        var agreement = new BlanketAgreement(Guid.NewGuid(), "BA-1", BlanketAgreementTypes.QuantityBased, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));

        await _harness.Store.WriteAsync(agreement, [Input("A")], null, replace: false, CancellationToken.None);

        Assert.Equal(_harness.Sales.TenantId, Assert.Single(_harness.Lines.Added).TenantId);
    }

    [Fact]
    public async Task Write_QuantityBased_CommitsTheNetValueOfTheLines()
    {
        var agreement = _harness.AddAgreement();

        await _harness.Store.WriteAsync(agreement, [Input("A", 10m, 100m, 10m, amount: 1m), Input("B", 2m, 50m)], committedAmount: 9999m, replace: false, CancellationToken.None);

        Assert.Equal(1000m, agreement.TotalCommittedAmount);
        Assert.Equal([900m, 100m], _harness.Lines.Added.Select(l => l.TargetAmount));
    }

    [Fact]
    public async Task Write_ValueBased_UsesTheStatedLineAmountsAndTheStatedTotal()
    {
        var agreement = _harness.AddAgreement(BlanketAgreementTypes.ValueBased);

        await _harness.Store.WriteAsync(agreement, [Input("A", 1m, 10m, amount: 700m), Input("B", 2m, 10m)], committedAmount: 5000m, replace: false, CancellationToken.None);

        Assert.Equal(5000m, agreement.TotalCommittedAmount);
        Assert.Equal([700m, 20m], _harness.Lines.Added.Select(l => l.TargetAmount));
    }

    [Fact]
    public async Task Write_ValueBased_WithoutAStatedTotal_SumsTheLineAmounts()
    {
        var agreement = _harness.AddAgreement(BlanketAgreementTypes.ValueBased);

        await _harness.Store.WriteAsync(agreement, [Input("A", 1m, 10m, amount: 700m), Input("B", 2m, 10m)], committedAmount: null, replace: false, CancellationToken.None);

        Assert.Equal(720m, agreement.TotalCommittedAmount);
    }

    [Fact]
    public async Task Write_FillsTheDefaultsOfAnEmptyInput()
    {
        var agreement = _harness.AddAgreement();

        await _harness.Store.WriteAsync(agreement, [new BlanketAgreementLineInput(null, null, null, null, null, null, null, null, null)], null, replace: false, CancellationToken.None);

        var line = Assert.Single(_harness.Lines.Added);
        Assert.Equal((BlanketAgreementLineStore.DefaultDescription, "EA", 0m, 0m, 0m, 0m), (line.Description, line.UnitOfMeasure, line.TargetQuantity, line.UnitPrice, line.TaxRate, line.DiscountPercent));
        Assert.Null(line.ProductId);
        Assert.Null(line.DeliverySchedule);
        Assert.Equal(0m, agreement.TotalCommittedAmount);
    }

    [Fact]
    public async Task Write_KeepsTheProductTheUnitAndTheSchedule()
    {
        var product = Guid.NewGuid();
        var agreement = _harness.AddAgreement();

        await _harness.Store.WriteAsync(
            agreement,
            [new BlanketAgreementLineInput(product, "Widget", "KG", 3m, 10m, 5m, 22m, null, /*lang=json,strict*/ "[{\"date\":\"2026-09-01\"}]")],
            null,
            replace: false,
            CancellationToken.None);

        var line = Assert.Single(_harness.Lines.Added);
        Assert.Equal((product, "KG", 5m, 22m, /*lang=json,strict*/ "[{\"date\":\"2026-09-01\"}]"), (line.ProductId, line.UnitOfMeasure, line.DiscountPercent, line.TaxRate, line.DeliverySchedule));
        Assert.Equal(28.5m, line.TargetAmount);
    }

    [Fact]
    public Task Register_NullArguments_Throw()
    {
        var from = new DateOnly(2026, 1, 1);
        var to = new DateOnly(2026, 12, 31);

        return Task.WhenAll(
            Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Registrar.RegisterAsync(Guid.NewGuid(), null!, from, to, _ => { }, [], null, CancellationToken.None)),
            Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Registrar.RegisterAsync(Guid.NewGuid(), "quantity_based", from, to, null!, [], null, CancellationToken.None)),
            Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Registrar.RegisterAsync(Guid.NewGuid(), "quantity_based", from, to, _ => { }, null!, null, CancellationToken.None)));
    }

    [Fact]
    public async Task Register_NumbersTheAgreementFromTheYearOfItsStartAndStoresIt()
    {
        var contact = Guid.NewGuid();

        var agreement = await _harness.Registrar.RegisterAsync(
            contact,
            BlanketAgreementTypes.ValueBased,
            new DateOnly(2027, 3, 1),
            new DateOnly(2027, 9, 30),
            created => created.SetTerms("CHF", 1m, BlanketPricingLockModes.FixedContractPrice, 0m, null, null, "configured"),
            [Input("A", 1m, 10m, amount: 100m)],
            committedAmount: 250m,
            CancellationToken.None);

        Assert.Equal(("BA-2027-0001", contact, "CHF", "configured", 250m), (agreement.AgreementNumber, agreement.ContactId, agreement.CurrencyCode, agreement.Notes, agreement.TotalCommittedAmount));
        Assert.Same(agreement, Assert.Single(_harness.Agreements.Added));
        Assert.Equal(agreement.Id, Assert.Single(_harness.Lines.Added).BlanketAgreementId);
    }

    private static BlanketAgreementLineInput Input(string description, decimal? quantity = 1m, decimal? price = 10m, decimal? discount = null, decimal? amount = null) =>
        new(null, description, null, quantity, price, discount, 0m, amount, null);
}
