// <copyright file="PayrollPayslipLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The link the employee opens a delivered payslip with; only the hash of the token is stored.</summary>
public sealed class PayrollPayslipLink : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The wrong birth dates after which the link is locked.</summary>
    public const int MaximumFailedAttempts = 5;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the payslip.</summary>
    public Guid PayslipId { get; set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the SHA-256 hash of the token, in lower case hexadecimal.</summary>
    public string TokenHash { get; set; } = string.Empty;

    /// <summary>Gets or sets when the link expires.</summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>Gets or sets when the payslip was last opened.</summary>
    public DateTime? OpenedAt { get; set; }

    /// <summary>Gets or sets the wrong birth dates since the last successful opening.</summary>
    public int FailedAttempts { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
