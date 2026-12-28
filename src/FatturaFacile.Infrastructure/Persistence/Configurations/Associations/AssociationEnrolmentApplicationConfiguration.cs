// <copyright file="AssociationEnrolmentApplicationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationEnrolmentApplication"/> to the assoc_enrolment_applications table.
/// </summary>
public sealed class AssociationEnrolmentApplicationConfiguration : IEntityTypeConfiguration<AssociationEnrolmentApplication>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationEnrolmentApplication> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_enrolment_applications");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PayloadProtected).IsRequired();
        _ = builder.Property(e => e.TrackingHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.DecisionReference).HasMaxLength(255);
        _ = builder.Property(e => e.DecisionNotes).HasMaxLength(1000);
        _ = builder.Property(e => e.SubmittedIp).HasMaxLength(45);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationEnrolmentForm>().WithMany().HasForeignKey(e => e.FormId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<AssociationMember>().WithMany().HasForeignKey(e => e.MemberId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<AssociationMembership>().WithMany().HasForeignKey(e => e.MembershipId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => e.TrackingHash).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
