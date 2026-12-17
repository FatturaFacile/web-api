// <copyright file="MoveCmmsAssetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Moves an asset, with its subtree, under another parent or to the root.</summary>
public sealed record MoveCmmsAssetCommand : ICommand<CmmsAssetDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the new parent; the field must be sent, null moves to the root.</summary>
    public Optional<Guid?> ParentId { get; init; }
}
