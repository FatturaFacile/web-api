// <copyright file="SaveRequisitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Creates a requisition ("POST .../purchase-requisitions" or "POST .../requisitions") or updates the supplied fields of one
/// (PUT). Supplied lines replace the stored ones.
/// </summary>
/// <param name="Id">The requisition to update, or <see langword="null"/> to create one.</param>
/// <param name="Legacy">Whether the legacy ("requisitions") rules and vocabulary apply.</param>
public sealed record SaveRequisitionCommand(Guid? Id = null, bool Legacy = false) : ICommand<RequisitionDto>, ITransactionalRequest
{
    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the department.</summary>
    public Optional<Guid?> DepartmentId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the urgency.</summary>
    public Optional<string?> Urgency { get; init; }

    /// <summary>Gets the requested delivery date.</summary>
    public Optional<DateOnly?> RequestedDeliveryDate { get; init; }

    /// <summary>Gets the economic justification.</summary>
    public Optional<string?> EconomicJustification { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the lines.</summary>
    public Optional<IReadOnlyList<RequisitionLineInput>?> Lines { get; init; }
}
