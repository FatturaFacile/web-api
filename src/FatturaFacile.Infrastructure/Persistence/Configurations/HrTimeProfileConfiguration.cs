// <copyright file="HrTimeProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TimeProfile"/>.</summary>
public sealed class HrTimeProfileConfiguration : IEntityTypeConfiguration<TimeProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TimeProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_time_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Mode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2);
        _ = builder.Property(e => e.Canton).HasMaxLength(2);
        _ = builder.Property(e => e.LegalMaxWeeklyHours);
        _ = builder.Property(e => e.WeeklyHours).HasPrecision(5, 2);
        _ = builder.Property(e => e.WorkDaysPerWeek);
        _ = builder.Property(e => e.AgreementDate);
        _ = builder.Property(e => e.AgreementValidFrom);
        _ = builder.Property(e => e.AgreementValidTo);
        _ = builder.Property(e => e.AgreementBasis).HasMaxLength(20);
        _ = builder.Property(e => e.AutonomyPercent);
        _ = builder.Property(e => e.CollectiveAgreementReference).HasMaxLength(120);
        _ = builder.Property(e => e.AnnualGrossSalaryProtected);
        _ = builder.Property(e => e.IsRegularNightWorker);
        _ = builder.Property(e => e.TimeBankCapMinutes);
        _ = builder.Property(e => e.TimeBankExpiryMonths);
        _ = builder.Property(e => e.HireDate);
        _ = builder.Property(e => e.TerminationDate);
        _ = builder.Property(e => e.GeolocationEnabled);
        _ = builder.Property(e => e.PrivacyNoticeAcknowledgedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
