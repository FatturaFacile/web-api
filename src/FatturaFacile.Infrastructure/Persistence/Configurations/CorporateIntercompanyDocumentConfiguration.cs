// <copyright file="CorporateIntercompanyDocumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CorporateIntercompanyDocument"/> to "intercompany_documents".</summary>
public sealed class CorporateIntercompanyDocumentConfiguration : IEntityTypeConfiguration<CorporateIntercompanyDocument>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CorporateIntercompanyDocument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("intercompany_documents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TransactionId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.CounterpartyCompanyId);
        _ = builder.Property(e => e.Side).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.DocumentType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SeriesCode).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.DocumentDate);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.NetAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.TaxAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.GrossAmount).HasPrecision(18, 4);
        _ = builder.Property<IReadOnlyList<CorporateIntercompanyDocumentLine>?>(nameof(CorporateIntercompanyDocument.Lines)).HasJsonListConversion().IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.HasOne<CorporateIntercompanyTransaction>().WithMany().HasForeignKey(e => e.TransactionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TransactionId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
