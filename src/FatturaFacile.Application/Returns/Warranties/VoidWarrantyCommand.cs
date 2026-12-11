// <copyright file="VoidWarrantyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Voids a warranty registered by mistake or whose unit was returned and refunded ("POST /api/v1/returns/warranties/{id}/void").
/// </summary>
public sealed record VoidWarrantyCommand : ICommand<WarrantyDto>, ITransactionalRequest
{
    /// <summary>Gets the warranty.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets why the warranty is voided (required, at most 2000 characters).</summary>
    public Optional<string?> Reason { get; init; }
}
