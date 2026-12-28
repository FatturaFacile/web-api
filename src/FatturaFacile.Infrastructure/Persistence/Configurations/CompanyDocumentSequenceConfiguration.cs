// <copyright file="CompanyDocumentSequenceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CompanyDocumentSequence"/> to "company_document_sequences".</summary>
public sealed class CompanyDocumentSequenceConfiguration : IEntityTypeConfiguration<CompanyDocumentSequence>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CompanyDocumentSequence> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("company_document_sequences");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.SeriesCode).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.LastNumber).IsConcurrencyToken();
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.CompanyId, e.SeriesCode, e.Year }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
