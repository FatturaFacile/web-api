// <copyright file="CustomerCreditOverrideConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CustomerCreditOverride"/> to "customer_credit_overrides". The tenant and the customer cascade on delete, as in Laravel.
/// </summary>
public sealed class CustomerCreditOverrideConfiguration : IEntityTypeConfiguration<CustomerCreditOverride>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomerCreditOverride> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customer_credit_overrides");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId).IsRequired();
        _ = builder.Property(e => e.Scope).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Reason).IsRequired();
        _ = builder.Property(e => e.AuthorizedBy);
        _ = builder.Property(e => e.ExpiresAt);
        _ = builder.Property(e => e.RevokedAt);
        _ = builder.Property(e => e.RevokedBy);
        _ = builder.Property(e => e.RevokeReason);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId });
    }
}
