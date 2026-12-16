// <copyright file="UpdateManualItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.ManualItems;

/// <summary>Handles <see cref="UpdateManualItemCommand"/>.</summary>
/// <param name="items">The items.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateManualItemCommandHandler(IRepository<ForecastManualItem> items, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateManualItemCommand, ManualItemDto>
{
    /// <inheritdoc/>
    public Task<ManualItemDto> Handle(UpdateManualItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ManualItemDto> HandleCoreAsync(UpdateManualItemCommand request, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LiquidityPlanningErrors.ManualItemNotFound();
        ManualItemRules.Apply(item, request);
        items.Update(item);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ManualItemDto>(item);
    }
}
