// <copyright file="AssociationDataSubjectRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>EF Core mapping of <see cref="AssociationDataSubjectRequest"/>.</summary>
public sealed class AssociationDataSubjectRequestConfiguration : IEntityTypeConfiguration<AssociationDataSubjectRequest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationDataSubjectRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_data_subject_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.RequesterNameProtected).IsRequired();
        _ = builder.Property(e => e.ExtensionReason).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.DueOn });
        _ = builder.HasIndex(e => e.MemberId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationMember>().WithMany().HasForeignKey(e => e.MemberId).OnDelete(DeleteBehavior.SetNull);
    }
}
