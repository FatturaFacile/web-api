// <copyright file="ApprovalMatrix.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// An approval matrix (table "approval_matrixes"): the levels (<see cref="ApprovalMatrixTier"/>) of approval of a kind of
/// document by amount, optionally restricted by <see cref="ApprovalMatrixRule"/> to one cost center. Matrices belong to the
/// tenant, as the Laravel routes read them by tenant only.
/// </summary>
/// <param name="code">The unique code of the matrix.</param>
/// <param name="name">The name.</param>
/// <param name="targetEntityType">The stored class of the governed document (see <see cref="ApprovalMatrixTargets"/>).</param>
public sealed class ApprovalMatrix(string code, string name, string targetEntityType) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the code and of the name.
    /// </summary>
    public const int TextMaxLength = 255;

    /// <summary>
    /// The priority of a matrix registered through the API.
    /// </summary>
    public const int DefaultPriority = 100;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the code.
    /// </summary>
    public string Code { get; } = CatalogText.Required(code, TextMaxLength, nameof(code));

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; } = CatalogText.Required(name, TextMaxLength, nameof(name));

    /// <summary>
    /// Gets the stored class of the governed document.
    /// </summary>
    public string TargetEntityType { get; } = CatalogText.Required(targetEntityType, TextMaxLength, nameof(targetEntityType));

    /// <summary>
    /// Gets a value indicating whether the matrix is in force.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the priority when several matrices apply (reserved: the API always writes the default).
    /// </summary>
    public int Priority { get; } = DefaultPriority;

    /// <summary>
    /// Gets the currency of the matrix (reserved: the currency is kept per tier).
    /// </summary>
    public string? Currency { get; }

    /// <summary>
    /// Gets the amount below which the document is approved at once (reserved).
    /// </summary>
    public decimal? AutoApproveBelow { get; }

    /// <summary>
    /// Gets a value indicating whether the matrix is the default of its document (reserved).
    /// </summary>
    public bool IsDefault { get; }

    /// <summary>
    /// Gets the type of the fallback approver (reserved).
    /// </summary>
    public string? FallbackApproverType { get; }

    /// <summary>
    /// Gets the value of the fallback approver (reserved).
    /// </summary>
    public string? FallbackApproverValue { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Takes the matrix out of force (workflows already running keep their levels).
    /// </summary>
    public void Deactivate() => IsActive = false;
}
