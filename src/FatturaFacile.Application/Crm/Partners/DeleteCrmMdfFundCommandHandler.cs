// <copyright file="DeleteCrmMdfFundCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="DeleteCrmMdfFundCommand"/>.</summary>
/// <param name="funds">The funds.</param>
/// <param name="claims">The claims.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmMdfFundCommandHandler(IRepository<CrmMdfFund> funds, IRepository<CrmMdfClaim> claims, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmMdfFundCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmMdfFundCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmMdfFundCommand request, CancellationToken cancellationToken)
    {
        var fund = await funds.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmMdfFund), request.Id);
        var id = fund.Id;
        var own = await claims.ListAsync(c => c.FundId == id, cancellationToken).ConfigureAwait(false);
        if (own.Any(c => CrmMdfSummaryDto.Commits(c.Status) && c.Amount > 0))
        {
            throw new FieldRuleViolationException("crm_fund_committed", "fund", "The fund has approved or paid claims.");
        }

        foreach (var claim in own)
        {
            claims.Remove(claim);
        }

        funds.Remove(fund);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
