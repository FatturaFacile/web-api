// <copyright file="GetDisputeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Disputes;

/// <summary>Handles <see cref="GetDisputeQuery"/>.</summary>
/// <param name="disputes">The disputes.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class GetDisputeQueryHandler(IRepository<CreditDispute> disputes, DisputePresenter presenter) : IRequestHandler<GetDisputeQuery, DisputeDto>
{
    /// <inheritdoc/>
    public Task<DisputeDto> Handle(GetDisputeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DisputeDto> HandleCoreAsync(GetDisputeQuery request, CancellationToken cancellationToken)
    {
        var dispute = await disputes.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.DisputeNotFound();
        return await presenter.PresentAsync(dispute, cancellationToken).ConfigureAwait(false);
    }
}
