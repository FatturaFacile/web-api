// <copyright file="SectionalDocumentSequenceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SectionalDocumentSequence"/> to "sectional_document_sequences".</summary>
public sealed class SectionalDocumentSequenceConfiguration : IEntityTypeConfiguration<SectionalDocumentSequence>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SectionalDocumentSequence> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sectional_document_sequences");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.BranchId);
        _ = builder.Property(s => s.SeparateVatActivityArt36Id);
        _ = builder.Property(s => s.DocumentType).HasMaxLength(40).IsRequired();
        _ = builder.Property(s => s.FiscalYear);
        _ = builder.Property(s => s.PrefixPattern).HasMaxLength(120).IsRequired();
        _ = builder.Property(s => s.PaddingLength);
        _ = builder.Property(s => s.CurrentLastNumber).IsConcurrencyToken();
        _ = builder.Property(s => s.LastIssuedDocumentDate);
        _ = builder.Property(s => s.StrictChronologicalLock);
        _ = builder.Property(s => s.SdiSeriesCode).HasMaxLength(20);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Branch>().WithMany().HasForeignKey(s => s.BranchId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SeparateVatActivityArt36>().WithMany().HasForeignKey(s => s.SeparateVatActivityArt36Id).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(s => new { s.TenantId, s.BranchId, s.DocumentType, s.FiscalYear, s.PrefixPattern }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
