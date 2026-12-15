// <copyright file="ReconciliationProposalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps the table of the proposals of the smart reconciliation.</summary>
public sealed class ReconciliationProposalConfiguration : IEntityTypeConfiguration<ReconciliationProposal>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReconciliationProposal> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("reconciliation_proposals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.DocumentType).HasMaxLength(30).IsRequired();
        _ = builder.Property(p => p.DocumentNumber).HasMaxLength(100).IsRequired();
        _ = builder.Property(p => p.Rule).HasMaxLength(40).IsRequired();
        _ = builder.Property(p => p.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(p => p.Reasons).HasMaxLength(255).IsRequired();
        _ = builder.Property(p => p.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(p => p.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(p => p.MatchedAmount).HasPrecision(18, 2);
        _ = builder.Property(p => p.FeeAmount).HasPrecision(18, 2);
        _ = builder.Property(p => p.FxDifference).HasPrecision(18, 2);
        _ = builder.Property(p => p.ResidualAmount).HasPrecision(18, 2);
        _ = builder.Property(p => p.Rate).HasPrecision(18, 10);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<BankStatementLine>().WithMany().HasForeignKey(p => p.BankStatementLineId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => new { p.BankStatementLineId, p.DocumentType, p.DocumentId }).IsUnique();
        _ = builder.HasIndex(p => new { p.TenantId, p.Status });
    }
}
