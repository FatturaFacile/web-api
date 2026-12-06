// <copyright file="GetRequisitionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Handles <see cref="GetRequisitionQuery"/>.
/// </summary>
/// <param name="requisitions">The requisition repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GetRequisitionQueryHandler(IRepository<PurchaseRequisition> requisitions, RequisitionAssembler assembler)
    : IRequestHandler<GetRequisitionQuery, RequisitionDto>
{
    /// <inheritdoc/>
    public Task<RequisitionDto> Handle(GetRequisitionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RequisitionDto> HandleCoreAsync(GetRequisitionQuery query, CancellationToken cancellationToken)
    {
        var requisition = await requisitions.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PurchaseRequisition), query.Id);
        return await assembler.AssembleAsync(requisition, withSteps: true, cancellationToken).ConfigureAwait(false);
    }
}
