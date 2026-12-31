// <copyright file="AssociationLex398EntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>Maps <see cref="AssociationLex398Entry"/> to the assoc_lex398_entries table.</summary>
public sealed class AssociationLex398EntryConfiguration : IEntityTypeConfiguration<AssociationLex398Entry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationLex398Entry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_lex398_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Counterparty).HasMaxLength(255);
        _ = builder.Property(e => e.Description).HasMaxLength(500);
        _ = builder.Property(e => e.TaxableAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.VatRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.VatAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.TotalAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.SourceType).HasMaxLength(20).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.EntryDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.SourceType, e.SourceId }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
