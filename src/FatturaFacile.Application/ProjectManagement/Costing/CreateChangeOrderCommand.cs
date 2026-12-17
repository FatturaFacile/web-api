// <copyright file="CreateChangeOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Registers a change order.</summary>
public sealed record CreateChangeOrderCommand : ICommand<ChangeOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the number.</summary>
    public Optional<string?> OrderNumber { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the scope.</summary>
    public Optional<string?> ScopeDescription { get; init; }

    /// <summary>Gets the cost impact.</summary>
    public Optional<decimal?> CostImpactAmount { get; init; }

    /// <summary>Gets the revenue impact.</summary>
    public Optional<decimal?> RevenueImpactAmount { get; init; }

    /// <summary>Gets the schedule impact.</summary>
    public Optional<int?> ScheduleImpactDays { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<ChangeOrderLineInput> Lines { get; init; } = [];
}
