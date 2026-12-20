// <copyright file="IntrastatDeclarationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="IntrastatDeclaration"/> to the intrastat_declarations table.</summary>
public sealed class IntrastatDeclarationConfiguration : IEntityTypeConfiguration<IntrastatDeclaration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<IntrastatDeclaration> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("intrastat_declarations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Flow).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Year);
        _ = builder.Property(e => e.Periodicity).HasMaxLength(1).IsRequired();
        _ = builder.Property(e => e.Period);
        _ = builder.Property(e => e.ReferenceNumber);
        _ = builder.Property(e => e.ContentCode);
        _ = builder.Property(e => e.SpecialCaseCode);
        _ = builder.Property(e => e.ObligatedVatNumber).HasMaxLength(11);
        _ = builder.Property(e => e.DelegateVatNumber).HasMaxLength(11);
        _ = builder.Property(e => e.IncludesStatisticalData);
        _ = builder.Property(e => e.HasAnnualFlowsAbove20Million);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ValidatedAt);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.ProtocolNumber).HasMaxLength(60);
        _ = builder.Property(e => e.SubmittedBy);
        _ = builder.Property(e => e.GenerationReport);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.Property(e => e.LastExportFileName).HasMaxLength(255);
        _ = builder.Property(e => e.LastExportedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Flow, e.Year, e.Period });
        _ = builder.HasIndex(e => new { e.TenantId, e.ReferenceNumber });
    }
}
