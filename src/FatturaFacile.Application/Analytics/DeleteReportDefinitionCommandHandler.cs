// <copyright file="DeleteReportDefinitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Analytics;

/// <summary>Deletes a saved report the caller may change.</summary>
/// <param name="definitions">The saved reports.</param>
/// <param name="access">Who may change what.</param>
public sealed class DeleteReportDefinitionCommandHandler(IRepository<ReportDefinition> definitions, ReportDefinitionAccess access)
    : IRequestHandler<DeleteReportDefinitionCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteReportDefinitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        definitions.Remove(await access.ManageableAsync(id, cancellationToken).ConfigureAwait(false));
        return true;
    }
}
