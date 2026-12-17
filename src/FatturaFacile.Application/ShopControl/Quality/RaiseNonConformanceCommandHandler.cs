// <copyright file="RaiseNonConformanceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>Handles <see cref="RaiseNonConformanceCommand"/>.</summary>
/// <param name="nonConformances">The non-conformances.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RaiseNonConformanceCommandHandler(
    IRepository<ManufacturingNonConformance> nonConformances,
    IMapper mapper,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RaiseNonConformanceCommand, ProductionNonConformanceDto>
{
    /// <inheritdoc/>
    public Task<ProductionNonConformanceDto> Handle(RaiseNonConformanceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductionNonConformanceDto> HandleCoreAsync(RaiseNonConformanceCommand request, CancellationToken cancellationToken)
    {
        var nonConformance = new ManufacturingNonConformance
        {
            NcNumber = ProductionAmounts.Number("NC", clock.UtcNow),
            ProductionOrderId = request.ProductionOrderId.Value,
            ItemId = request.MfgItemId.Value,
            Severity = request.Severity.Value!,
            DefectType = request.DefectType.Value!,
            Description = request.Description.Value!,
            Quantity = ProductionAmounts.Quantity(request.Quantity.Value ?? 0m),
            ReportedBy = currentUser.UserId,
        };
        await nonConformances.AddAsync(nonConformance, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ProductionNonConformanceDto>(nonConformance);
    }
}
