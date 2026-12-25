// <copyright file="DeleteAgreementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="DeleteAgreementCommand"/>.</summary>
/// <param name="agreements">The agreements.</param>
/// <param name="views">The agreement views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteAgreementCommandHandler(IRepository<TransferPricingAgreement> agreements, AgreementViews views, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteAgreementCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteAgreementCommand request, CancellationToken cancellationToken)
    {
        agreements.Remove(await views.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
