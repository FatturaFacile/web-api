// <copyright file="AssociationBallotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationBallot"/> to the assoc_ballots table.
/// </summary>
public sealed class AssociationBallotConfiguration : IEntityTypeConfiguration<AssociationBallot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationBallot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_ballots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Question).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.OptionsJson).IsRequired();
        _ = builder.Property(e => e.MajorityRule).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.QualifiedPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired().IsConcurrencyToken();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationMeeting>().WithMany().HasForeignKey(e => e.MeetingId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.MeetingId });
    }
}
