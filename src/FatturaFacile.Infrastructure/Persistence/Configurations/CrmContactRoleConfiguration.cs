// <copyright file="CrmContactRoleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmContactRole"/> to "crm_contact_roles".</summary>
public sealed class CrmContactRoleConfiguration : IEntityTypeConfiguration<CrmContactRole>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmContactRole> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_contact_roles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Role).HasMaxLength(50).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.AccountId });
        _ = builder.HasIndex(e => new { e.TenantId, e.ContactId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CrmAccount>().WithMany().HasForeignKey(e => e.AccountId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.ContactId).OnDelete(DeleteBehavior.Cascade);
    }
}
