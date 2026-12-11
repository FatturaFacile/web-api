// <copyright file="PreviewDepositResolutionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Deposits;

/// <summary>
/// Previews the accounting of a way out of a held deposit: the lines it will post.
/// </summary>
/// <param name="ChainId">The chain.</param>
/// <param name="DepositId">The deposit.</param>
public sealed record PreviewDepositResolutionQuery(Guid ChainId, Guid DepositId) : IQuery<DepositResolutionPreviewDto>
{
    /// <summary>Gets the way out (required).</summary>
    public Optional<string?> Resolution { get; init; }

    /// <summary>Gets the day of the resolution.</summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>Gets the refund mode, "single" or "double" (required for a refund).</summary>
    public Optional<string?> RefundMode { get; init; }

    /// <summary>Gets the account a refund is paid from.</summary>
    public Optional<string?> PaymentAccount { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
