// <copyright file="StatementLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StatementLine"/> to the Laravel table "agc_statement_lines".
/// </summary>
public sealed class StatementLineConfiguration : IEntityTypeConfiguration<StatementLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StatementLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("agc_statement_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.StatementId);
        _ = builder.Property(e => e.EntryId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.InvoiceNumber).HasMaxLength(StatementLine.InvoiceNumberMaxLength);
        _ = builder.Property(e => e.InvoiceDate);
        _ = builder.Property(e => e.CustomerName).HasMaxLength(StatementLine.CustomerNameMaxLength);
        _ = builder.Property(e => e.Role).HasMaxLength(EntryRoles.MaxLength).IsRequired();
        _ = builder.Property(e => e.AccrualBasis).HasMaxLength(AccrualBases.MaxLength).IsRequired();
        _ = builder.Property(e => e.BaseAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.Rate).HasPrecision(9, 4);
        _ = builder.Property(e => e.CommissionAmount).HasPrecision(14, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.StatementId });
        _ = builder.HasIndex(e => new { e.TenantId, e.EntryId });
    }
}
