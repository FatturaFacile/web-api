// <copyright file="ReplaceBomCoProductsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Replaces the co/by-products of a draft revision.</summary>
public sealed record ReplaceBomCoProductsCommand : ICommand<BomCoProductsResultDto>, ITransactionalRequest
{
    /// <summary>Gets the revision.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the outputs.</summary>
    public Optional<IReadOnlyList<BomCoProductInput>?> CoProducts { get; init; }
}
