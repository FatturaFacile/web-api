// <copyright file="AssistantErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Assistant;

/// <summary>
/// Business and validation errors of the Assistant module.
/// </summary>
public static class AssistantErrors
{
    /// <summary>
    /// The thread does not exist or does not belong to the caller.
    /// </summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ThreadNotFound() =>
        new("assistant_thread_not_found", "The assistant conversation does not exist.", parameters: null);

    /// <summary>
    /// The question log does not exist or does not belong to the caller.
    /// </summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException LogNotFound() =>
        new("assistant_log_not_found", "The assistant question log does not exist.", parameters: null);

    /// <summary>
    /// The caller is not an owner or administrator of the tenant.
    /// </summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException LogsForbidden() =>
        new("Only owners and administrators can read the questions.");

    /// <summary>
    /// The specified thread_id does not exist for the caller in the active tenant.
    /// </summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException InvalidThreadId() =>
        RequestValidationException.ForField("thread_id", "The selected thread id is invalid.");
}
