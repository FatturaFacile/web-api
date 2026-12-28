// <copyright file="RecordDonationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Catalogs;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Donations;

/// <summary>Handles <see cref="RecordDonationCommand"/>.</summary>
/// <param name="donations">The donations.</param>
/// <param name="donors">The donors.</param>
/// <param name="campaigns">The campaigns.</param>
/// <param name="settings">The settings.</param>
/// <param name="accounts">The ledger accounts.</param>
/// <param name="references">The referenced records.</param>
/// <param name="companies">The companies.</param>
/// <param name="tenants">The active company.</param>
/// <param name="defaults">The default accounts.</param>
/// <param name="poster">The ledger posting.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="protector">The field protection.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordDonationCommandHandler(
    IRepository<AssociationDonation> donations,
    IRepository<AssociationDonor> donors,
    IRepository<AssociationCampaign> campaigns,
    IRepository<AssociationSetting> settings,
    IRepository<LedgerAccount> accounts,
    CatalogReferences references,
    IRepository<Tenant> companies,
    ITenantProvider tenants,
    LedgerDefaultAccounts defaults,
    LedgerSourcePoster poster,
    AccountingCurrency currency,
    ISecretProtector protector,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordDonationCommand, DonationDto>
{
    /// <inheritdoc/>
    public Task<DonationDto> Handle(RecordDonationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static RequestValidationException Unknown(string field) =>
        RequestValidationException.ForField(field, $"The selected {field} does not exist.");

    private async Task<AssociationCampaign?> CheckReferencesAsync(RecordDonationCommand request, CancellationToken cancellationToken)
    {
        if (request.DonorId is { } donorId && !await donors.AnyAsync(d => d.Id == donorId, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("donor_id");
        }

        if (request.RevenueAccountId is { } accountId && !await accounts.AnyAsync(a => a.Id == accountId, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("revenue_account_id");
        }

        if (request.CostCenterId is { } centerId && !await references.ExistsAsync(CatalogReference.CostCenter, centerId, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("cost_center_id");
        }

        AssociationCampaign? campaign = null;
        if (request.CampaignId is { } campaignId)
        {
            campaign = await campaigns.GetByIdAsync(campaignId, cancellationToken).ConfigureAwait(false) ?? throw Unknown("campaign_id");
        }

        return campaign;
    }

    private async Task<string> JurisdictionAsync(AssociationSetting? setting, CancellationToken cancellationToken)
    {
        return string.IsNullOrEmpty(setting?.Jurisdiction)
            ? await CountryJurisdictionAsync(cancellationToken).ConfigureAwait(false)
            : setting.Jurisdiction;
    }

    private async Task<string> CountryJurisdictionAsync(CancellationToken cancellationToken)
    {
        var company = tenants.TenantId is { } tenantId ? await companies.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        return string.Equals(company?.Country, "CH", StringComparison.OrdinalIgnoreCase) ? "CH" : "IT";
    }

    private async Task PostAsync(AssociationDonation donation, CancellationToken cancellationToken)
    {
        const string Description = "Donation";
        var liquidity = string.Equals(donation.PaymentMethod, "cash", StringComparison.Ordinal)
            ? await defaults.CashAsync(cancellationToken).ConfigureAwait(false)
            : await defaults.BankAsync(await currency.CodeAsync(cancellationToken).ConfigureAwait(false), iban: null, cancellationToken).ConfigureAwait(false);
        var posted = await poster.PostAsync(
            new SourcePosting(
                "association_donation",
                donation.Id,
                donation.ReceivedOn,
                Description,
                [
                    new JournalPostingLine { AccountId = liquidity, DebitAmount = donation.Amount, Description = Description },
                    new JournalPostingLine { AccountId = donation.RevenueAccountId!.Value, CreditAmount = donation.Amount, CostCenterId = donation.CostCenterId, Description = Description },
                ],
                EntryNumber: SourcePosting.NewEntryNumber("ASC")),
            cancellationToken).ConfigureAwait(false);
        donation.JournalEntryId = posted.Entry.Id;
    }

    private async Task<DonationDto> HandleCoreAsync(RecordDonationCommand request, CancellationToken cancellationToken)
    {
        var campaign = await CheckReferencesAsync(request, cancellationToken).ConfigureAwait(false);
        var rows = await settings.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
        var setting = rows.Count > 0 ? rows[0] : null;
        var channel = request.PaymentChannel ?? request.PaymentMethod switch { "cash" => "cash", "bank" => "bank_transfer", _ => null };
        var (deductible, reason) = DonationTaxRule.Evaluate(await JurisdictionAsync(setting, cancellationToken).ConfigureAwait(false), channel, request.Kind!);
        var donation = new AssociationDonation
        {
            DonorId = request.DonorId,
            CampaignId = request.CampaignId,
            Kind = request.Kind!,
            Amount = request.Amount!.Value,
            InKindDescriptionProtected = string.IsNullOrEmpty(request.InKindDescription) ? null : protector.Protect(request.InKindDescription),
            ReceivedOn = request.ReceivedOn!.Value,
            PaymentMethod = request.PaymentMethod ?? channel switch { null => null, "cash" => "cash", _ => "bank" },
            PaymentChannel = channel,
            Purpose = request.Purpose,
            IsTaxDeductible = deductible,
            NonDeductibleReason = reason,
            CostCenterId = request.CostCenterId ?? campaign?.CostCenterId,
        };
        var money = string.Equals(donation.Kind, "money", StringComparison.Ordinal);
        if (money)
        {
            donation.RevenueAccountId = request.RevenueAccountId ?? campaign?.RevenueAccountId ?? setting?.DonationRevenueAccountId
                ?? throw AssociationErrors.RuleViolation("association_finance.donation_account_missing", "No revenue account is set for donations.");
        }

        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await donations.AddAsync(donation, cancellationToken).ConfigureAwait(false);
            if (money)
            {
                await PostAsync(donation, cancellationToken).ConfigureAwait(false);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        return DonationMapping.ToDto(donation, [], protector);
    }
}
