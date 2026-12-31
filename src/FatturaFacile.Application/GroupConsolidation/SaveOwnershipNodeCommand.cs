// <copyright file="SaveOwnershipNodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Adds an entity to a perimeter, or changes it; a field that is not sent keeps its value.</summary>
public sealed record SaveOwnershipNodeCommand : ICommand<NodeDto>, ITransactionalRequest
{
    /// <summary>Gets the node to change; null to create.</summary>
    public Guid? NodeId { get; init; }

    /// <summary>Gets the perimeter of a new node.</summary>
    public Guid? PerimeterId { get; init; }

    /// <summary>Gets the parent node.</summary>
    public Optional<Guid?> ParentNodeId { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the company.</summary>
    public Optional<Guid?> CompanyTenantId { get; init; }

    /// <summary>Gets the country.</summary>
    public Optional<string?> Country { get; init; }

    /// <summary>Gets the functional currency.</summary>
    public Optional<string?> FunctionalCurrency { get; init; }

    /// <summary>Gets the share held by the parent.</summary>
    public Optional<decimal?> DirectOwnershipPct { get; init; }

    /// <summary>Gets the consolidation method.</summary>
    public Optional<string?> ConsolidationMethod { get; init; }

    /// <summary>Gets the acquisition date.</summary>
    public Optional<DateOnly?> AcquisitionDate { get; init; }

    /// <summary>Gets the acquisition cost.</summary>
    public Optional<decimal?> AcquisitionCost { get; init; }

    /// <summary>Gets the net equity at acquisition.</summary>
    public Optional<decimal?> NetEquityAtAcquisition { get; init; }

    /// <summary>Gets the fair value step-up.</summary>
    public Optional<decimal?> FairValueStepup { get; init; }

    /// <summary>Gets the goodwill policy.</summary>
    public Optional<string?> GoodwillPolicy { get; init; }

    /// <summary>Gets the amortization years.</summary>
    public Optional<int?> GoodwillAmortizationYears { get; init; }

    /// <summary>Gets the tax rate.</summary>
    public Optional<decimal?> TaxRatePct { get; init; }
}
