// <copyright file="DeleteAlertCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Operations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// Handles <see cref="DeleteAlertCommand"/> (soft delete through the audit interceptor).
/// </summary>
/// <param name="alerts">The alert repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteAlertCommandHandler(IRepository<Alert> alerts, IUnitOfWork unitOfWork) : IRequestHandler<DeleteAlertCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteAlertCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var alert = await alerts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Alert), id);
        alerts.Remove(alert);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
