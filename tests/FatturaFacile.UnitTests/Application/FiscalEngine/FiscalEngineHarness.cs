// <copyright file="FiscalEngineHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FiscalEngine.Engines;
using FatturaFacile.Application.FiscalEngine.Rules;
using FatturaFacile.Domain.FiscalEngine;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.FiscalEngine;

/// <summary>
/// The fiscal engine over in-memory rules.
/// </summary>
public sealed class FiscalEngineHarness
{
    public FiscalEngineHarness()
    {
        Tenant.SetupGet(t => t.TenantId).Returns(TenantId);
        Clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 6, 10, 12, 0, 0, DateTimeKind.Utc));
        Lookup = new FiscalRuleLookup(Rules);
        Writer = new FiscalRuleWriter(Rules, Tenant.Object);
        Engines = new FiscalEngineRegistry([new SwissFiscalEngine(Lookup), new ItalianFiscalEngine(Lookup)], Lookup);
    }

    public Guid TenantId { get; } = Guid.NewGuid();

    public InMemoryRepository<FiscalRule> Rules { get; } = new();

    public Mock<ITenantProvider> Tenant { get; } = new();

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public FiscalRuleLookup Lookup { get; }

    public FiscalRuleWriter Writer { get; }

    public FiscalEngineRegistry Engines { get; }

    public FiscalRule Add(
        string country,
        string type,
        string code,
        decimal? value,
        (DateOnly From, DateOnly? To)? period = null,
        bool own = false,
        bool active = true)
    {
        var rule = new FiscalRule(country, type, code);
        rule.AssignTenant(own ? TenantId : null);
        rule.SetValue(value, null);
        var (from, to) = period ?? (new DateOnly(2020, 1, 1), null);
        rule.SetPeriod(from, to, active);
        Rules.Items.Add(rule);
        return rule;
    }
}
