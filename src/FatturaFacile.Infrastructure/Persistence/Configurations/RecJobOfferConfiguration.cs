// <copyright file="RecJobOfferConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="JobOffer"/> to the rec_job_offers table.</summary>
public sealed class RecJobOfferConfiguration : IEntityTypeConfiguration<JobOffer>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<JobOffer> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rec_job_offers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ApplicationId);
        _ = builder.Property(e => e.ProposedSalary).HasPrecision(14, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.StartDate);
        _ = builder.Property(e => e.EmploymentType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ContractType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.WeeklyHours).HasPrecision(5, 2);
        _ = builder.Property(e => e.ProbationMonths);
        _ = builder.Property(e => e.ValidUntil);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SignatureStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SignatureProvider).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SignatureExternalId).HasMaxLength(255);
        _ = builder.Property(e => e.RenderedBody);
        _ = builder.Property(e => e.Locale).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.SentAt);
        _ = builder.Property(e => e.SignedAt);
        _ = builder.Property(e => e.DeclinedAt);
        _ = builder.Property(e => e.DeclineNote);
        _ = builder.HasIndex(e => e.ApplicationId);
    }
}
