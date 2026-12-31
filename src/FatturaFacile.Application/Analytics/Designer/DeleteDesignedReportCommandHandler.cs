// <copyright file="DeleteDesignedReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Deletes a designed report.</summary>
/// <param name="reports">The reports.</param>
/// <param name="access">The access rules.</param>
public sealed class DeleteDesignedReportCommandHandler(IRepository<DesignedReport> reports, DesignedReportAccess access)
    : IRequestHandler<DeleteDesignedReportCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteDesignedReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        reports.Remove(await access.ManageableAsync(id, cancellationToken).ConfigureAwait(false));
        return true;
    }
}
