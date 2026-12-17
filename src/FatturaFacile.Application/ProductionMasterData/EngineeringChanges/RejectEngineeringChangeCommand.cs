// <copyright file="RejectEngineeringChangeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>Rejects a submitted change.</summary>
public sealed record RejectEngineeringChangeCommand : ICommand<EngineeringChangeDto>, ITransactionalRequest
{
    /// <summary>Gets the change.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
