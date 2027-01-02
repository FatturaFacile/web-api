// <copyright file="DecideCrmMdfClaimCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="DecideCrmMdfClaimCommand"/>.</summary>
/// <param name="claims">The claims.</param>
/// <param name="funds">The funds.</param>
/// <param name="references">The references.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DecideCrmMdfClaimCommandHandler(
    IRepository<CrmMdfClaim> claims,
    IRepository<CrmMdfFund> funds,
    CrmReferences references,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DecideCrmMdfClaimCommand, CrmMdfClaimDto>
{
    /// <inheritdoc/>
    public Task<CrmMdfClaimDto> Handle(DecideCrmMdfClaimCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmMdfClaimDto> HandleCoreAsync(DecideCrmMdfClaimCommand request, CancellationToken cancellationToken)
    {
        var claim = await claims.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmMdfClaim), request.Id);
        var from = string.Equals(request.Decision, CrmMdfClaimStatuses.Paid, StringComparison.Ordinal) ? CrmMdfClaimStatuses.Approved : CrmMdfClaimStatuses.Submitted;
        if (!string.Equals(claim.Status, from, StringComparison.Ordinal))
        {
            throw new FieldRuleViolationException("crm_status_not_allowed", "status", "The current status does not allow this action.");
        }

        if (string.Equals(request.Decision, CrmMdfClaimStatuses.Approved, StringComparison.Ordinal))
        {
            var fund = await funds.GetByIdAsync(claim.FundId, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(CrmMdfFund), claim.FundId);
            var id = fund.Id;
            var own = await claims.ListAsync(c => c.FundId == id, cancellationToken).ConfigureAwait(false);
            if (claim.Amount > CrmMdfSummaryDto.Of(fund, own).Remaining)
            {
                throw new FieldRuleViolationException("crm_fund_exceeded", "amount", "The amount exceeds what is left in the fund.");
            }
        }

        if (string.Equals(request.Decision, CrmMdfClaimStatuses.Paid, StringComparison.Ordinal))
        {
            claim.PaidAt = clock.UtcNow;
        }
        else
        {
            claim.DecidedByUserId = references.ActorId;
            claim.DecidedAt = clock.UtcNow;
            claim.DecisionReason = string.Equals(request.Decision, CrmMdfClaimStatuses.Rejected, StringComparison.Ordinal) ? request.Reason : null;
        }

        claim.Status = request.Decision!;
        claims.Update(claim);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmMdfClaimDto.From(claim);
    }
}
