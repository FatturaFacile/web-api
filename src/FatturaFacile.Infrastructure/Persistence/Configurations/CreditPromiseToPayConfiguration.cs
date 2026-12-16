// <copyright file="CreditPromiseToPayConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CreditPromiseToPay"/> to the Laravel table "credit_promises_to_pay".</summary>
public sealed class CreditPromiseToPayConfiguration : IEntityTypeConfiguration<CreditPromiseToPay>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CreditPromiseToPay> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("credit_promises_to_pay");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CaseId);
        _ = builder.Property(e => e.PromisedAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.PromisedOn);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PaidAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.ResolvedOn);
        _ = builder.Property(e => e.RecordedBy);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.PromisedOn });
        _ = builder.HasIndex(e => e.CaseId);
    }
}
