// <copyright file="UpdateCashPoolCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>Changes a cash pool structure; the fields that are not sent keep their value.</summary>
public sealed record UpdateCashPoolCommand : CashPoolFields, ICommand<CashPoolDto>, ITransactionalRequest
{
    /// <summary>Gets the pool.</summary>
    public Guid Id { get; init; }
}
