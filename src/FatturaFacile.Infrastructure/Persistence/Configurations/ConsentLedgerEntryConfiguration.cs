// <copyright file="ConsentLedgerEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ConsentLedgerEntry"/> to "privacy_consent_ledger".
/// </summary>
public sealed class ConsentLedgerEntryConfiguration : IEntityTypeConfiguration<ConsentLedgerEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsentLedgerEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("privacy_consent_ledger");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Sequence).IsRequired();
        _ = builder.Property(e => e.SubjectType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SubjectEntityId).HasMaxLength(64);
        _ = builder.Property(e => e.SubjectIdentifierHash).HasMaxLength(128).IsRequired();
        _ = builder.Property(e => e.PurposeCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.ConsentGranted);
        _ = builder.Property(e => e.PolicyVersion).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.CapturedAt).IsRequired();
        _ = builder.Property(e => e.IpAddress).HasMaxLength(45);
        _ = builder.Property(e => e.UserAgent).HasMaxLength(ConsentLedgerEntry.UserAgentMaxLength);
        _ = builder.Property(e => e.ProofChannel).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.PreviousEntryHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.EntryHash).HasMaxLength(64).IsRequired();

        _ = builder.HasIndex(e => new { e.TenantId, e.Sequence }).IsUnique();
        _ = builder.HasIndex(e => e.SubjectIdentifierHash);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
