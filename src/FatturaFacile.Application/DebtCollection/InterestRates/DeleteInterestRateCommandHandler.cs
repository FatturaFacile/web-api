// <copyright file="DeleteInterestRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.InterestRates;

/// <summary>Handles <see cref="DeleteInterestRateCommand"/>; the statutory rates are read-only.</summary>
/// <param name="rates">The rates.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteInterestRateCommandHandler(IRepository<DunningInterestRate> rates, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteInterestRateCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteInterestRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteInterestRateCommand request, CancellationToken cancellationToken)
    {
        var rate = await rates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw DebtCollectionErrors.RateNotFound();
        if (rate.TenantId is null)
        {
            throw DebtCollectionErrors.GlobalRateReadOnly();
        }

        rates.Remove(rate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
