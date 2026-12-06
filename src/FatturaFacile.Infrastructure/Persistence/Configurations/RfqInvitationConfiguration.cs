// <copyright file="RfqInvitationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RfqInvitation"/> to "procurement_rfq_suppliers".
/// </summary>
public sealed class RfqInvitationConfiguration : IEntityTypeConfiguration<RfqInvitation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RfqInvitation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("procurement_rfq_suppliers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(i => i.AccessTokenHash).HasMaxLength(64);
        _ = builder.Property(i => i.DeclinedReason);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Rfq>().WithMany().HasForeignKey(i => i.RfqId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => new { i.RfqId, i.SupplierId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(i => i.AccessTokenHash).IsUnique().HasFilter("access_token_hash IS NOT NULL");
    }
}
