// <copyright file="CompanyMemberConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CompanyMember"/> to "company_user"; a user has one live membership per company.</summary>
public sealed class CompanyMemberConfiguration : IEntityTypeConfiguration<CompanyMember>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CompanyMember> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("company_user");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(m => m.TenantId);
        _ = builder.Property(m => m.CompanyId).IsRequired();
        _ = builder.Property(m => m.UserId).IsRequired();
        _ = builder.Property(m => m.Role).HasMaxLength(30).IsRequired();
        _ = builder.Property(m => m.Permissions)
            .HasConversion(
                value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
                json => JsonSerializer.Deserialize<string[]>(json, JsonSerializerOptions.Default) ?? Array.Empty<string>(),
                new ValueComparer<IReadOnlyList<string>>(
                    (left, right) => left!.SequenceEqual(right!, StringComparer.Ordinal),
                    value => value.Aggregate(17, (hash, item) => HashCode.Combine(hash, StringComparer.Ordinal.GetHashCode(item))),
                    value => value.ToArray()));
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(m => m.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(m => m.CompanyId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(m => new { m.CompanyId, m.UserId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(m => m.UserId);
    }
}
