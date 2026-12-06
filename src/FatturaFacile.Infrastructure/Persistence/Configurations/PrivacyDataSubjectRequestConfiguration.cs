// <copyright file="PrivacyDataSubjectRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PrivacyDataSubjectRequest"/> to "privacy_data_subject_requests".
/// </summary>
public sealed class PrivacyDataSubjectRequestConfiguration : IEntityTypeConfiguration<PrivacyDataSubjectRequest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrivacyDataSubjectRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("privacy_data_subject_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(x => x.TenantId);
        _ = builder.Property(x => x.RequestType).HasMaxLength(20).IsRequired();
        _ = builder.Property(x => x.Regulation).HasMaxLength(10).IsRequired();
        _ = builder.Property(x => x.SubjectType).HasMaxLength(30).IsRequired();
        _ = builder.Property(x => x.SubjectId);
        _ = builder.Property(x => x.Status).HasMaxLength(40).IsRequired();
        _ = builder.Property(x => x.DeadlineAt);
        _ = builder.Property(x => x.DeadlineDays);
        _ = builder.Property(x => x.ExtendedUntil);
        _ = builder.Property(x => x.ExtensionReason);
        _ = builder.Property(x => x.LegalHolds).HasConversion(PrivacyJsonConversions.JsonElementConverter, PrivacyJsonConversions.JsonElementComparer);
        _ = builder.Property(x => x.ErasureSummary).HasConversion(PrivacyJsonConversions.JsonElementConverter, PrivacyJsonConversions.JsonElementComparer);
        _ = builder.Property(x => x.Notes);
        _ = builder.Property(x => x.RequesterReference).HasMaxLength(PrivacyDataSubjectRequest.ReferenceMaxLength);
        _ = builder.Property(x => x.HandledBy);
        _ = builder.Property(x => x.IdentityVerifiedAt);
        _ = builder.Property(x => x.IdentityVerifiedBy);
        _ = builder.Property(x => x.IdentityVerificationMethod).HasMaxLength(PrivacyDataSubjectRequest.MethodMaxLength);
        _ = builder.Property(x => x.InProgressAt);
        _ = builder.Property(x => x.RejectedAt);
        _ = builder.Property(x => x.RejectionReason);
        _ = builder.Property(x => x.CompletedAt);
        _ = builder.Property(x => x.ResponseSummary);
        _ = builder.Ignore(x => x.IsClosed);
        _ = builder.Ignore(x => x.EffectiveDeadline);
        _ = builder.HasIndex(x => new { x.TenantId, x.Status });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
