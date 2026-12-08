// <copyright file="ItalianVatLipePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Turns a stored communication into its response.
/// </summary>
public static class ItalianVatLipePresenter
{
    /// <summary>Presents a communication.</summary>
    /// <param name="communication">The communication.</param>
    /// <returns>The response.</returns>
    public static ItalianVatLipeDto Present(ItalianVatLipeCommunication communication)
    {
        ArgumentNullException.ThrowIfNull(communication);
        return new ItalianVatLipeDto(
            communication.Id,
            communication.Year,
            communication.Quarter,
            communication.Status,
            ItalianVatJson.Read<List<Guid>>(communication.SettlementIdsJson),
            ItalianVatJson.Read<ItalianVatLipeTotals>(communication.TotalsJson),
            communication.FileName,
            ItalianVatJson.Read<List<string>>(communication.XsdErrorsJson),
            communication.ReconciliationStatus,
            communication.ReconciliationJson is { } json ? ItalianVatJson.Read<ItalianVatLipeReconciliation>(json) : null,
            communication.SignatureStatus,
            communication.SignatureDigest,
            communication.SignerFingerprint,
            LedgerDateFormat.Instant(communication.SignedAt),
            communication.TransmissionProtocol,
            LedgerDateFormat.Instant(communication.TransmittedAt),
            communication.RejectionReason);
    }
}
