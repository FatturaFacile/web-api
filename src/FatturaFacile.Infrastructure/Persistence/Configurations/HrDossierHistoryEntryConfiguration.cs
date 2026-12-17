// <copyright file="HrDossierHistoryEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DossierHistoryEntry"/>.</summary>
public sealed class HrDossierHistoryEntryConfiguration : IEntityTypeConfiguration<DossierHistoryEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DossierHistoryEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_employee_dossier_history");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.ContractId);
        _ = builder.Property(e => e.ChangeType).HasMaxLength(48).IsRequired();
        _ = builder.Property(e => e.EffectiveDate);
        _ = builder.Property(e => e.RecordedAt);
        _ = builder.Property(e => e.RecordedByUserId);
        _ = builder.Property(e => e.PreviousSnapshot);
        _ = builder.Property(e => e.NewSnapshot);
        _ = builder.Property(e => e.Reason).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId });
    }
}
