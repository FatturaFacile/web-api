// <copyright file="LinkProcurementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Records the procurement document of a purchase suggestion.</summary>
public sealed record LinkProcurementCommand : ICommand<MrpPlannedOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the planned order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the document type.</summary>
    public Optional<string?> ProcurementDocumentType { get; init; }

    /// <summary>Gets the document.</summary>
    public Optional<Guid?> ProcurementDocumentId { get; init; }
}
