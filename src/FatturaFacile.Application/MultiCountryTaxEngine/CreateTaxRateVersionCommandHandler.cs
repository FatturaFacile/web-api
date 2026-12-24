// <copyright file="CreateTaxRateVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.MultiCountryTaxEngine;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Handles <see cref="CreateTaxRateVersionCommand"/>.</summary>
/// <param name="rates">The rates.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateTaxRateVersionCommandHandler(IRepository<TaxJurisdictionRate> rates, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateTaxRateVersionCommand, TaxRateVersionDto>
{
    /// <inheritdoc/>
    public Task<TaxRateVersionDto> Handle(CreateTaxRateVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxRateVersionDto> HandleCoreAsync(CreateTaxRateVersionCommand request, CancellationToken cancellationToken)
    {
        var row = new TaxJurisdictionRate
        {
            JurisdictionId = request.JurisdictionId!.Value,
            RateType = request.RateType!,
            RatePercentage = Math.Round(request.RatePercentage!.Value, 3, MidpointRounding.AwayFromZero),
            Uncl5305CategoryCode = request.Uncl5305CategoryCode!,
            NaturaIvaCode = request.NaturaIvaCode,
            VatexCode = request.VatexCode,
            ValidFrom = request.ValidFrom!.Value,
            ValidTo = request.ValidTo,
            DescriptionKey = request.DescriptionKey!,
            LegalReference = request.LegalReference,
        };
        await rates.AddAsync(row, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TaxRateVersionDto>(row);
    }
}
