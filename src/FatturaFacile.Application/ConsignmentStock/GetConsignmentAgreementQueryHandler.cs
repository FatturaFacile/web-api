// <copyright file="GetConsignmentAgreementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="GetConsignmentAgreementQuery"/>.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="views">The views.</param>
public sealed class GetConsignmentAgreementQueryHandler(
    IRepository<ConsignmentAgreement> agreements,
    ConsignmentViews views)
    : IRequestHandler<GetConsignmentAgreementQuery, ConsignmentAgreementDto>
{
    /// <inheritdoc/>
    public Task<ConsignmentAgreementDto> Handle(GetConsignmentAgreementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsignmentAgreementDto> HandleCoreAsync(GetConsignmentAgreementQuery request, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(request.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw ConsignmentStockErrors.AgreementNotFound();
        return (await views.AgreementsAsync([agreement], cancellationToken).ConfigureAwait(false))[0];
    }
}
