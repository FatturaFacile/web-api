// <copyright file="SaveQcRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// Saves the incoming quality-control protocol of a scope, replacing the one already set ("PUT /api/v1/goods-receipts/qc-rules").
/// </summary>
public sealed record SaveQcRuleCommand : ICommand<QcRuleDto>, ITransactionalRequest
{
    /// <summary>Gets the scope (required: item, item_category or supplier).</summary>
    public Optional<string?> ScopeType { get; init; }

    /// <summary>Gets the record of the scope (required).</summary>
    public Optional<Guid?> ScopeId { get; init; }

    /// <summary>Gets a value indicating whether the goods of the scope need an inspection (required).</summary>
    public Optional<bool?> IsRequired { get; init; }

    /// <summary>Gets the notes (at most 2000 characters).</summary>
    public Optional<string?> Notes { get; init; }
}
