// <copyright file="DeleteCrmQuotaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Handles <see cref="DeleteCrmQuotaCommand"/>.</summary>
/// <param name="quotas">The quotas.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmQuotaCommandHandler(IRepository<CrmSalesQuota> quotas, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmQuotaCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmQuotaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmQuotaCommand request, CancellationToken cancellationToken)
    {
        var quota = await quotas.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmSalesQuota), request.Id);
        quotas.Remove(quota);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
