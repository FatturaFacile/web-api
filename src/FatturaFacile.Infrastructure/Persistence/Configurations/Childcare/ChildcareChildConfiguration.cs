// <copyright file="ChildcareChildConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Childcare;

/// <summary>Maps <see cref="ChildcareChild"/> to the cc_children table.</summary>
public sealed class ChildcareChildConfiguration : IEntityTypeConfiguration<ChildcareChild>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ChildcareChild> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cc_children");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.ReferenceCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.FirstNameProtected).IsRequired();
        _ = builder.Property(e => e.LastNameProtected).IsRequired();
        _ = builder.Property(e => e.SubsidyCanton).HasMaxLength(2);
        _ = builder.Property(e => e.Status).HasMaxLength(10).IsRequired();
        _ = builder.HasOne<ChildcareGroup>().WithMany().HasForeignKey(e => e.GroupId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.BillingContactId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.ReferenceCode }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
