// <copyright file="LedgerSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="LedgerSetting"/> to "gl_ledger_settings": one row per tenant.
/// </summary>
public sealed class LedgerSettingConfiguration : IEntityTypeConfiguration<LedgerSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LedgerSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_ledger_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.ManualJournalApprovalRequired);
        _ = builder.Property(s => s.ManualJournalApprovalThreshold).HasPrecision(18, 4);
        _ = builder.Property(s => s.FxUnrealisedGainProvisionAccountId);
        _ = builder.Property(s => s.EnforceSwissImparityPrinciple);
        _ = builder.Property(s => s.UnrealisedGainTreatment).HasMaxLength(30);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(s => s.FxUnrealisedGainProvisionAccountId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(s => s.TenantId).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
