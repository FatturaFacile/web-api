// <copyright file="ToleranceRuleHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;

using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ToleranceRuleHandlersTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;

    public ToleranceRuleHandlersTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Create_StoresTheRule()
    {
        var dto = await _harness.Send(new CreateToleranceRuleCommand(Input()));

        Assert.Equal("Default", dto.Name);
        Assert.Equal(5m, dto.PriceTolerancePercent);
        Assert.True(dto.IsActive);
        Assert.Single(_harness.Repository<InvoiceMatchToleranceRule>().Items);
        Assert.Equal(_harness.Tenant, _harness.Repository<InvoiceMatchToleranceRule>().Items[0].TenantId);
    }

    [Fact]
    public async Task List_ReturnsTheMostSpecificRulesFirst()
    {
        var (supplier, _, _) = _data.AddOrder();
        _ = await _harness.Send(new CreateToleranceRuleCommand(Input()));
        _ = await _harness.Send(new CreateToleranceRuleCommand(Input("supplier", supplier)));

        var rules = await _harness.Send(new ListToleranceRulesQuery());

        Assert.Equal(["supplier", "tenant"], [.. rules.Select(r => r.Scope)]);
    }

    [Fact]
    public async Task Update_ReplacesTheRule()
    {
        var created = await _harness.Send(new CreateToleranceRuleCommand(Input()));
        var change = Input();

        var dto = await _harness.Send(new UpdateToleranceRuleCommand(created.Id, new ToleranceRuleInput { Name = "Renamed", Scope = "tenant", PriceTolerancePercent = 1m, PriceToleranceAmount = 2m }));

        Assert.Equal("Renamed", dto.Name);
        Assert.Equal(1m, dto.PriceTolerancePercent);
        Assert.NotNull(change);
    }

    [Fact]
    public async Task Delete_RemovesTheRule()
    {
        var created = await _harness.Send(new CreateToleranceRuleCommand(Input()));

        var result = await _harness.Send(new DeleteToleranceRuleCommand(created.Id));

        Assert.True(result);
        Assert.Empty(_harness.Repository<InvoiceMatchToleranceRule>().Items);
    }

    [Fact]
    public async Task UnknownRules_AreNotFound()
    {
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new UpdateToleranceRuleCommand(Guid.NewGuid(), Input())));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new DeleteToleranceRuleCommand(Guid.NewGuid())));
    }

    [Fact]
    public async Task Validators_CheckTheRule()
    {
        Assert.Empty(await _harness.ValidateAsync(new CreateToleranceRuleCommand(Input())));
        Assert.Empty(await _harness.ValidateAsync(new CreateToleranceRuleCommand(Input("supplier", Guid.NewGuid()))));
        var empty = await _harness.ValidateAsync(new CreateToleranceRuleCommand(new ToleranceRuleInput()));
        Assert.Contains("name", empty.Keys);
        Assert.Contains("scope", empty.Keys);
        Assert.Contains("price_tolerance_percent", empty.Keys);
        Assert.Contains("price_tolerance_amount", empty.Keys);
        Assert.Contains("supplier_id", (await _harness.ValidateAsync(new CreateToleranceRuleCommand(Input("supplier")))).Keys);
        Assert.Contains("item_category", (await _harness.ValidateAsync(new CreateToleranceRuleCommand(Input("item_category")))).Keys);
        Assert.Contains("scope", (await _harness.ValidateAsync(new CreateToleranceRuleCommand(Input("bogus")))).Keys);
        var tooHigh = Input();
        Assert.Contains("price_tolerance_percent", (await _harness.ValidateAsync(new UpdateToleranceRuleCommand(Guid.NewGuid(), new ToleranceRuleInput { Name = tooHigh.Name, Scope = "tenant", PriceTolerancePercent = 101m, PriceToleranceAmount = 1m }))).Keys);
        Assert.Contains("priority", (await _harness.ValidateAsync(new CreateToleranceRuleCommand(new ToleranceRuleInput { Name = "N", Scope = "tenant", PriceTolerancePercent = 1m, PriceToleranceAmount = 1m, Priority = 0 }))).Keys);
        Assert.Contains("match_type", (await _harness.ValidateAsync(new CreateToleranceRuleCommand(new ToleranceRuleInput { Name = "N", Scope = "tenant", PriceTolerancePercent = 1m, PriceToleranceAmount = 1m, MatchType = "x" }))).Keys);
        Assert.Contains("currency", (await _harness.ValidateAsync(new CreateToleranceRuleCommand(new ToleranceRuleInput { Name = "N", Scope = "tenant", PriceTolerancePercent = 1m, PriceToleranceAmount = 1m, Currency = "EURO" }))).Keys);
    }

    private static ToleranceRuleInput Input(string scope = "tenant", Guid? supplier = null) => new()
    {
        Name = "Default",
        Scope = scope,
        SupplierId = supplier,
        PriceTolerancePercent = 5m,
        PriceToleranceAmount = 10m,
    };
}
