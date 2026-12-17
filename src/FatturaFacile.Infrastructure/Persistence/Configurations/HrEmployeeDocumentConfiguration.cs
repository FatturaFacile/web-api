// <copyright file="HrEmployeeDocumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="EmployeeDocument"/> to the hr_employee_documents table.</summary>
public sealed class HrEmployeeDocumentConfiguration : IEntityTypeConfiguration<EmployeeDocument>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EmployeeDocument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_employee_documents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.FilePath).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.OriginalName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.MimeType).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.SizeBytes);
        _ = builder.Property(e => e.IssueDate);
        _ = builder.Property(e => e.ExpiryDate);
        _ = builder.Property(e => e.RetentionUntil);
        _ = builder.Property(e => e.ContainsHealthData);
        _ = builder.Property(e => e.IsConfidential);
        _ = builder.Property(e => e.VisibleToEmployee);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.UploadedBy);
        _ = builder.Property(e => e.Version);
        _ = builder.Property(e => e.VersionGroupId);
        _ = builder.Property(e => e.SupersedesId);
        _ = builder.Property(e => e.IsCurrent);
        _ = builder.Property(e => e.ChecksumSha256).HasMaxLength(64).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId });
        _ = builder.HasIndex(e => new { e.TenantId, e.VersionGroupId, e.Version }).IsUnique();
    }
}
