// <copyright file="IPaymentFlowRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>The body of a payment file, previewed or stored as a batch.</summary>
public interface IPaymentFlowRequest
{
    /// <summary>Gets the flow.</summary>
    public Optional<string?> Flow { get; }

    /// <summary>Gets the bank account the payments leave.</summary>
    public Optional<Guid?> BankAccountId { get; }

    /// <summary>Gets the execution day.</summary>
    public Optional<DateOnly?> ExecutionDate { get; }

    /// <summary>Gets the currency, the one of the account when left out.</summary>
    public Optional<string?> Currency { get; }

    /// <summary>Gets the CUC of the CBI flow.</summary>
    public Optional<string?> Cuc { get; }

    /// <summary>Gets the category purpose.</summary>
    public Optional<string?> CategoryPurpose { get; }

    /// <summary>Gets the charge bearer.</summary>
    public Optional<string?> ChargeBearer { get; }

    /// <summary>Gets the payments.</summary>
    public Optional<IReadOnlyList<PaymentFlowLineInput>?> Lines { get; }
}
