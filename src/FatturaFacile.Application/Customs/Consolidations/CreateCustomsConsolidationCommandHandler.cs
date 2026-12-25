// <copyright file="CreateCustomsConsolidationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Customs.Quotes;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Consolidations;

/// <summary>Handles <see cref="CreateCustomsConsolidationCommand"/>.</summary>
/// <param name="consolidations">The consolidations.</param>
/// <param name="tenantLock">The lock that keeps the reference unique.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateCustomsConsolidationCommandHandler(
    IRepository<CustomsConsolidation> consolidations,
    ISdiProgressiveSequence tenantLock,
    ITenantProvider tenantProvider,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateCustomsConsolidationCommand, CustomsConsolidationDto>
{
    /// <inheritdoc/>
    public Task<CustomsConsolidationDto> Handle(CreateCustomsConsolidationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsConsolidationDto> HandleCoreAsync(CreateCustomsConsolidationCommand request, CancellationToken cancellationToken)
    {
        await tenantLock.LockAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        var reference = request.Reference.Value!;
        if (await consolidations.AnyAsync(c => c.Reference == reference, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("reference", "The reference has already been taken.");
        }

        var consolidation = new CustomsConsolidation
        {
            Reference = reference,
            CarrierName = request.CarrierName.Value,
            DepartureOn = request.DepartureOn.Value,
            FreightCost = CustomsFreightPricing.Round(request.FreightCost.Value!.Value),
            Currency = request.Currency.Value!,
        };
        await consolidations.AddAsync(consolidation, cancellationToken).ConfigureAwait(false);

        // Saved before presenting, so that the answer carries the creation time.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CustomsConsolidationDto>(consolidation);
    }
}
