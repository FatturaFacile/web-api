// <copyright file="CrmDealRegistrationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmDealRegistration"/> to "crm_deal_registrations".</summary>
public sealed class CrmDealRegistrationConfiguration : IEntityTypeConfiguration<CrmDealRegistration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmDealRegistration> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_deal_registrations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerName).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.CustomerKey).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.ExpectedAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DecisionReason).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerKey, e.Status });
        _ = builder.HasOne<CrmPartner>().WithMany().HasForeignKey(e => e.PartnerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CrmOpportunity>().WithMany().HasForeignKey(e => e.OpportunityId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
