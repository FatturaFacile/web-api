// <copyright file="SafetyDataSheetVersionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SafetyDataSheetVersion"/> to "safety_data_sheet_versions"; the hazard classes are kept as a JSON array.
/// </summary>
public sealed class SafetyDataSheetVersionConfiguration : IEntityTypeConfiguration<SafetyDataSheetVersion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SafetyDataSheetVersion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("safety_data_sheet_versions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(v => v.TenantId);
        _ = builder.Property(v => v.SafetyDataSheetId).IsRequired();
        _ = builder.Property(v => v.VersionNumber);
        _ = builder.Property(v => v.RevisionDate);
        _ = builder.Property(v => v.HazardClasses)
            .HasConversion(
                classes => JsonSerializer.Serialize(classes, (JsonSerializerOptions?)null),
                text => ReadClasses(text),
                new ValueComparer<IReadOnlyList<string>>(
                    (left, right) => left!.SequenceEqual(right!),
                    classes => classes.Aggregate(0, (hash, item) => HashCode.Combine(hash, item)),
                    classes => classes.ToList()))
            .IsRequired();
        _ = builder.Property(v => v.SignalWord).HasMaxLength(SafetyDataSheetVersion.SignalWordMaxLength);
        _ = builder.Property(v => v.Notes).HasMaxLength(SafetyDataSheetVersion.NotesMaxLength);
        _ = builder.Property(v => v.StoragePath).HasMaxLength(500).IsRequired();
        _ = builder.Property(v => v.OriginalName).HasMaxLength(255).IsRequired();
        _ = builder.Property(v => v.MimeType).HasMaxLength(150).IsRequired();
        _ = builder.Property(v => v.Size);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(v => v.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SafetyDataSheet>().WithMany().HasForeignKey(v => v.SafetyDataSheetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(v => new { v.SafetyDataSheetId, v.VersionNumber });
    }

    private static List<string> ReadClasses(string text) =>
        JsonSerializer.Deserialize<List<string>>(text) ?? [];
}
