// <copyright file="AssociationMinutesConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>EF Core mapping of <see cref="AssociationMinutes"/>.</summary>
public sealed class AssociationMinutesConfiguration : IEntityTypeConfiguration<AssociationMinutes>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationMinutes> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_minutes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.Title).HasMaxLength(255).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.BodyProtected).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.Number).HasMaxLength(40);
        _ = builder.Property(e => e.ContentHash).HasMaxLength(64);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => e.MeetingId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
