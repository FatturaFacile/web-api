// <copyright file="DuplicateCandidateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterData;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DuplicateCandidate"/>.</summary>
public sealed class DuplicateCandidateConfiguration : IEntityTypeConfiguration<DuplicateCandidate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DuplicateCandidate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mdm_duplicate_candidates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ExistingPartnerId);
        _ = builder.Property(e => e.OtherPartnerId);
        _ = builder.Property(e => e.IncomingPayload).IsRequired();
        _ = builder.Property(e => e.SimilarityScore);
        _ = builder.Property(e => e.MatchReasons).IsRequired();
        _ = builder.Property(e => e.Source).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ResolutionAction).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ResolvedByUserId);
        _ = builder.Property(e => e.ResolvedAt);
        _ = builder.Property(e => e.Fingerprint).HasMaxLength(80).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.ResolutionAction, e.SimilarityScore });
        _ = builder.HasIndex(e => new { e.TenantId, e.Fingerprint });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
