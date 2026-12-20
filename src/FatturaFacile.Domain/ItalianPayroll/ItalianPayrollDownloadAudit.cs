// <copyright file="ItalianPayrollDownloadAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ItalianPayroll;

/// <summary>The trace of an employee opening a payslip or a certification.</summary>
public sealed class ItalianPayrollDownloadAudit : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the distribution that was opened.</summary>
    public Guid DistributionId { get; set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the kind of document, one of <see cref="ItalianPayrollDocumentKinds"/>.</summary>
    public string DocumentKind { get; set; } = string.Empty;

    /// <summary>Gets or sets the address of the caller.</summary>
    public string? IpAddress { get; set; }

    /// <summary>Gets or sets the user agent of the caller.</summary>
    public string? UserAgent { get; set; }

    /// <summary>Gets or sets a value indicating whether the employee confirmed with a biometric check.</summary>
    public bool BiometricConfirmed { get; set; }

    /// <summary>Gets or sets when the document was opened.</summary>
    public DateTime OccurredAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
