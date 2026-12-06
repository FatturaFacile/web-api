// <copyright file="IdempotencyRecordConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IdempotencyRecord"/> to "idempotency_keys"; the pair (user, key) is unique, which makes a
/// concurrent retry fail its insert.
/// </summary>
public sealed class IdempotencyRecordConfiguration : IEntityTypeConfiguration<IdempotencyRecord>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<IdempotencyRecord> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("idempotency_keys");
        _ = builder.HasKey(r => r.Id);
        _ = builder.Property(r => r.Id).ValueGeneratedNever();
        _ = builder.Property(r => r.UserId).IsRequired();
        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.Key).HasColumnName("idempotency_key").HasMaxLength(255).IsRequired();
        _ = builder.Property(r => r.Method).HasMaxLength(10).IsRequired();
        _ = builder.Property(r => r.Path).HasMaxLength(2048).IsRequired();
        _ = builder.Property(r => r.RequestHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(r => r.ResponseStatus);
        _ = builder.Property(r => r.ResponseBody);
        _ = builder.Property(r => r.ExpiresAt);
        _ = builder.Ignore(r => r.ResponseHeaders);
        _ = builder.Ignore(r => r.IsInProgress);
        _ = builder.Property<Dictionary<string, string>>("_responseHeaders")
            .HasColumnName("response_headers")
            .HasConversion(JsonColumnConversions.StringDictionaryConverter, JsonColumnConversions.StringDictionaryComparer);

        _ = builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.UserId, r.Key }).IsUnique();
        _ = builder.HasIndex(r => r.ExpiresAt);
    }
}
