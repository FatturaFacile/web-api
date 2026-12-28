// <copyright file="GetExportJobQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Gets one export.</summary>
/// <param name="jobs">The exports.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetExportJobQueryHandler(IRepository<DataExportJob> jobs, ExportJobPresenter presenter) : IRequestHandler<GetExportJobQuery, ExportJobDto>
{
    /// <inheritdoc/>
    public Task<ExportJobDto> Handle(GetExportJobQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<ExportJobDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken) =>
        presenter.Present(await jobs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DataExportErrors.JobNotFound());
}
