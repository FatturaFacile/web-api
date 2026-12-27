// <copyright file="StartExportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.PlatformScalability;
using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Records a background export after the guardrails of the plan.</summary>
/// <param name="sources">The sources.</param>
/// <param name="access">The access.</param>
/// <param name="intake">The intake.</param>
/// <param name="mapper">The mapper.</param>
public sealed class StartExportCommandHandler(PlatformDataSources sources, PlatformScaleAccess access, BackgroundTaskIntake intake, IMapper mapper)
    : IRequestHandler<StartExportCommand, BackgroundTaskDto>
{
    /// <inheritdoc/>
    public Task<BackgroundTaskDto> Handle(StartExportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BackgroundTaskDto> HandleCoreAsync(StartExportCommand request, CancellationToken cancellationToken)
    {
        var source = sources.Get(request.Resource!);
        await access.RequireAsync(source.Module, ModuleAccessLevel.Read, cancellationToken).ConfigureAwait(false);
        var plan = await intake.EnsureCapacityAsync(cancellationToken).ConfigureAwait(false);
        var rows = await source.CountAsync(request.Filter, cancellationToken).ConfigureAwait(false);
        if (rows > plan.MaxExportRows)
        {
            throw PlatformScaleErrors.ExportTooLarge(plan.MaxExportRows);
        }

        var task = new BackgroundTask
        {
            Type = BackgroundTaskTypes.Export,
            Queue = "reports",
            TotalRows = rows,
            Parameters = JsonSerializer.Serialize(new ExportParameters(source.Key, request.Format!, request.Filter)),
        };
        await intake.AddAsync(task, "export", source.Key, cancellationToken).ConfigureAwait(false);
        return mapper.Map<BackgroundTaskDto>(task);
    }
}
