// <copyright file="TaxF24LineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxPayments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxF24Line"/> to the tpc_f24_lines table.</summary>
public sealed class TaxF24LineConfiguration : IEntityTypeConfiguration<TaxF24Line>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxF24Line> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tpc_f24_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DelegationId);
        _ = builder.Property(e => e.Section).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TaxCode).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.EntityCode).HasMaxLength(20);
        _ = builder.Property(e => e.Installment).HasMaxLength(8);
        _ = builder.Property(e => e.ReferenceNumber).HasMaxLength(20);
        _ = builder.Property(e => e.ReferenceYear).HasMaxLength(4);
        _ = builder.Property(e => e.DebitAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.CreditAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Source).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SourceId);
        _ = builder.Property(e => e.TaxCreditId);
        _ = builder.Property(e => e.RavvedimentoReferenceId);
        _ = builder.Property(e => e.Position);
        _ = builder.HasOne<TaxF24Delegation>().WithMany().HasForeignKey(e => e.DelegationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.DelegationId, e.Position });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
