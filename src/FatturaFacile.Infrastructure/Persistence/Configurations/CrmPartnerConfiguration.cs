// <copyright file="CrmPartnerConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmPartner"/> to "crm_partners".</summary>
public sealed class CrmPartnerConfiguration : IEntityTypeConfiguration<CrmPartner>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmPartner> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_partners");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.PartnerType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ContactEmail).HasMaxLength(190);
        _ = builder.Property(e => e.ClosedRevenue).HasPrecision(15, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasOne<CrmAccount>().WithMany().HasForeignKey(e => e.AccountId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<CrmPartnerTier>().WithMany().HasForeignKey(e => e.TierId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
