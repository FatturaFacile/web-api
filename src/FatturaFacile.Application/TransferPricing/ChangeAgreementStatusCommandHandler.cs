// <copyright file="ChangeAgreementStatusCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="ChangeAgreementStatusCommand"/>.</summary>
/// <param name="agreements">The agreements.</param>
/// <param name="views">The agreement views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ChangeAgreementStatusCommandHandler(IRepository<TransferPricingAgreement> agreements, AgreementViews views, IUnitOfWork unitOfWork)
    : IRequestHandler<ChangeAgreementStatusCommand, AgreementDto>
{
    /// <inheritdoc/>
    public Task<AgreementDto> Handle(ChangeAgreementStatusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AgreementDto> HandleCoreAsync(ChangeAgreementStatusCommand request, CancellationToken cancellationToken)
    {
        var agreement = await views.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(request.Status, TransferPricingVocabulary.Active, StringComparison.Ordinal) && agreement.SharedCostCenterIds is not { Count: > 0 })
        {
            throw TransferPricingErrors.SharedCentersRequired();
        }

        agreement.Status = request.Status;
        agreements.Update(agreement);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(agreement, cancellationToken).ConfigureAwait(false);
    }
}
