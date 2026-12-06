// <copyright file="ScimProvisioningLogger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Appends the entries of the SCIM provisioning log (the caller saves the unit of work).
/// </summary>
/// <param name="logs">The log repository.</param>
/// <param name="context">The token of the current request.</param>
public sealed class ScimProvisioningLogger(IRepository<ScimProvisioningLog> logs, ScimRequestContext context)
{
    /// <summary>
    /// Records an operation.
    /// </summary>
    /// <param name="resource">The resource kind.</param>
    /// <param name="operation">The operation.</param>
    /// <param name="success">Whether the operation succeeded.</param>
    /// <param name="resourceId">The resource identifier.</param>
    /// <param name="resourceName">The resource name.</param>
    /// <param name="error">The failure reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the entry is staged.</returns>
    public Task RecordAsync(string resource, string operation, bool success, string? resourceId, string? resourceName, string? error, CancellationToken cancellationToken)
    {
        var entry = new ScimProvisioningLog(resource, operation, success ? ScimLogStatuses.Success : ScimLogStatuses.Failure);
        entry.Describe(resourceId, resourceName, context.TokenId, error);
        return logs.AddAsync(entry, cancellationToken);
    }
}
