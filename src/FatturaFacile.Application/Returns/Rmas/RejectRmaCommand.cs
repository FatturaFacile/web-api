// <copyright file="RejectRmaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Refuses a return that is requested, approved or inspected ("POST /api/v1/returns/rmas/{id}/reject"); only an approver can.
/// </summary>
public sealed record RejectRmaCommand : ICommand<RmaDto>, ITransactionalRequest
{
    /// <summary>The longest reason.</summary>
    public const int ReasonMaxLength = 2000;

    /// <summary>Gets the return.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets why the return is refused.</summary>
    public Optional<string?> Reason { get; init; }
}
