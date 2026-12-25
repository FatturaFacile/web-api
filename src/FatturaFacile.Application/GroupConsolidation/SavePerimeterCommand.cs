// <copyright file="SavePerimeterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Creates a perimeter, or changes it; a field that is not sent keeps its value.</summary>
public sealed record SavePerimeterCommand : ICommand<PerimeterDto>, ITransactionalRequest
{
    /// <summary>Gets the perimeter to change; null to create.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the holding company.</summary>
    public Optional<Guid?> HoldingTenantId { get; init; }

    /// <summary>Gets the presentation currency.</summary>
    public Optional<string?> PresentationCurrency { get; init; }

    /// <summary>Gets the accounting standard.</summary>
    public Optional<string?> AccountingStandard { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public Optional<int?> FiscalYear { get; init; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> PeriodStart { get; init; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> PeriodEnd { get; init; }

    /// <summary>Gets the exchange tolerance.</summary>
    public Optional<decimal?> FxTolerance { get; init; }

    /// <summary>Gets the in transit tolerance.</summary>
    public Optional<decimal?> InTransitTolerance { get; init; }
}
