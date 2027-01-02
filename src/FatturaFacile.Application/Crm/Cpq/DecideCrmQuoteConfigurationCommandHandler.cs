// <copyright file="DecideCrmQuoteConfigurationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Handles <see cref="DecideCrmQuoteConfigurationCommand"/>.</summary>
/// <param name="quotes">The quotes.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="references">The references.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DecideCrmQuoteConfigurationCommandHandler(
    IRepository<CrmQuoteConfiguration> quotes,
    IRepository<TenantMembership> memberships,
    CrmReferences references,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DecideCrmQuoteConfigurationCommand, CrmQuoteConfigurationDto>
{
    /// <inheritdoc/>
    public Task<CrmQuoteConfigurationDto> Handle(DecideCrmQuoteConfigurationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmQuoteConfigurationDto> HandleCoreAsync(DecideCrmQuoteConfigurationCommand request, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmQuoteConfiguration), request.Id);
        if (!string.Equals(quote.Status, CrmQuoteStatuses.PendingApproval, StringComparison.Ordinal))
        {
            throw new FieldRuleViolationException("crm_status_not_allowed", "status", "The current status does not allow this action.");
        }

        var tenantId = references.TenantId;
        var actor = references.ActorId;
        var own = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == actor && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
        var role = own.Count > 0 ? own[0].Role : null;
        var rank = CrmQuoteRules.Rank(role);
        if (rank == 0 || rank < CrmQuoteRules.Rank(quote.RequiredApproverRole))
        {
            throw new FieldRuleViolationException("crm_quote_approver", "status", "This discount needs the decision of a higher role.");
        }

        var rejected = string.Equals(request.Decision, CrmQuoteStatuses.Rejected, StringComparison.Ordinal);
        quote.Status = rejected ? CrmQuoteStatuses.Rejected : CrmQuoteStatuses.Approved;
        quote.DecisionReason = rejected ? request.Reason : null;
        quote.DecidedByUserId = actor;
        quote.DecidedAt = clock.UtcNow;
        quotes.Update(quote);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmQuoteConfigurationDto.From(quote);
    }
}
