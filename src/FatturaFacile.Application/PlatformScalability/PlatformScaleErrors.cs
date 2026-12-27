// <copyright file="PlatformScaleErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>The refusals of the platform scalability endpoints.</summary>
public static class PlatformScaleErrors
{
    /// <summary>The task does not exist or belongs to someone else.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException TaskNotFound() => new("platform_task_not_found", "Task not found.", parameters: null);

    /// <summary>The dataset does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException UnknownResource() => new("platform_unknown_resource", "Unknown dataset.", parameters: null);

    /// <summary>The user may not access the module of the dataset.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException ModuleDenied() => new(ForbiddenAccessException.PermissionDenied, "You cannot access this dataset.");

    /// <summary>The result is not available.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException NotReady() => new("platform_task_not_ready", "The result of the task is not available yet.");

    /// <summary>The task changed while it was being cancelled.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException Changed() => new("platform_task_changed", "The task changed meanwhile: reload it and retry.");

    /// <summary>The stored file is gone.</summary>
    /// <returns>The exception (410).</returns>
    public static GoneException ArtifactGone() => new("The file is no longer available.");

    /// <summary>Too many tasks are waiting.</summary>
    /// <param name="limit">The limit.</param>
    /// <returns>The exception (429).</returns>
    public static TooManyRequestsException QueueFull(int limit) => new("platform_queue_full", string.Create(CultureInfo.InvariantCulture, $"Too many tasks are waiting (limit {limit}). Wait for some to finish."), 30);

    /// <summary>The import has too many rows.</summary>
    /// <param name="rows">The limit.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException BatchTooLarge(int rows) => new("platform_batch_too_large", string.Create(CultureInfo.InvariantCulture, $"The batch has more than {rows} rows allowed by your plan."));

    /// <summary>The export has too many rows.</summary>
    /// <param name="rows">The limit.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException ExportTooLarge(int rows) => new("platform_export_too_large", string.Create(CultureInfo.InvariantCulture, $"The export has more than {rows} rows allowed by your plan. Narrow the filters."));

    /// <summary>The dataset cannot be streamed directly.</summary>
    /// <param name="rows">The limit.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException StreamTooLarge(int rows) => new("platform_stream_too_large", string.Create(CultureInfo.InvariantCulture, $"The dataset is too large to stream directly (over {rows} rows). Use the background export."));
}
