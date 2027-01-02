// <copyright file="AssociationStatementMappingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>Maps <see cref="AssociationStatementMapping"/> to the "assoc_statement_mappings" table.</summary>
public sealed class AssociationStatementMappingConfiguration : IEntityTypeConfiguration<AssociationStatementMapping>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationStatementMapping> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_statement_mappings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Scheme).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.LineCode).HasMaxLength(40).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.Scheme });
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(e => e.AccountId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
