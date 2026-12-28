// <copyright file="AssociationCourseConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationCourse"/> to the assoc_courses table.
/// </summary>
public sealed class AssociationCourseConfiguration : IEntityTypeConfiguration<AssociationCourse>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationCourse> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_courses");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Code).HasMaxLength(50);
        _ = builder.Property(e => e.Title).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Location).HasMaxLength(255);
        _ = builder.Property(e => e.RequiredCertificate).HasMaxLength(20);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationYear>().WithMany().HasForeignKey(e => e.YearId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<AssociationAccessArea>().WithMany().HasForeignKey(e => e.AccessAreaId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<AssociationFeePlan>().WithMany().HasForeignKey(e => e.FeePlanId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.Kind, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.DisciplineId });
    }
}
