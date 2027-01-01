// <copyright file="CrmLossReasonConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmLossReason"/> to "crm_loss_reasons".</summary>
public sealed class CrmLossReasonConfiguration : IEntityTypeConfiguration<CrmLossReason>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmLossReason> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_loss_reasons");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Translations).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
