// <copyright file="CreateRetailPromotionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.FiscalRetail;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="CreateRetailPromotionCommand"/>.</summary>
/// <param name="writer">The writer.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateRetailPromotionCommandHandler(RetailPromotionWriter writer, IMapper mapper)
    : IRequestHandler<CreateRetailPromotionCommand, RetailPromotionDto>
{
    /// <inheritdoc/>
    public Task<RetailPromotionDto> Handle(CreateRetailPromotionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetailPromotionDto> HandleCoreAsync(CreateRetailPromotionCommand request, CancellationToken cancellationToken)
    {
        var promotion = new RetailPromotion();
        await writer.SaveAsync(promotion, request.Input, isNew: true, cancellationToken).ConfigureAwait(false);
        return mapper.Map<RetailPromotionDto>(promotion);
    }
}
