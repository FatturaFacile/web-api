// <copyright file="UpdateCmmsAssetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Changes an asset.</summary>
public sealed record UpdateCmmsAssetCommand : CmmsAssetFields, ICommand<CmmsAssetDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the parent asset, which only the move operation may change.</summary>
    public Optional<Guid?> ParentId { get; init; }
}
