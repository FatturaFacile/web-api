// <copyright file="IntercompanyPartyLinkConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntercompanyPartyLink"/>.
/// </summary>
public sealed class IntercompanyPartyLinkConfiguration : IEntityTypeConfiguration<IntercompanyPartyLink>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<IntercompanyPartyLink> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.ToTable("ic_party_links");
        _ = builder.Property(e => e.Role).HasMaxLength(20);
        _ = builder.HasIndex(e => new { e.GroupId, e.EntityTenantId, e.CounterpartyTenantId, e.Role }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
