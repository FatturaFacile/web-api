// <copyright file="UpdateCenterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Changes the fields of a center that were sent; a move re-validates the tree.</summary>
public sealed record UpdateCenterCommand : CenterFields, ICommand<CenterDto>, ITransactionalRequest
{
    /// <summary>Gets the center.</summary>
    public Guid Id { get; init; }
}
