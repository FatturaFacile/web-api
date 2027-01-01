// <copyright file="DispatchConsignmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="DispatchConsignmentCommand"/>.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="dispatcher">The dispatcher.</param>
public sealed class DispatchConsignmentCommandHandler(
    IRepository<ConsignmentAgreement> agreements,
    ConsignmentDispatcher dispatcher)
    : IRequestHandler<DispatchConsignmentCommand, ConsignmentMovementResultDto>
{
    /// <inheritdoc/>
    public Task<ConsignmentMovementResultDto> Handle(DispatchConsignmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsignmentMovementResultDto> HandleCoreAsync(DispatchConsignmentCommand request, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(request.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw ConsignmentStockErrors.AgreementNotFound();
        var result = await dispatcher.DispatchAsync(agreement, request.Dispatch, cancellationToken).ConfigureAwait(false);
        agreements.Update(agreement);
        return result;
    }
}
