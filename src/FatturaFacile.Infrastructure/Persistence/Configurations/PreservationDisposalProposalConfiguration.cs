// <copyright file="PreservationDisposalProposalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PreservationDisposalProposal"/> to the preservation_disposal_proposals table.</summary>
public sealed class PreservationDisposalProposalConfiguration : IEntityTypeConfiguration<PreservationDisposalProposal>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PreservationDisposalProposal> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("preservation_disposal_proposals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PackageId);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.ExpiryDate);
        _ = builder.Property(e => e.Note).HasMaxLength(500);
        _ = builder.Property(e => e.ProposedBy);
        _ = builder.Property(e => e.ProposedAt);
        _ = builder.Property(e => e.DecidedBy);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.Property(e => e.DecisionNote).HasMaxLength(500);
        _ = builder.Property(e => e.ExecutedBy);
        _ = builder.Property(e => e.ExecutedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.PackageId, e.Status });
    }
}
