// <copyright file="SubmitCrmMdfClaimCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="SubmitCrmMdfClaimCommand"/>.</summary>
/// <param name="claims">The claims.</param>
/// <param name="funds">The funds.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitCrmMdfClaimCommandHandler(IRepository<CrmMdfClaim> claims, IRepository<CrmMdfFund> funds, IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitCrmMdfClaimCommand, CrmMdfClaimDto>
{
    /// <inheritdoc/>
    public Task<CrmMdfClaimDto> Handle(SubmitCrmMdfClaimCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmMdfClaimDto> HandleCoreAsync(SubmitCrmMdfClaimCommand request, CancellationToken cancellationToken)
    {
        var fund = await funds.GetByIdAsync(request.FundId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmMdfFund), request.FundId);
        var id = fund.Id;
        var own = await claims.ListAsync(c => c.FundId == id, cancellationToken).ConfigureAwait(false);
        if (request.Amount!.Value > CrmMdfSummaryDto.Of(fund, own).Remaining)
        {
            throw new FieldRuleViolationException("crm_fund_exceeded", "amount", "The amount exceeds what is left in the fund.");
        }

        var claim = new CrmMdfClaim { FundId = id, Activity = request.Activity!, Amount = request.Amount.Value, ActivityDate = request.ActivityDate };
        await claims.AddAsync(claim, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmMdfClaimDto.From(claim);
    }
}
