// <copyright file="BudgetImportConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BudgetImport"/> to the Laravel table "budget_imports".</summary>
public sealed class BudgetImportConfiguration : IEntityTypeConfiguration<BudgetImport>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BudgetImport> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("budget_imports");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.VersionId);
        _ = builder.Property(e => e.FileName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Format).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Mode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TotalRows);
        _ = builder.Property(e => e.ImportedRows);
        _ = builder.Property(e => e.ErrorRows);
        _ = builder.Property(e => e.ErrorsJson).HasColumnName("errors");
        _ = builder.Property(e => e.UserId);
        _ = builder.HasIndex(e => e.VersionId);
        _ = builder.HasOne<BudgetVersion>().WithMany().HasForeignKey(e => e.VersionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
