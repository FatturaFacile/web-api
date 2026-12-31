// <copyright file="AssociationConsentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>Maps <see cref="AssociationConsent"/>.</summary>
public sealed class AssociationConsentConfiguration : IEntityTypeConfiguration<AssociationConsent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationConsent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_consents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Purpose).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.Method).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TextVersion).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.ProofProtected).HasColumnName("proof").IsRequired();
        _ = builder.Property(e => e.ProofHash).HasMaxLength(64).IsRequired();

        // Of two concurrent withdrawals only the first is recorded.
        _ = builder.Property(e => e.WithdrawnAt).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.ActivityId });
        _ = builder.HasIndex(e => new { e.TenantId, e.MemberId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
