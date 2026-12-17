// <copyright file="ReviseBomWithChangeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProductionMasterData.Boms;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Creates a draft BOM, or revises a released one through an engineering change.</summary>
public sealed record ReviseBomWithChangeCommand : BomFields, ICommand<BomRevisionResultDto>, ITransactionalRequest
{
    /// <summary>Gets the released revision to revise.</summary>
    public Optional<Guid?> SourceBomId { get; init; }

    /// <summary>Gets the title of the change.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the reason of the change.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the label of the new revision.</summary>
    public Optional<string?> NewRevision { get; init; }
}
