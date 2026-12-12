// <copyright file="RebateSettlementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Rebates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RebateSettlement"/> to the Laravel table "rebate_settlements".
/// </summary>
public sealed class RebateSettlementConfiguration : IEntityTypeConfiguration<RebateSettlement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RebateSettlement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rebate_settlements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.AgreementId).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(RebateAgreement.CurrencyLength).IsRequired();
        _ = builder.Property(e => e.SettlementType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.CreditNoteId);
        _ = builder.Property(e => e.SettledOn).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(RebateSettlement.NotesMaxLength);
        _ = builder.Property(e => e.Status).HasMaxLength(16).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RebateAgreement>().WithMany().HasForeignKey(e => e.AgreementId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AgreementId });
        _ = builder.HasIndex(e => e.CreditNoteId);
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
