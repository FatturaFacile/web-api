// <copyright file="PlatformExportTask.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DataExport;
using FatturaFacile.Domain.PlatformScalability;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Builds the file of an export task.</summary>
/// <param name="sources">The datasets.</param>
/// <param name="files">The file store.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="time">The clock.</param>
public sealed class PlatformExportTask(
    PlatformDataSources sources,
    IDataExportFileStore files,
    IRepository<BackgroundTask> tasks,
    IQueryExecutor executor,
    ITenantProvider tenants,
    TimeProvider time)
{
    /// <summary>The module of the exported dataset.</summary>
    /// <param name="task">The task.</param>
    /// <returns>The module code.</returns>
    public string ModuleOf(BackgroundTask task)
    {
        ArgumentNullException.ThrowIfNull(task);
        return sources.Get(Parameters(task).Resource).Module;
    }

    /// <summary>Runs the export.</summary>
    /// <param name="task">The tracked task; the caller saves it.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>False when the task was cancelled.</returns>
    public Task<bool> RunAsync(BackgroundTask task, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(task);
        return RunCoreAsync(task, cancellationToken);
    }

    private static ExportParameters Parameters(BackgroundTask task) => JsonSerializer.Deserialize<ExportParameters>(task.Parameters)!;

    private async Task<bool> RunCoreAsync(BackgroundTask task, CancellationToken cancellationToken)
    {
        var parameters = Parameters(task);
        var source = sources.Get(parameters.Resource);
        var output = new MemoryStream();
        await using var disposal = output.ConfigureAwait(false);
        var rows = await PlatformExporter.WriteAsync(source, parameters.Filter, parameters.Format, output, cancellationToken).ConfigureAwait(false);
        var id = task.Id;
        if (await executor.CountAsync(tasks.Query().Where(t => t.Id == id && t.CancelRequestedAt != null), cancellationToken).ConfigureAwait(false) > 0)
        {
            return false;
        }

        var name = string.Create(CultureInfo.InvariantCulture, $"{source.Key}-{time.GetUtcNow().UtcDateTime:yyyyMMdd-HHmmss}.{parameters.Format}");
        var path = $"platform-tasks/{tenants.TenantId:N}/{task.Id:N}/{name}";
        await files.SaveAsync(path, output.ToArray(), cancellationToken).ConfigureAwait(false);
        task.ArtifactPath = path;
        task.ArtifactName = name;
        task.ArtifactMime = PlatformRowWriter.ContentType(parameters.Format);
        task.TotalRows = rows;
        task.ProcessedRows = rows;
        task.Result = JsonSerializer.Serialize(new Dictionary<string, object>(StringComparer.Ordinal) { ["rows"] = rows, ["resource"] = source.Key, ["format"] = parameters.Format });
        return true;
    }
}
