// <copyright file="StartImportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DataExport;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.PlatformScalability;
using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Stores an uploaded CSV and records its import.</summary>
/// <param name="access">The access.</param>
/// <param name="intake">The intake.</param>
/// <param name="files">The files.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="mapper">The mapper.</param>
public sealed class StartImportCommandHandler(PlatformScaleAccess access, BackgroundTaskIntake intake, IDataExportFileStore files, ITenantProvider tenants, IMapper mapper)
    : IRequestHandler<StartImportCommand, BackgroundTaskDto>
{
    /// <inheritdoc/>
    public Task<BackgroundTaskDto> Handle(StartImportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BackgroundTaskDto> HandleCoreAsync(StartImportCommand request, CancellationToken cancellationToken)
    {
        var module = BackgroundTaskTypes.ImportModule(request.Target!);
        await access.RequireAsync(module, ModuleAccessLevel.Write, cancellationToken).ConfigureAwait(false);
        var plan = await intake.EnsureCapacityAsync(cancellationToken).ConfigureAwait(false);
        var rows = PlatformImportTask.CountRows(request.Content, plan.MaxBatchRows);
        if (rows > plan.MaxBatchRows)
        {
            throw PlatformScaleErrors.BatchTooLarge(plan.MaxBatchRows);
        }

        var task = new BackgroundTask
        {
            Type = BackgroundTaskTypes.ImportPrefix + request.Target,
            Queue = "imports",
            TotalRows = rows,
            Parameters = JsonSerializer.Serialize(new ImportParameters(request.Target!, request.FileName!)),
        };
        task.InputPath = $"platform-tasks/{tenants.TenantId:N}/{task.Id:N}/input.csv";
        await files.SaveAsync(task.InputPath, request.Content, cancellationToken).ConfigureAwait(false);
        await intake.AddAsync(task, "import", request.Target!, cancellationToken).ConfigureAwait(false);
        return mapper.Map<BackgroundTaskDto>(task);
    }
}
