// <copyright file="DeleteEmailBlacklistEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Reports.Blacklist;

/// <summary>
/// Handles <see cref="DeleteEmailBlacklistEntryCommand"/>.
/// </summary>
/// <param name="entries">The suppression list.</param>
/// <param name="access">The report access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteEmailBlacklistEntryCommandHandler(
    IRepository<EmailBlacklistEntry> entries,
    ReportAccess access,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteEmailBlacklistEntryCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteEmailBlacklistEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var tenantId = access.RequireTenant();
        var entry = await entries.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (entry is null || entry.TenantId != tenantId)
        {
            throw ReportErrors.BlacklistEntryNotFound();
        }

        entries.Remove(entry);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
