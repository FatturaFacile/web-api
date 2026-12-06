// <copyright file="PrivacyDataBreachConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PrivacyDataBreach"/> to "privacy_data_breaches".
/// </summary>
public sealed class PrivacyDataBreachConfiguration : IEntityTypeConfiguration<PrivacyDataBreach>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrivacyDataBreach> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("privacy_data_breaches");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(x => x.TenantId);
        _ = builder.Property(x => x.Title).HasMaxLength(PrivacyDataBreach.TitleMaxLength).IsRequired();
        _ = builder.Property(x => x.Severity).HasMaxLength(20).IsRequired();
        _ = builder.Property(x => x.DiscoveredAt);
        _ = builder.Property(x => x.NotificationDeadlineAt);
        _ = builder.Property(x => x.FdpicNotifiedAt);
        _ = builder.Property(x => x.GdprAuthorityNotifiedAt);
        _ = builder.Property(x => x.SubjectsNotifiedAt);
        _ = builder.Property(x => x.AffectedRecordsCount);
        _ = builder.Property(x => x.AffectedSubjectsCount);
        _ = builder.Property(x => x.DataCategories).HasConversion(PrivacyJsonConversions.StringListConverter, PrivacyJsonConversions.StringListComparer).IsRequired();
        _ = builder.Property(x => x.Description);
        _ = builder.Property(x => x.LikelyConsequences);
        _ = builder.Property(x => x.MitigationMeasures);
        _ = builder.Property(x => x.RequiresAuthorityNotification);
        _ = builder.Property(x => x.RequiresSubjectNotification);
        _ = builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(x => x.ContainedAt);
        _ = builder.Property(x => x.ClosedAt);
        _ = builder.Property(x => x.DelayReason);
        _ = builder.Property(x => x.AuthorityNotRequiredReason);
        _ = builder.Property(x => x.ReportedBy);
        _ = builder.Ignore(x => x.AuthorityNotifiedAt);
        _ = builder.Ignore(x => x.AwaitsAuthorityNotification);
        _ = builder.HasIndex(x => new { x.TenantId, x.DiscoveredAt });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
