// <copyright file="CreateCmmsSparePartCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>Adds a spare part to an asset.</summary>
public sealed record CreateCmmsSparePartCommand : CmmsSparePartFields, ICommand<CmmsSparePartDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid? AssetId { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }
}
