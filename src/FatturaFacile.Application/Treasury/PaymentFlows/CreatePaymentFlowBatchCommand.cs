// <copyright file="CreatePaymentFlowBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.PaymentBatches;

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>Checks the payments and stores them as a draft payment batch.</summary>
public sealed record CreatePaymentFlowBatchCommand : ICommand<PaymentBatchDto>, ITransactionalRequest, IPaymentFlowRequest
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
