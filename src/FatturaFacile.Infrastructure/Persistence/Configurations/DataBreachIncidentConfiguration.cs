// <copyright file="DataBreachIncidentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DataBreachIncident"/> to "privacy_data_breach_incidents".
/// </summary>
public sealed class DataBreachIncidentConfiguration : IEntityTypeConfiguration<DataBreachIncident>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DataBreachIncident> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("privacy_data_breach_incidents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.IncidentCode).HasMaxLength(DataBreachIncident.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(DataBreachIncident.TitleMaxLength).IsRequired();
        _ = builder.Property(e => e.Description);
        _ = builder.Property(e => e.DetectedAt).IsRequired();
        _ = builder.Property(e => e.NotificationDeadline72h).IsRequired();
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Severity).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.RiskToRightsAndFreedoms).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.AffectedSubjectsCount).HasDefaultValue(0);
        _ = builder.Ignore(e => e.AffectedDataCategories);
        _ = builder.Property<List<string>>("_affectedDataCategories")
            .HasColumnName("affected_data_categories")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.Property(e => e.ContainmentMeasures);
        _ = builder.Property(e => e.RemediationPlan);
        _ = builder.Property(e => e.AuthorityNotifiedAt);
        _ = builder.Property(e => e.AuthorityReferenceNumber).HasMaxLength(DataBreachIncident.ReferenceMaxLength);
        _ = builder.Property(e => e.SubjectsNotifiedAt);
        _ = builder.Property(e => e.Status).HasMaxLength(40).IsRequired();

        _ = builder.HasIndex(e => new { e.TenantId, e.IncidentCode }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.DetectedAt });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
