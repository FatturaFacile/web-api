// <copyright file="RunbookConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="Runbook"/> to "observability_runbooks".</summary>
public sealed class RunbookConfiguration : IEntityTypeConfiguration<Runbook>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Runbook> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("observability_runbooks");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.Title).HasMaxLength(160).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.Title }).HasDatabaseName("obs_runbook_tenant_title_idx");
    }
}
