// <copyright file="IssueDonationReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Donations;

/// <summary>Handles <see cref="IssueDonationReceiptCommand"/>.</summary>
/// <param name="donations">The donations.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="donors">The donors.</param>
/// <param name="campaigns">The campaigns.</param>
/// <param name="settings">The settings.</param>
/// <param name="sequence">The numbering.</param>
/// <param name="protector">The field protection.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IssueDonationReceiptCommandHandler(
    IRepository<AssociationDonation> donations,
    IRepository<AssociationDonationReceipt> receipts,
    IRepository<AssociationDonor> donors,
    IRepository<AssociationCampaign> campaigns,
    IRepository<AssociationSetting> settings,
    IDocumentSequence sequence,
    ISecretProtector protector,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<IssueDonationReceiptCommand, DonationReceiptDto>
{
    private const string ReceiptSequence = "association_donation_receipt";

    /// <inheritdoc/>
    public Task<DonationReceiptDto> Handle(IssueDonationReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DonationReceiptDto> HandleCoreAsync(IssueDonationReceiptCommand request, CancellationToken cancellationToken)
    {
        var donation = await donations.GetByIdAsync(request.DonationId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Donation not found.");
        var donor = (donation.DonorId is { } donorId ? await donors.GetByIdAsync(donorId, cancellationToken).ConfigureAwait(false) : null)
            ?? throw AssociationErrors.RuleViolation("association_finance.receipt_needs_donor", "A receipt needs a donor.");

        var campaign = donation.CampaignId is { } campaignId ? await campaigns.GetByIdAsync(campaignId, cancellationToken).ConfigureAwait(false) : null;
        var rows = await settings.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
        var prefix = rows.Count > 0 ? rows[0].DonationReceiptPrefix : new AssociationSetting().DonationReceiptPrefix;
        var issuedOn = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var holder = new DonationReceiptHolder(
            protector.Unprotect(donor.NameProtected),
            donor.TaxCodeProtected is null ? null : protector.Unprotect(donor.TaxCodeProtected),
            donor.AddressProtected is null ? null : protector.Unprotect(donor.AddressProtected),
            donation.Kind,
            donation.InKindDescriptionProtected is null ? null : protector.Unprotect(donation.InKindDescriptionProtected),
            donation.ReceivedOn,
            donation.PaymentMethod,
            campaign?.Name);

        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            // The number is reserved first: the lock of the sequence serialises concurrent issues before the check.
            var number = await sequence.NextAsync(ReceiptSequence, issuedOn.Year, cancellationToken).ConfigureAwait(false);
            if (await receipts.AnyAsync(r => r.DonationId == donation.Id && r.CancelledAt == null, cancellationToken).ConfigureAwait(false))
            {
                throw AssociationErrors.Conflict("association_finance.receipt_exists", "This donation already has a receipt.");
            }

            var receipt = new AssociationDonationReceipt
            {
                DonationId = donation.Id,
                Number = string.Create(CultureInfo.InvariantCulture, $"{prefix}{issuedOn.Year}-{number.SequentialNumber:0000}"),
                FiscalYear = issuedOn.Year,
                SequentialNumber = number.SequentialNumber,
                IssuedOn = issuedOn,
                Amount = donation.Amount,
                HolderProtected = protector.Protect(JsonSerializer.Serialize(holder)),
            };
            await receipts.AddAsync(receipt, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return DonationMapping.ToDto(receipt, protector);
        }
    }
}
