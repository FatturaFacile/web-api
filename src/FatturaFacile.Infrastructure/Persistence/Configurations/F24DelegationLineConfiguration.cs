// <copyright file="F24DelegationLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="F24DelegationLine"/> to the Laravel table "f24_delegation_lines".</summary>
public sealed class F24DelegationLineConfiguration : IEntityTypeConfiguration<F24DelegationLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<F24DelegationLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("f24_delegation_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.F24DelegationId);
        _ = builder.Property(e => e.Position);
        _ = builder.Property(e => e.Section).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TaxCode).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.InstitutionCode).HasMaxLength(20);
        _ = builder.Property(e => e.ReferenceNumber).HasMaxLength(20);
        _ = builder.Property(e => e.Installment).HasMaxLength(8);
        _ = builder.Property(e => e.ReferencePeriod).HasMaxLength(8);
        _ = builder.Property(e => e.ReferencePeriodTo).HasMaxLength(8);
        _ = builder.Property(e => e.ReferenceYear).HasMaxLength(4);
        _ = builder.Property(e => e.DebitAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.CreditAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.LineKind).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SourceType).HasMaxLength(40);
        _ = builder.Property(e => e.SourceId);
        _ = builder.Property(e => e.ImuFlags);
        _ = builder.Property(e => e.Description).HasMaxLength(255);
        _ = builder.HasOne<F24Delegation>().WithMany().HasForeignKey(e => e.F24DelegationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
