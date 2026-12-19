// <copyright file="RecCandidateApplicationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CandidateApplication"/> to the rec_candidate_applications table.</summary>
public sealed class RecCandidateApplicationConfiguration : IEntityTypeConfiguration<CandidateApplication>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CandidateApplication> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rec_candidate_applications");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Reference).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.JobOpeningId);
        _ = builder.Property(e => e.FirstName).IsRequired();
        _ = builder.Property(e => e.LastName).IsRequired();
        _ = builder.Property(e => e.Email);
        _ = builder.Property(e => e.Phone);
        _ = builder.Property(e => e.CoverLetter);
        _ = builder.Property(e => e.Locale).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Source).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Stage).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.StageEnteredAt);
        _ = builder.Property(e => e.BoardPosition);
        _ = builder.Property(e => e.CvStorageKey).HasMaxLength(255);
        _ = builder.Property(e => e.CvOriginalName).HasMaxLength(255);
        _ = builder.Property(e => e.CvMimeType).HasMaxLength(100);
        _ = builder.Property(e => e.CvSizeBytes);
        _ = builder.Property(e => e.CvParseStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Skills).IsRequired();
        _ = builder.Property(e => e.ConsentGivenAt);
        _ = builder.Property(e => e.ConsentTextVersion).HasMaxLength(60);
        _ = builder.Property(e => e.PrivacyConsentExpiresAt);
        _ = builder.Property(e => e.RetentionMonths);
        _ = builder.Property(e => e.AnonymizedAt);
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.RejectionReasonCode).HasMaxLength(30);
        _ = builder.Property(e => e.RejectionNote);
        _ = builder.Property(e => e.ConsentExtendedAt);
        _ = builder.Property(e => e.HiredEmployeeId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Reference }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.JobOpeningId, e.Stage });
    }
}
