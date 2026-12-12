// <copyright file="InitiateOpenBankingPaymentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Initiates a payment from a consented account.</summary>
public sealed record InitiateOpenBankingPaymentCommand : ICommand<OpenBankingPaymentDto>, ITransactionalRequest
{
    /// <summary>Gets the consent.</summary>
    public Optional<Guid?> ConsentId { get; init; }

    /// <summary>Gets the IBAN of the creditor.</summary>
    public Optional<string?> CreditorIban { get; init; }

    /// <summary>Gets the name of the creditor.</summary>
    public Optional<string?> CreditorName { get; init; }

    /// <summary>Gets the amount.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the remittance information.</summary>
    public Optional<string?> RemittanceInformation { get; init; }

    /// <summary>Gets the supplier invoice the payment pays.</summary>
    public Optional<Guid?> PassiveInvoiceId { get; init; }
}
