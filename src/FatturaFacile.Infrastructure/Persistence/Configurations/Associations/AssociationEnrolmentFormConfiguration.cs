// <copyright file="AssociationEnrolmentFormConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationEnrolmentForm"/> to the assoc_enrolment_forms table.
/// </summary>
public sealed class AssociationEnrolmentFormConfiguration : IEntityTypeConfiguration<AssociationEnrolmentForm>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationEnrolmentForm> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_enrolment_forms");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.PublicToken).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.ApprovalMode).HasMaxLength(20).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationYear>().WithMany().HasForeignKey(e => e.YearId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<AssociationMembershipType>().WithMany().HasForeignKey(e => e.MembershipTypeId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => e.PublicToken).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.IsActive });
    }
}
