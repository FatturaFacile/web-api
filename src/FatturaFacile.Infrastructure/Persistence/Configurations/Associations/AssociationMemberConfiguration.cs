// <copyright file="AssociationMemberConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationMember"/> to the assoc_members table.
/// </summary>
public sealed class AssociationMemberConfiguration : IEntityTypeConfiguration<AssociationMember>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationMember> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_members");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TaxCodeHash).HasMaxLength(64);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.ContactId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.ContactId });
        _ = builder.HasIndex(e => new { e.TenantId, e.TaxCodeHash }).IsUnique().HasFilter("deleted_at IS NULL AND tax_code_hash IS NOT NULL");
    }
}
