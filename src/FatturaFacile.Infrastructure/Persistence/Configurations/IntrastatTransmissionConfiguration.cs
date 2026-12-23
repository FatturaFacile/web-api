// <copyright file="IntrastatTransmissionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="IntrastatTransmission"/> to the intrastat_transmissions table.</summary>
public sealed class IntrastatTransmissionConfiguration : IEntityTypeConfiguration<IntrastatTransmission>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<IntrastatTransmission> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("intrastat_transmissions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DeclarationId);
        _ = builder.Property(e => e.Channel).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.FileName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.ContentSha256).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ProtocolNumber).HasMaxLength(60);
        _ = builder.Property(e => e.Detail).HasMaxLength(1000);
        _ = builder.Property(e => e.AttemptedAt);
        _ = builder.Property(e => e.AttemptedBy);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<IntrastatDeclaration>().WithMany().HasForeignKey(e => e.DeclarationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.DeclarationId, e.AttemptedAt });
    }
}
