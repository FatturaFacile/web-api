// <copyright file="EmployeeDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>A file of the personnel file of an employee.</summary>
public sealed class EmployeeDocument : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the kind of document.</summary>
    public string DocumentType { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the relative storage path.</summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>Gets or sets the client file name.</summary>
    public string OriginalName { get; set; } = string.Empty;

    /// <summary>Gets or sets the content type.</summary>
    public string MimeType { get; set; } = string.Empty;

    /// <summary>Gets or sets the size.</summary>
    public long SizeBytes { get; set; }

    /// <summary>Gets or sets the day of issue.</summary>
    public DateOnly? IssueDate { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ExpiryDate { get; set; }

    /// <summary>Gets or sets the day until which the file is kept.</summary>
    public DateOnly? RetentionUntil { get; set; }

    /// <summary>Gets or sets a value indicating whether the file holds health data.</summary>
    public bool ContainsHealthData { get; set; }

    /// <summary>Gets or sets a value indicating whether the file is confidential.</summary>
    public bool IsConfidential { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the employee may see the file.</summary>
    public bool VisibleToEmployee { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = "valid";

    /// <summary>Gets or sets the user who uploaded the file.</summary>
    public Guid? UploadedBy { get; set; }

    /// <summary>Gets or sets the version number.</summary>
    public int Version { get; set; } = 1;

    /// <summary>Gets or sets the identifier shared by the versions of one document.</summary>
    public Guid VersionGroupId { get; set; }

    /// <summary>Gets or sets the version this one replaces.</summary>
    public Guid? SupersedesId { get; set; }

    /// <summary>Gets or sets a value indicating whether this is the latest version.</summary>
    public bool IsCurrent { get; set; } = true;

    /// <summary>Gets or sets the SHA-256 of the content, in lower case hexadecimal.</summary>
    public string ChecksumSha256 { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
