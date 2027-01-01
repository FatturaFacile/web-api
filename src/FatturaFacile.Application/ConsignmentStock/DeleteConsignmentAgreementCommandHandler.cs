// <copyright file="DeleteConsignmentAgreementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="DeleteConsignmentAgreementCommand"/>.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="lots">The lots.</param>
public sealed class DeleteConsignmentAgreementCommandHandler(
    IRepository<ConsignmentAgreement> agreements,
    IRepository<ConsignmentLotPosition> lots)
    : IRequestHandler<DeleteConsignmentAgreementCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteConsignmentAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteConsignmentAgreementCommand request, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(request.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw ConsignmentStockErrors.AgreementNotFound();
        if (await lots.AnyAsync(l => l.AgreementId == agreement.Id, cancellationToken).ConfigureAwait(false))
        {
            throw ConsignmentViolations.Rule("AGREEMENT_HAS_LOTS");
        }

        agreements.Remove(agreement);
        return true;
    }
}
