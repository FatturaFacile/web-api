// <copyright file="UpdateConsortiumCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The update consortium command handler.</summary>
/// <param name="consortia">The consortia.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateConsortiumCommandHandler(
    IRepository<PurchasingConsortium> consortia,
    IRepository<Supplier> suppliers,
    ConsortiumViews views,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateConsortiumCommand, ConsortiumDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<ConsortiumDto> Handle(UpdateConsortiumCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsortiumDto> HandleCoreAsync(UpdateConsortiumCommand request, CancellationToken cancellationToken)
    {
        var consortium = await views.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (request.SupplierId is { } supplier && !await suppliers.AnyAsync(s => s.Id == supplier, cancellationToken).ConfigureAwait(false))
        {
            throw OptimizationErrors.Rule("supplier_unknown");
        }

        consortium.Name = request.Name ?? consortium.Name;
        consortium.SupplierId = request.SupplierId ?? consortium.SupplierId;
        consortium.Currency = request.Currency?.ToUpperInvariant() ?? consortium.Currency;
        consortium.AllocationMethod = request.AllocationMethod ?? consortium.AllocationMethod;
        consortium.Status = request.Status ?? consortium.Status;
        consortium.Notes = request.Notes ?? consortium.Notes;
        consortia.Update(consortium);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ConsortiumAsync(consortium, withPriceBreaks: true, cancellationToken).ConfigureAwait(false);
    }
}
