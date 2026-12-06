// <copyright file="ScimProvisioningLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Iam;

/// <summary>
/// One call of the identity provider to the SCIM API of a tenant (table "scim_provisioning_logs").
/// </summary>
public sealed class ScimProvisioningLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ScimProvisioningLog"/> class.
    /// </summary>
    /// <param name="resource">The resource type ("User" or "Group").</param>
    /// <param name="operation">The operation ("create", "update", "delete").</param>
    /// <param name="status">The outcome ("success" or "failure").</param>
    public ScimProvisioningLog(string resource, string operation, string status)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resource);
        ArgumentException.ThrowIfNullOrWhiteSpace(operation);
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        Resource = resource.Trim();
        Operation = operation.Trim();
        Status = status.Trim();
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the resource type.
    /// </summary>
    public string Resource { get; }

    /// <summary>
    /// Gets the operation.
    /// </summary>
    public string Operation { get; }

    /// <summary>
    /// Gets the outcome.
    /// </summary>
    public string Status { get; }

    /// <summary>
    /// Gets the identifier of the resource.
    /// </summary>
    public string? ResourceId { get; private set; }

    /// <summary>
    /// Gets the name of the resource.
    /// </summary>
    public string? ResourceName { get; private set; }

    /// <summary>
    /// Gets the token that made the call.
    /// </summary>
    public Guid? ScimTokenId { get; private set; }

    /// <summary>
    /// Gets the error of a failed call.
    /// </summary>
    public string? Error { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Describes the resource, the token and the error of the call.
    /// </summary>
    /// <param name="resourceId">The resource identifier.</param>
    /// <param name="resourceName">The resource name.</param>
    /// <param name="scimTokenId">The token.</param>
    /// <param name="error">The error.</param>
    public void Describe(string? resourceId, string? resourceName, Guid? scimTokenId, string? error)
    {
        ResourceId = string.IsNullOrWhiteSpace(resourceId) ? null : resourceId.Trim();
        ResourceName = string.IsNullOrWhiteSpace(resourceName) ? null : resourceName.Trim();
        ScimTokenId = scimTokenId;
        Error = string.IsNullOrWhiteSpace(error) ? null : error.Trim();
    }
}
