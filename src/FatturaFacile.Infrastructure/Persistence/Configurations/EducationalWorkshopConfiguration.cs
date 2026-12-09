// <copyright file="EducationalWorkshopConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="EducationalWorkshop"/> to the Laravel table "adv_educational_workshops".
/// </summary>
public sealed class EducationalWorkshopConfiguration : IEntityTypeConfiguration<EducationalWorkshop>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EducationalWorkshop> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adv_educational_workshops");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(EducationalWorkshop.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.DurationMinutes);
        _ = builder.Property(e => e.MaxParticipants);
        _ = builder.Property(e => e.PricePerStudent).HasPrecision(10, 2);
        _ = builder.Property(e => e.NameTranslations).HasSnakeCaseJsonConversion().IsRequired();
        _ = builder.Property(e => e.DescriptionTranslations).HasSnakeCaseJsonConversion().IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
