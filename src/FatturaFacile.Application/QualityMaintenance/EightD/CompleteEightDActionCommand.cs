// <copyright file="CompleteEightDActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Completes an 8D action with its evidence.</summary>
public sealed record CompleteEightDActionCommand : ICommand<EightDActionDto>, ITransactionalRequest
{
    /// <summary>Gets the report.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the action.</summary>
    public Guid ActionId { get; init; }

    /// <summary>Gets the evidence document.</summary>
    public Optional<Guid?> EvidenceDocumentId { get; init; }

    /// <summary>Gets the evidence notes.</summary>
    public Optional<string?> EvidenceNotes { get; init; }
}
