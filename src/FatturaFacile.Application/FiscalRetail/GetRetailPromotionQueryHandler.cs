// <copyright file="GetRetailPromotionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="GetRetailPromotionQuery"/>.</summary>
/// <param name="promotions">The promotions.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetRetailPromotionQueryHandler(IRepository<RetailPromotion> promotions, IMapper mapper)
    : IRequestHandler<GetRetailPromotionQuery, RetailPromotionDto>
{
    /// <inheritdoc/>
    public Task<RetailPromotionDto> Handle(GetRetailPromotionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetailPromotionDto> HandleCoreAsync(GetRetailPromotionQuery request, CancellationToken cancellationToken)
    {
        var promotion = await promotions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(RetailPromotion), request.Id);
        return mapper.Map<RetailPromotionDto>(promotion);
    }
}
