// <copyright file="IntercompanyRunFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Intercompany;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// A group of the active tenant with its parent and a subsidiary, a run of it, and the real run services of the intercompany module
/// on in-memory repositories.
/// </summary>
public sealed class IntercompanyRunFixtures
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IntercompanyRunFixtures"/> class.
    /// </summary>
    public IntercompanyRunFixtures()
    {
        Mapper = new MapperConfiguration(c => c.AddProfile<IntercompanyMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
        Group = Harness.AddGroup();
        Group.AssignTenant(Harness.Parent.Id);
        _ = Harness.AddMember(Group, Harness.Parent);
        _ = Harness.AddMember(Group, Harness.Subsidiary);
        Run = new ConsolidationRun(Group.Id, Data.Period.Id, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), 1, "EUR", "fingerprint");
        Run.AssignTenant(Harness.Parent.Id);
        Harness.Runs.Items.Add(Run);
        Scope = new IntercompanyGroupScope(Harness.Groups, Harness.Members, Harness.Directory);
        Access = new IntercompanyRunAccess(Harness.Runs, Scope);
        Workflows = new IntercompanyRunWorkflows(Rows, Events, Manual, Mapper);
        Validator = new IntercompanyScopeValidator(Data.Periods, Data.Years, Harness.Members, Data.PeriodRates, Data.Ledgers.Object, Data.Rates);
    }

    /// <summary>Gets the consolidation data: calendar, rates and ledgers.</summary>
    public ConsolidationRunFixtures Data { get; } = new();

    /// <summary>Gets the consolidation harness.</summary>
    public ConsolidationHarness Harness => Data.Harness;

    /// <summary>Gets the group.</summary>
    public ConsolidationGroup Group { get; }

    /// <summary>Gets the run.</summary>
    public ConsolidationRun Run { get; }

    /// <summary>Gets the mapper.</summary>
    public IMapper Mapper { get; }

    /// <summary>Gets the workflow rows.</summary>
    public InMemoryRepository<IntercompanyRunWorkflow> Rows { get; } = new();

    /// <summary>Gets the workflow events.</summary>
    public InMemoryRepository<IntercompanyRunWorkflowEvent> Events { get; } = new();

    /// <summary>Gets the manual adjustments.</summary>
    public InMemoryRepository<IntercompanyManualAdjustment> Manual { get; } = new();

    /// <summary>Gets the group access.</summary>
    public IntercompanyGroupScope Scope { get; }

    /// <summary>Gets the run access.</summary>
    public IntercompanyRunAccess Access { get; }

    /// <summary>Gets the run workflow.</summary>
    public IntercompanyRunWorkflows Workflows { get; }

    /// <summary>Gets the scope validator.</summary>
    public IntercompanyScopeValidator Validator { get; }
}
