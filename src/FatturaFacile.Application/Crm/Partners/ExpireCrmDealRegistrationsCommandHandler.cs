// <copyright file="ExpireCrmDealRegistrationsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="ExpireCrmDealRegistrationsCommand"/>.</summary>
/// <param name="deals">The registrations.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExpireCrmDealRegistrationsCommandHandler(IRepository<CrmDealRegistration> deals, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<ExpireCrmDealRegistrationsCommand, CrmDealsExpiredDto>
{
    /// <inheritdoc/>
    public async Task<CrmDealsExpiredDto> Handle(ExpireCrmDealRegistrationsCommand request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var overdue = await deals.ListAsync(d => d.Status == CrmDealStatuses.Approved && d.ExpiresOn < today, cancellationToken).ConfigureAwait(false);
        foreach (var deal in overdue)
        {
            deal.Status = CrmDealStatuses.Expired;
            deals.Update(deal);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CrmDealsExpiredDto(overdue.Count);
    }
}
