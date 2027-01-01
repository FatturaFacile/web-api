// <copyright file="CrmPartyLinkConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmPartyLink"/> to "crm_party_link_logs".</summary>
public sealed class CrmPartyLinkConfiguration : IEntityTypeConfiguration<CrmPartyLink>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmPartyLink> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_party_link_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Outcome).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.MatchedOn).HasMaxLength(200);
        _ = builder.Property(e => e.CandidateContactIds).HasMaxLength(4000);
        _ = builder.Property(e => e.Note).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.Outcome });
        _ = builder.HasIndex(e => new { e.TenantId, e.AccountId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CrmAccount>().WithMany().HasForeignKey(e => e.AccountId).OnDelete(DeleteBehavior.Cascade);
    }
}
