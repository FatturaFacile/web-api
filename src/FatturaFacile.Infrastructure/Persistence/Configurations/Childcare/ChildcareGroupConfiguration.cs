// <copyright file="ChildcareGroupConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Childcare;

/// <summary>Maps <see cref="ChildcareGroup"/> to the cc_groups table.</summary>
public sealed class ChildcareGroupConfiguration : IEntityTypeConfiguration<ChildcareGroup>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ChildcareGroup> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cc_groups");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.Name).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.Name });
    }
}
