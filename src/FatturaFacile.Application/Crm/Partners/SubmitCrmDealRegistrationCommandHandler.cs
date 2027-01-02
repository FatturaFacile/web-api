// <copyright file="SubmitCrmDealRegistrationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="SubmitCrmDealRegistrationCommand"/>.</summary>
/// <param name="deals">The registrations.</param>
/// <param name="partners">The partners.</param>
/// <param name="opportunities">The opportunities.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitCrmDealRegistrationCommandHandler(
    IRepository<CrmDealRegistration> deals,
    IRepository<CrmPartner> partners,
    IRepository<CrmOpportunity> opportunities,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitCrmDealRegistrationCommand, CrmDealRegistrationDto>
{
    private const int ProtectionDays = 90;

    /// <inheritdoc/>
    public Task<CrmDealRegistrationDto> Handle(SubmitCrmDealRegistrationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmDealRegistrationDto> HandleCoreAsync(SubmitCrmDealRegistrationCommand request, CancellationToken cancellationToken)
    {
        var partner = await partners.GetByIdAsync(request.PartnerId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw CrmReferences.Unknown("partner_id");
        if (!string.Equals(partner.Status, CrmPartnerStatuses.Active, StringComparison.Ordinal))
        {
            throw new FieldRuleViolationException("crm_partner_not_active", "partner_id", "Only an active partner can register deals.");
        }

        if (request.OpportunityId is { } opportunityId && !await opportunities.AnyAsync(o => o.Id == opportunityId, cancellationToken).ConfigureAwait(false))
        {
            throw CrmReferences.Unknown("opportunity_id");
        }

        var today = DateOnly.FromDateTime(clock.UtcNow);
        var registeredOn = request.RegisteredOn ?? today;
        var key = CrmDealRules.CustomerKey(request.CustomerName!);
        var live = await deals.ListAsync(d => d.CustomerKey == key && d.Status == CrmDealStatuses.Approved && d.ExpiresOn >= today, cancellationToken).ConfigureAwait(false);
        var deal = new CrmDealRegistration
        {
            PartnerId = partner.Id,
            OpportunityId = request.OpportunityId,
            CustomerName = request.CustomerName!,
            CustomerKey = key,
            ExpectedAmount = request.ExpectedAmount ?? 0m,
            Currency = request.Currency?.ToUpperInvariant() ?? "EUR",
            ConflictsWithId = live.Count > 0 ? live[0].Id : null,
            RegisteredOn = registeredOn,
            ExpiresOn = request.ExpiresOn ?? registeredOn.AddDays(ProtectionDays),
        };
        await deals.AddAsync(deal, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmDealRegistrationDto.From(deal, partner);
    }
}
