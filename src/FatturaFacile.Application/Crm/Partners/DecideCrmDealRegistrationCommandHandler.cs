// <copyright file="DecideCrmDealRegistrationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="DecideCrmDealRegistrationCommand"/>.</summary>
/// <param name="deals">The registrations.</param>
/// <param name="partners">The partners.</param>
/// <param name="opportunities">The opportunities.</param>
/// <param name="references">The references.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DecideCrmDealRegistrationCommandHandler(
    IRepository<CrmDealRegistration> deals,
    IRepository<CrmPartner> partners,
    IRepository<CrmOpportunity> opportunities,
    CrmReferences references,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DecideCrmDealRegistrationCommand, CrmDealRegistrationDto>
{
    /// <inheritdoc/>
    public Task<CrmDealRegistrationDto> Handle(DecideCrmDealRegistrationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmDealRegistrationDto> HandleCoreAsync(DecideCrmDealRegistrationCommand request, CancellationToken cancellationToken)
    {
        var deal = await deals.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmDealRegistration), request.Id);
        var pending = string.Equals(deal.Status, CrmDealStatuses.Pending, StringComparison.Ordinal);
        var approved = string.Equals(deal.Status, CrmDealStatuses.Approved, StringComparison.Ordinal);
        var allowed = request.Decision switch
        {
            CrmDealStatuses.Approved => pending,
            CrmDealStatuses.Rejected => pending || approved,
            CrmDealStatuses.Won => approved,
            _ => false,
        };
        if (!allowed)
        {
            throw new FieldRuleViolationException("crm_status_not_allowed", "status", "The current status does not allow this action.");
        }

        if (string.Equals(request.Decision, CrmDealStatuses.Approved, StringComparison.Ordinal))
        {
            var today = DateOnly.FromDateTime(clock.UtcNow);
            var key = deal.CustomerKey;
            var id = deal.Id;
            if (await deals.AnyAsync(d => d.Id != id && d.CustomerKey == key && d.Status == CrmDealStatuses.Approved && d.ExpiresOn >= today, cancellationToken).ConfigureAwait(false))
            {
                throw new FieldRuleViolationException("crm_deal_protected", "status", "Another approved registration already protects this customer.");
            }
        }

        if (string.Equals(request.Decision, CrmDealStatuses.Won, StringComparison.Ordinal))
        {
            if (deal.OpportunityId is { } opportunityId
                && !await opportunities.AnyAsync(o => o.Id == opportunityId && o.Status == CrmOpportunityStatuses.Won, cancellationToken).ConfigureAwait(false))
            {
                throw new FieldRuleViolationException("crm_deal_opportunity_open", "opportunity_id", "The linked opportunity is not won.");
            }
        }
        else
        {
            deal.DecidedByUserId = references.ActorId;
            deal.DecidedAt = clock.UtcNow;
            deal.DecisionReason = string.Equals(request.Decision, CrmDealStatuses.Rejected, StringComparison.Ordinal) ? request.Reason : null;
        }

        deal.Status = request.Decision!;
        deals.Update(deal);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var partner = await partners.GetByIdAsync(deal.PartnerId, cancellationToken).ConfigureAwait(false);
        return CrmDealRegistrationDto.From(deal, partner);
    }
}
