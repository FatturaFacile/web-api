// <copyright file="CustomerStatementDispatchConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CustomerStatementDispatch"/> to "customer_statement_dispatches". The tenant and the customer cascade on delete, as in Laravel.
/// </summary>
public sealed class CustomerStatementDispatchConfiguration : IEntityTypeConfiguration<CustomerStatementDispatch>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomerStatementDispatch> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customer_statement_dispatches");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId).IsRequired();
        _ = builder.Property(e => e.PeriodFrom);
        _ = builder.Property(e => e.PeriodTo);
        _ = builder.Property(e => e.Recipient).IsRequired();
        _ = builder.Property(e => e.Locale).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Error);
        _ = builder.Property(e => e.RequestedBy);
        _ = builder.Property(e => e.SentAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.Cascade);
    }
}
