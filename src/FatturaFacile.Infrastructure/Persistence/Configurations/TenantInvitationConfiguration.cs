// <copyright file="TenantInvitationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of <see cref="TenantInvitation"/> (table "tenant_invitations").
/// </summary>
public sealed class TenantInvitationConfiguration : IEntityTypeConfiguration<TenantInvitation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TenantInvitation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tenant_invitations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.Email).HasMaxLength(255).IsRequired();
        _ = builder.Property(i => i.Role).HasMaxLength(50).IsRequired();
        _ = builder.Property(i => i.TokenHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(i => i.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(i => i.InvitedBy);
        _ = builder.Property(i => i.ExpiresAt);
        _ = builder.Property(i => i.AcceptedAt);
        _ = builder.Property(i => i.LastSentAt);
        _ = builder.Property(i => i.RevokedAt);
        _ = builder.Ignore(i => i.Modules);
        _ = builder.Property<List<string>>("_modules")
            .HasColumnName("modules")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => i.TokenHash).IsUnique();
        _ = builder.HasIndex(i => new { i.TenantId, i.Email });
    }
}
