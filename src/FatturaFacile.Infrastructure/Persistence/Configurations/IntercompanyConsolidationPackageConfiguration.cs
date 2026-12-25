// <copyright file="IntercompanyConsolidationPackageConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntercompanyConsolidationPackage"/>.
/// </summary>
public sealed class IntercompanyConsolidationPackageConfiguration : IEntityTypeConfiguration<IntercompanyConsolidationPackage>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<IntercompanyConsolidationPackage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.ToTable("ic_consolidation_packages");
        _ = builder.Property(e => e.Standard).HasMaxLength(20);
        _ = builder.Property(e => e.Checksum).HasMaxLength(64);
        _ = builder.HasIndex(e => e.RunId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
