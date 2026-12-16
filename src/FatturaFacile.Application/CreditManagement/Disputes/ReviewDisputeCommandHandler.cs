// <copyright file="ReviewDisputeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Disputes;

/// <summary>Handles <see cref="ReviewDisputeCommand"/> (Laravel "DisputeService::startReview").</summary>
/// <param name="disputes">The disputes.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class ReviewDisputeCommandHandler(IRepository<CreditDispute> disputes, IUnitOfWork unitOfWork, DisputePresenter presenter)
    : IRequestHandler<ReviewDisputeCommand, DisputeDto>
{
    /// <inheritdoc/>
    public Task<DisputeDto> Handle(ReviewDisputeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DisputeDto> HandleCoreAsync(ReviewDisputeCommand command, CancellationToken cancellationToken)
    {
        var dispute = await disputes.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.DisputeNotFound();
        if (!string.Equals(dispute.Status, CreditDisputeStatuses.Open, StringComparison.Ordinal))
        {
            throw CreditManagementErrors.DisputeNotOpen();
        }

        dispute.Status = CreditDisputeStatuses.UnderReview;
        disputes.Update(dispute);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(dispute, cancellationToken).ConfigureAwait(false);
    }
}
