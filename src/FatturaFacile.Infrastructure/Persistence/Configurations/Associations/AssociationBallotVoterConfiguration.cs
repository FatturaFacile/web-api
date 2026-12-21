// <copyright file="AssociationBallotVoterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationBallotVoter"/> to the assoc_ballot_voters table.
/// </summary>
public sealed class AssociationBallotVoterConfiguration : IEntityTypeConfiguration<AssociationBallotVoter>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationBallotVoter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_ballot_voters");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Channel).HasMaxLength(20).IsRequired();
        _ = builder.HasIndex(e => new { e.BallotId, e.ParticipantId }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.BallotId });
    }
}
