// <copyright file="CreditLimitConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CreditLimit"/> to "customer_credit_limits". The tenant and the customer cascade on delete, as in Laravel.
/// </summary>
public sealed class CreditLimitConfiguration : IEntityTypeConfiguration<CreditLimit>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CreditLimit> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customer_credit_limits");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.GrantedLimit).HasPrecision(18, 2);
        _ = builder.Property(e => e.InsuredLimit).HasPrecision(18, 2);
        _ = builder.Property(e => e.InsurerName).HasMaxLength(CreditLimit.InsurerNameMaxLength);
        _ = builder.Property(e => e.PolicyNumber).HasMaxLength(CreditLimit.PolicyNumberMaxLength);
        _ = builder.Property(e => e.CoveragePercentage).HasPrecision(5, 2);
        _ = builder.Property(e => e.MaxOverdueDays);
        _ = builder.Property(e => e.OverdueToleranceAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ReactionPolicy).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.Notes);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.ValidFrom });
    }
}
