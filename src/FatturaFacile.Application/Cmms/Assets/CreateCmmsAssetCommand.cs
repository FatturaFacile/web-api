// <copyright file="CreateCmmsAssetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Registers an asset.</summary>
public sealed record CreateCmmsAssetCommand : CmmsAssetFields, ICommand<CmmsAssetDto>, ITransactionalRequest
{
    /// <summary>Gets the parent asset.</summary>
    public Guid? ParentId { get; init; }
}
