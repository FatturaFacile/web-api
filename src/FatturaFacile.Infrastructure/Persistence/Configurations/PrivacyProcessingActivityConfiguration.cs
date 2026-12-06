// <copyright file="PrivacyProcessingActivityConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PrivacyProcessingActivity"/> to "privacy_processing_activities".
/// </summary>
public sealed class PrivacyProcessingActivityConfiguration : IEntityTypeConfiguration<PrivacyProcessingActivity>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrivacyProcessingActivity> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("privacy_processing_activities");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(x => x.TenantId);
        _ = builder.Property(x => x.Title).HasMaxLength(PrivacyProcessingActivity.TitleMaxLength).IsRequired();
        _ = builder.Property(x => x.Purpose).IsRequired();
        _ = builder.Property(x => x.LegalBasis).HasMaxLength(PrivacyProcessingActivity.LegalBasisMaxLength).IsRequired();
        _ = builder.Property(x => x.DataCategories).HasConversion(PrivacyJsonConversions.StringListConverter, PrivacyJsonConversions.StringListComparer).IsRequired();
        _ = builder.Property(x => x.SubjectCategories).HasConversion(PrivacyJsonConversions.StringListConverter, PrivacyJsonConversions.StringListComparer).IsRequired();
        _ = builder.Property(x => x.Recipients).HasConversion(PrivacyJsonConversions.OptionalStringListConverter, PrivacyJsonConversions.OptionalStringListComparer);
        _ = builder.Property(x => x.CrossBorderCountries).HasConversion(PrivacyJsonConversions.OptionalStringListConverter, PrivacyJsonConversions.OptionalStringListComparer);
        _ = builder.Property(x => x.TransferSafeguards).HasMaxLength(PrivacyProcessingActivity.ShortMaxLength);
        _ = builder.Property(x => x.RetentionPeriod).HasMaxLength(PrivacyProcessingActivity.RetentionMaxLength).IsRequired();
        _ = builder.Property(x => x.SecurityMeasures);
        _ = builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(x => x.Version);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
