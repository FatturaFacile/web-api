// <copyright file="UpdateBomCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Changes a draft revision.</summary>
public sealed record UpdateBomCommand : BomFields, ICommand<BomDto>, ITransactionalRequest
{
    /// <summary>Gets the revision.</summary>
    public Guid Id { get; init; }
}
