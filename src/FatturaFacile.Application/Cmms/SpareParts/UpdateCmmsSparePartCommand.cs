// <copyright file="UpdateCmmsSparePartCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>Changes a spare part; its asset and product stay.</summary>
public sealed record UpdateCmmsSparePartCommand : CmmsSparePartFields, ICommand<CmmsSparePartDto>, ITransactionalRequest
{
    /// <summary>Gets the spare part.</summary>
    public Guid Id { get; init; }
}
