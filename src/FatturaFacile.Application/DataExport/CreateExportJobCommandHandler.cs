// <copyright file="CreateExportJobCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Records and queues an export.</summary>
/// <param name="jobs">The exports.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="audit">The audit.</param>
/// <param name="presenter">The presenter.</param>
public sealed class CreateExportJobCommandHandler(IRepository<DataExportJob> jobs, ICurrentUserService currentUser, DataExportAudit audit, ExportJobPresenter presenter)
    : IRequestHandler<CreateExportJobCommand, ExportJobDto>
{
    /// <inheritdoc/>
    public Task<ExportJobDto> Handle(CreateExportJobCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExportJobDto> HandleCoreAsync(CreateExportJobCommand request, CancellationToken cancellationToken)
    {
        var job = new DataExportJob
        {
            UserId = currentUser.UserId ?? throw new ForbiddenAccessException("data_export_user_required", "An export needs a user."),
            Dataset = request.Dataset!,
            PeriodFrom = DataExportDates.Parse(request.From),
            PeriodTo = DataExportDates.Parse(request.To),
        };
        await jobs.AddAsync(job, cancellationToken).ConfigureAwait(false);
        await audit.AppendAsync(
            DataExportAudit.Requested,
            job.Id.ToString("D"),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["dataset"] = job.Dataset, ["from"] = request.From, ["to"] = request.To },
            cancellationToken).ConfigureAwait(false);
        return presenter.Present(job);
    }
}
