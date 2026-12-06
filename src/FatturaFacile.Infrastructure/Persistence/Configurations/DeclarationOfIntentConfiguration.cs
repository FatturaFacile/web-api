// <copyright file="DeclarationOfIntentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DeclarationOfIntent"/> to "declarations_of_intent". The contact is restricted on delete (the declaration is a
/// fiscal record), the tenant cascades.
/// </summary>
public sealed class DeclarationOfIntentConfiguration : IEntityTypeConfiguration<DeclarationOfIntent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DeclarationOfIntent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("declarations_of_intent");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(d => d.TenantId);
        _ = builder.Property(d => d.ContactId);
        _ = builder.Property(d => d.Direction).HasMaxLength(20).IsRequired();
        _ = builder.Property(d => d.ProtocolNumber).HasMaxLength(DeclarationOfIntent.ProtocolMaxLength).IsRequired();
        _ = builder.Property(d => d.ReceiptDate);
        _ = builder.Property(d => d.Year);
        _ = builder.Property(d => d.PlafondAmount).HasPrecision(18, 2);
        _ = builder.Property(d => d.ConsumedAmount).HasPrecision(18, 2);
        _ = builder.Property(d => d.ValidFrom);
        _ = builder.Property(d => d.ValidTo);
        _ = builder.Property(d => d.Notes);
        _ = builder.Property(d => d.RevokedAt);
        _ = builder.Property(d => d.RevocationReason).HasMaxLength(255);
        _ = builder.Ignore(d => d.ResidualAmount);
        _ = builder.Ignore(d => d.IsRevoked);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(d => d.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(d => d.ContactId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(d => new { d.TenantId, d.Direction, d.ProtocolNumber });
        _ = builder.HasIndex(d => new { d.TenantId, d.Year, d.Direction });
        _ = builder.HasIndex(d => d.ContactId);
    }
}
