// <copyright file="DonationMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Donations;

/// <summary>Maps donations and receipts, reading their protected fields.</summary>
public static class DonationMapping
{
    /// <summary>Maps a donation.</summary>
    /// <param name="donation">The donation.</param>
    /// <param name="receipts">Its receipts.</param>
    /// <param name="protector">The field protection.</param>
    /// <returns>The view.</returns>
    public static DonationDto ToDto(AssociationDonation donation, IEnumerable<AssociationDonationReceipt> receipts, ISecretProtector protector)
    {
        ArgumentNullException.ThrowIfNull(donation);
        ArgumentNullException.ThrowIfNull(receipts);
        ArgumentNullException.ThrowIfNull(protector);
        return new DonationDto(
            donation.Id,
            donation.DonorId,
            donation.CampaignId,
            donation.Kind,
            donation.Amount,
            donation.InKindDescriptionProtected is null ? null : protector.Unprotect(donation.InKindDescriptionProtected),
            donation.ReceivedOn,
            donation.PaymentMethod,
            donation.PaymentChannel,
            donation.Purpose,
            donation.IsTaxDeductible,
            donation.NonDeductibleReason,
            donation.RevenueAccountId,
            donation.CostCenterId,
            donation.JournalEntryId,
            donation.Status,
            [.. receipts.OrderBy(r => r.Number, StringComparer.Ordinal).Select(r => ToDto(r, protector))]);
    }

    /// <summary>Maps a receipt.</summary>
    /// <param name="receipt">The receipt.</param>
    /// <param name="protector">The field protection.</param>
    /// <returns>The view.</returns>
    public static DonationReceiptDto ToDto(AssociationDonationReceipt receipt, ISecretProtector protector)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        return new DonationReceiptDto(
            receipt.Id,
            receipt.DonationId,
            receipt.Number,
            receipt.FiscalYear,
            receipt.SequentialNumber,
            receipt.IssuedOn,
            receipt.Amount,
            Holder(receipt, protector),
            receipt.CancelledAt,
            receipt.CancellationReason);
    }

    /// <summary>Reads the snapshot of a receipt.</summary>
    /// <param name="receipt">The receipt.</param>
    /// <param name="protector">The field protection.</param>
    /// <returns>The snapshot.</returns>
    public static DonationReceiptHolder Holder(AssociationDonationReceipt receipt, ISecretProtector protector)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(protector);
        return JsonSerializer.Deserialize<DonationReceiptHolder>(protector.Unprotect(receipt.HolderProtected))!;
    }
}
