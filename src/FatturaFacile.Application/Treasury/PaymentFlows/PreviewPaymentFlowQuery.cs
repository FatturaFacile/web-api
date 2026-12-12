// <copyright file="PreviewPaymentFlowQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>Checks the payments against the rules of the flow and renders the file; nothing is stored.</summary>
public sealed record PreviewPaymentFlowQuery : IQuery<PaymentFlowFileDto>, IPaymentFlowRequest
{
    /// <inheritdoc/>
    public Optional<string?> Flow { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> BankAccountId { get; init; }

    /// <inheritdoc/>
    public Optional<DateOnly?> ExecutionDate { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Currency { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Cuc { get; init; }

    /// <inheritdoc/>
    public Optional<string?> CategoryPurpose { get; init; }

    /// <inheritdoc/>
    public Optional<string?> ChargeBearer { get; init; }

    /// <inheritdoc/>
    public Optional<IReadOnlyList<PaymentFlowLineInput>?> Lines { get; init; }
}
