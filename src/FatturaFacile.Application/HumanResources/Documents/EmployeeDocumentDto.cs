// <copyright file="EmployeeDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>The view of a document of the personnel file (metadata only).</summary>
public sealed record EmployeeDocumentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the kind of document.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the client file name.</summary>
    public string OriginalName { get; init; } = string.Empty;

    /// <summary>Gets the content type.</summary>
    public string MimeType { get; init; } = string.Empty;

    /// <summary>Gets the size.</summary>
    public long SizeBytes { get; init; }

    /// <summary>Gets the day of issue.</summary>
    public DateOnly? IssueDate { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ExpiryDate { get; init; }

    /// <summary>Gets the day until which the file is kept.</summary>
    public DateOnly? RetentionUntil { get; init; }

    /// <summary>Gets a value indicating whether the file holds health data.</summary>
    public bool ContainsHealthData { get; init; }

    /// <summary>Gets a value indicating whether the file is confidential.</summary>
    public bool IsConfidential { get; init; }

    /// <summary>Gets a value indicating whether the employee may see the file.</summary>
    public bool VisibleToEmployee { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the version number.</summary>
    public int Version { get; init; }

    /// <summary>Gets the identifier shared by the versions.</summary>
    public Guid VersionGroupId { get; init; }

    /// <summary>Gets the replaced version.</summary>
    public Guid? SupersedesId { get; init; }

    /// <summary>Gets a value indicating whether this is the latest version.</summary>
    public bool IsCurrent { get; init; }

    /// <summary>Gets the SHA-256 of the content.</summary>
    public string ChecksumSha256 { get; init; } = string.Empty;

    /// <summary>Gets the uploader.</summary>
    public Guid? UploadedBy { get; init; }

    /// <summary>Gets the upload instant.</summary>
    public DateTime? CreatedAt { get; init; }
}
