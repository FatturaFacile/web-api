// <copyright file="UpdateInterestRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.InterestRates;

/// <summary>Handles <see cref="UpdateInterestRateCommand"/>; the statutory rates are read-only.</summary>
/// <param name="rates">The rates.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateInterestRateCommandHandler(IRepository<DunningInterestRate> rates, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateInterestRateCommand, InterestRateDto>
{
    /// <inheritdoc/>
    public Task<InterestRateDto> Handle(UpdateInterestRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InterestRateDto> HandleCoreAsync(UpdateInterestRateCommand request, CancellationToken cancellationToken)
    {
        var rate = await rates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw DebtCollectionErrors.RateNotFound();
        if (rate.TenantId is null)
        {
            throw DebtCollectionErrors.GlobalRateReadOnly();
        }

        InterestRateRules.Apply(rate, request);
        rates.Update(rate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<InterestRateDto>(rate);
    }
}
