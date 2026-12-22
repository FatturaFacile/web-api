// <copyright file="AssociationFeeAssignmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationFeeAssignment"/> to the assoc_fee_assignments table.
/// </summary>
public sealed class AssociationFeeAssignmentConfiguration : IEntityTypeConfiguration<AssociationFeeAssignment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationFeeAssignment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_fee_assignments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Description).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.GrossAmount).HasPrecision(12, 2);
        _ = builder.Property(e => e.DiscountAmount).HasPrecision(12, 2);
        _ = builder.Property(e => e.NetAmount).HasPrecision(12, 2);
        _ = builder.Property(e => e.PerAttendanceAmount).HasPrecision(12, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationMember>().WithMany().HasForeignKey(e => e.MemberId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<AssociationFeePlan>().WithMany().HasForeignKey(e => e.FeePlanId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.PayerContactId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<AssociationCourse>().WithMany().HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<AssociationMembership>().WithMany().HasForeignKey(e => e.MembershipId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.MemberId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.CourseId });
    }
}
