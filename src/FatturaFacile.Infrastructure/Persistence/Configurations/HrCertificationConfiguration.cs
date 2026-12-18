// <copyright file="HrCertificationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="Certification"/>.</summary>
public sealed class HrCertificationConfiguration : IEntityTypeConfiguration<Certification>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Certification> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_certifications");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.CourseId);
        _ = builder.Property(e => e.Code).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.CertificateNumber).HasMaxLength(100);
        _ = builder.Property(e => e.IssuingAuthority).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.IssueDate);
        _ = builder.Property(e => e.ExpiryDate);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.IsMandatory);
        _ = builder.Property(e => e.RenewalAlertSentAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId });
        _ = builder.HasIndex(e => new { e.TenantId, e.ExpiryDate });
    }
}
