// <copyright file="AssociationFundProjectConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>Maps <see cref="AssociationFundProject"/>.</summary>
public sealed class AssociationFundProjectConfiguration : IEntityTypeConfiguration<AssociationFundProject>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationFundProject> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_fund_projects");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        // Every movement touches the fund, so of two concurrent releases one is refused and the balance cannot go below zero.
        _ = builder.Property(e => e.UpdatedAt).IsConcurrencyToken();
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.FundType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(2000);
        _ = builder.Property(e => e.TargetAmount).HasPrecision(14, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
