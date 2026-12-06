// <copyright file="InvoiceMatchResolutionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the resolutions of a blocked invoice to "invoice_match_resolutions".
/// </summary>
public sealed class InvoiceMatchResolutionConfiguration : IEntityTypeConfiguration<InvoiceMatchResolution>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InvoiceMatchResolution> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("invoice_match_resolutions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.RunId).IsRequired();
        _ = builder.Property(r => r.PassiveInvoiceId).IsRequired();
        _ = builder.Property(r => r.Action).HasMaxLength(30).IsRequired();
        _ = builder.Property(r => r.FromStatus).HasMaxLength(30);
        _ = builder.Property(r => r.ToStatus).HasMaxLength(30);
        _ = builder.Property(r => r.Reason);
        _ = builder.Property(r => r.ActorId);
        _ = builder.Property(r => r.Context);
        _ = builder.Property(r => r.ResolvedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<InvoiceMatchingRun>().WithMany().HasForeignKey(r => r.RunId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => r.RunId);
        _ = builder.HasIndex(r => r.PassiveInvoiceId);
    }
}
