// <copyright file="DunningDossierConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DunningDossier"/> to the Laravel table "dc_dossiers".</summary>
public sealed class DunningDossierConfiguration : IEntityTypeConfiguration<DunningDossier>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DunningDossier> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dc_dossiers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Number).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Principal).HasPrecision(15, 2);
        _ = builder.Property(e => e.Interest).HasPrecision(15, 2);
        _ = builder.Property(e => e.Fee).HasPrecision(15, 2);
        _ = builder.Property(e => e.Total).HasPrecision(15, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.OfficeId);
        _ = builder.Property(e => e.OfficeSnapshot);
        _ = builder.Property(e => e.ReceivableItemIds).IsRequired();
        _ = builder.Property(e => e.Snapshot);
        _ = builder.Property(e => e.Locale).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.GeneratedAt);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.SubmissionReference).HasMaxLength(255);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.Status });
    }
}
