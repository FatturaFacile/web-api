// <copyright file="HrNightCompensationBalanceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="NightCompensationBalance"/> to the hr_night_compensation_balances table.</summary>
public sealed class HrNightCompensationBalanceConfiguration : IEntityTypeConfiguration<NightCompensationBalance>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<NightCompensationBalance> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_night_compensation_balances");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.YtdNightShifts);
        _ = builder.Property(e => e.IsRegularNightWorker);
        _ = builder.Property(e => e.TotalNightMinutes);
        _ = builder.Property(e => e.AccruedRestMinutes);
        _ = builder.Property(e => e.TakenRestMinutes);
        _ = builder.Property(e => e.RemainingRestMinutes);
        _ = builder.Property(e => e.CashSupplementMinutes);
        _ = builder.Property(e => e.CompensationMode).HasMaxLength(30).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.Year }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
