// <copyright file="CreateManualItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.ManualItems;

/// <summary>Handles <see cref="CreateManualItemCommand"/>.</summary>
/// <param name="items">The items.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateManualItemCommandHandler(IRepository<ForecastManualItem> items, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateManualItemCommand, ManualItemDto>
{
    /// <inheritdoc/>
    public Task<ManualItemDto> Handle(CreateManualItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ManualItemDto> HandleCoreAsync(CreateManualItemCommand request, CancellationToken cancellationToken)
    {
        var item = new ForecastManualItem();
        ManualItemRules.Apply(item, request);
        await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ManualItemDto>(item);
    }
}
