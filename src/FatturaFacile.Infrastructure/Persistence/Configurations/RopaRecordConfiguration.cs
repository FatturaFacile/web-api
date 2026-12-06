// <copyright file="RopaRecordConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RopaRecord"/> to "privacy_ropa_records".
/// </summary>
public sealed class RopaRecordConfiguration : IEntityTypeConfiguration<RopaRecord>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RopaRecord> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("privacy_ropa_records");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ActivityCode).HasMaxLength(RopaRecord.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.ActivityName).HasMaxLength(RopaRecord.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.Purpose).HasMaxLength(RopaRecord.PurposeMaxLength).IsRequired();
        _ = builder.Property(e => e.LegalBasis).HasMaxLength(40).IsRequired();
        _ = builder.Ignore(e => e.DataSubjectCategories);
        _ = builder.Property<List<string>>("_dataSubjectCategories")
            .HasColumnName("data_subject_categories")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.Ignore(e => e.PersonalDataCategories);
        _ = builder.Property<List<string>>("_personalDataCategories")
            .HasColumnName("personal_data_categories")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.Ignore(e => e.RecipientCategories);
        _ = builder.Property<List<string>>("_recipientCategories")
            .HasColumnName("recipient_categories")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.Ignore(e => e.CrossBorderTransfers);
        _ = builder.Property<List<RopaCrossBorderTransfer>>("_crossBorderTransfers")
            .HasColumnName("cross_border_transfers")
            .HasConversion(PrivacyGovernanceJsonConversions.TransfersConverter, PrivacyGovernanceJsonConversions.TransfersComparer);
        _ = builder.Property(e => e.HasCrossBorderTransfers);
        _ = builder.Ignore(e => e.TechnicalOrganizationalMeasures);
        _ = builder.Property<List<string>>("_technicalOrganizationalMeasures")
            .HasColumnName("technical_organizational_measures")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.Property(e => e.RetentionPeriodMonths).IsRequired();
        _ = builder.Property(e => e.RetentionLegalReference).HasMaxLength(RopaRecord.ReferenceMaxLength);
        _ = builder.Property(e => e.IsActive);

        _ = builder.HasIndex(e => new { e.TenantId, e.ActivityCode }).IsUnique().HasFilter("deleted_at IS NULL");

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
