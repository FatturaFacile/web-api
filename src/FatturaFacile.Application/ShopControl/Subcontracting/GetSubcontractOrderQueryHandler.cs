// <copyright file="GetSubcontractOrderQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopControl.Subcontracting;

/// <summary>Handles <see cref="GetSubcontractOrderQuery"/>.</summary>
/// <param name="subcontracts">The subcontract orders.</param>
/// <param name="reader">The view builder.</param>
public sealed class GetSubcontractOrderQueryHandler(IRepository<ManufacturingSubcontractOrder> subcontracts, SubcontractReader reader)
    : IRequestHandler<GetSubcontractOrderQuery, SubcontractOrderDto>
{
    /// <inheritdoc/>
    public Task<SubcontractOrderDto> Handle(GetSubcontractOrderQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SubcontractOrderDto> HandleCoreAsync(GetSubcontractOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await subcontracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ShopControlErrors.SubcontractNotFound();
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
