// <copyright file="OpenBankingPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Presents the open banking records.</summary>
public static class OpenBankingPresenter
{
    /// <summary>Presents a consent.</summary>
    /// <param name="consent">The consent.</param>
    /// <returns>The consent as the API shows it.</returns>
    public static OpenBankingConsentDto Present(OpenBankingConsent consent)
    {
        ArgumentNullException.ThrowIfNull(consent);
        return new OpenBankingConsentDto(consent.Id, consent.Driver, consent.Iban, consent.Status, consent.ExpiresAt);
    }

    /// <summary>Presents a pull.</summary>
    /// <param name="run">The run.</param>
    /// <returns>The pull as the API shows it.</returns>
    public static OpenBankingSyncRunDto Present(OpenBankingSyncRun run)
    {
        ArgumentNullException.ThrowIfNull(run);
        return new OpenBankingSyncRunDto(run.Id, run.ConsentId, run.Driver, run.Status, run.FromDate, run.ToDate, run.Fetched, run.Imported, run.Duplicates, run.BankStatementId, run.Error, run.StartedAt, run.FinishedAt);
    }

    /// <summary>Presents a payment.</summary>
    /// <param name="payment">The payment.</param>
    /// <returns>The payment as the API shows it.</returns>
    public static OpenBankingPaymentDto Present(OpenBankingPayment payment)
    {
        ArgumentNullException.ThrowIfNull(payment);
        return new OpenBankingPaymentDto(payment.Id, payment.CreditorIban, payment.Amount, payment.Currency, payment.ExternalPaymentId, payment.Status);
    }
}
