// <copyright file="UsTaxNexusConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="UsTaxNexus"/> to the Laravel table "us_tax_nexus": the nexus periods of a tenant in the states.
/// </summary>
public sealed class UsTaxNexusConfiguration : IEntityTypeConfiguration<UsTaxNexus>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<UsTaxNexus> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("us_tax_nexus");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.State).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.NexusType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.EstablishedOn);
        _ = builder.Property(e => e.EndedOn);
        _ = builder.Property(e => e.RegistrationNumber).HasMaxLength(UsTaxNexus.RegistrationNumberMaxLength);
        _ = builder.Property(e => e.SalesThreshold).HasPrecision(18, 2);
        _ = builder.Property(e => e.TransactionsThreshold);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.State });
    }
}
