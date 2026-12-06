// <copyright file="PasswordHistoryEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of <see cref="PasswordHistoryEntry"/> (table "password_histories").
/// </summary>
public sealed class PasswordHistoryEntryConfiguration : IEntityTypeConfiguration<PasswordHistoryEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PasswordHistoryEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("password_histories");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(h => h.UserId).IsRequired();
        _ = builder.Property(h => h.PasswordHash).HasMaxLength(512).IsRequired();
        _ = builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(h => h.UserId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(h => h.UserId);
    }
}
