// <copyright file="CreateFeeCampaignCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Handles <see cref="CreateFeeCampaignCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="campaigns">The campaigns.</param>
/// <param name="types">The membership types.</param>
/// <param name="jurisdiction">The jurisdiction.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateFeeCampaignCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFeeCampaign> campaigns,
    IRepository<AssociationMembershipType> types,
    AssociationJurisdiction jurisdiction,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateFeeCampaignCommand, FeeCampaignDto>
{
    /// <inheritdoc/>
    public Task<FeeCampaignDto> Handle(CreateFeeCampaignCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FeeCampaignDto> HandleCoreAsync(CreateFeeCampaignCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        await FeeCampaignReferences.EnsureTypesAsync(types, request.MembershipTypeIds, cancellationToken).ConfigureAwait(false);
        var current = await jurisdiction.CurrentAsync(cancellationToken).ConfigureAwait(false);
        var allowed = FeeCampaignChannels.AllowedFor(current);
        var channel = request.PaymentChannel ?? allowed[0];
        if (!allowed.Contains(channel, StringComparer.Ordinal))
        {
            throw AssociationErrors.RuleViolation("association_finance.fee_channel_not_allowed", "The payment channel is not allowed for this jurisdiction.");
        }

        if (request.IncludeOpenAmountDonationSlip && !string.Equals(current, AssociationJurisdiction.Switzerland, StringComparison.Ordinal))
        {
            throw AssociationErrors.RuleViolation("association_finance.fee_open_amount_only_ch", "The open-amount QR-bill is only available to Swiss associations.");
        }

        var campaign = new AssociationFeeCampaign
        {
            FiscalYear = request.FiscalYear!.Value,
            CampaignName = request.CampaignName!,
            BillingDate = request.BillingDate!.Value,
            DueDate = request.DueDate!.Value,
            Jurisdiction = current,
            PaymentChannel = channel,
            IncludeOpenAmountDonationSlip = request.IncludeOpenAmountDonationSlip,
            MembershipTypeIdsJson = request.MembershipTypeIds is { Count: > 0 } ids ? JsonSerializer.Serialize(ids) : null,
            Status = AssociationFeeCampaign.DraftStatus,
        };
        await campaigns.AddAsync(campaign, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FeeCampaignDto.From(campaign);
    }
}
