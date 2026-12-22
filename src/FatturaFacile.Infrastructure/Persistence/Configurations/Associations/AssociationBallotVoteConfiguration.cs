// <copyright file="AssociationBallotVoteConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationBallotVote"/> to the assoc_ballot_votes table.
/// </summary>
public sealed class AssociationBallotVoteConfiguration : IEntityTypeConfiguration<AssociationBallotVote>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationBallotVote> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_ballot_votes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Choice).HasMaxLength(100).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.BallotId });
    }
}
