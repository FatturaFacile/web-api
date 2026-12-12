// <copyright file="StatementCsvProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StatementCsvProfile"/> to the Laravel table "statement_csv_profiles". The name is unique in the tenant.
/// </summary>
public sealed class StatementCsvProfileConfiguration : IEntityTypeConfiguration<StatementCsvProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StatementCsvProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("statement_csv_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(StatementCsvProfile.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Delimiter).HasMaxLength(1).IsRequired();
        _ = builder.Property(e => e.HasHeader);
        _ = builder.Property(e => e.DateFormat).HasMaxLength(StatementCsvProfile.DateFormatMaxLength).IsRequired();
        _ = builder.Property(e => e.DecimalSeparator).HasMaxLength(1).IsRequired();
        _ = builder.Property(e => e.ThousandsSeparator).HasMaxLength(1);
        _ = builder.Property(e => e.AccountIban).HasMaxLength(34);
        _ = builder.Property(e => e.ColumnsJson).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Name }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
