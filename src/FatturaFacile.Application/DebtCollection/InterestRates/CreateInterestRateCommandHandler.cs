// <copyright file="CreateInterestRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.InterestRates;

/// <summary>Handles <see cref="CreateInterestRateCommand"/>.</summary>
/// <param name="rates">The rates.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateInterestRateCommandHandler(IRepository<DunningInterestRate> rates, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateInterestRateCommand, InterestRateDto>
{
    /// <inheritdoc/>
    public Task<InterestRateDto> Handle(CreateInterestRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InterestRateDto> HandleCoreAsync(CreateInterestRateCommand request, CancellationToken cancellationToken)
    {
        var rate = new DunningInterestRate();
        InterestRateRules.Apply(rate, request);
        await rates.AddAsync(rate, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<InterestRateDto>(rate);
    }
}
