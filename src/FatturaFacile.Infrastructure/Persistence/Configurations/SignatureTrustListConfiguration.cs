// <copyright file="SignatureTrustListConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SignatureTrustList"/> to the signature_trust_lists table.</summary>
public sealed class SignatureTrustListConfiguration : IEntityTypeConfiguration<SignatureTrustList>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SignatureTrustList> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("signature_trust_lists");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Source).HasMaxLength(SignatureTrustSources.MaxLength).IsRequired();
        _ = builder.Property(e => e.LastSyncedAt);
        _ = builder.Property(e => e.LastStatus).HasMaxLength(8);
        _ = builder.Property(e => e.LastMessage).HasMaxLength(500);
        _ = builder.Property(e => e.AnchorCount);
        _ = builder.HasIndex(e => new { e.TenantId, e.Source }).IsUnique();
    }
}
