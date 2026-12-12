// <copyright file="OpenBankingSyncRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="OpenBankingSyncRun"/> to the Laravel table "open_banking_sync_runs".
/// </summary>
public sealed class OpenBankingSyncRunConfiguration : IEntityTypeConfiguration<OpenBankingSyncRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OpenBankingSyncRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("open_banking_sync_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ConsentId).IsRequired();
        _ = builder.Property(e => e.Driver).HasMaxLength(OpenBankingConsent.DriverMaxLength).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.FromDate);
        _ = builder.Property(e => e.ToDate);
        _ = builder.Property(e => e.Fetched);
        _ = builder.Property(e => e.Imported);
        _ = builder.Property(e => e.Duplicates);
        _ = builder.Property(e => e.BankStatementId);
        _ = builder.Property(e => e.Error).HasMaxLength(OpenBankingSyncRun.ErrorMaxLength);
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.FinishedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<OpenBankingConsent>().WithMany().HasForeignKey(e => e.ConsentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ConsentId, e.StartedAt });
    }
}
