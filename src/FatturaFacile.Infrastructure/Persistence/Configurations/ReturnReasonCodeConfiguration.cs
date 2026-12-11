// <copyright file="ReturnReasonCodeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Returns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ReturnReasonCode"/> to "returns_reason_codes".
/// </summary>
public sealed class ReturnReasonCodeConfiguration : IEntityTypeConfiguration<ReturnReasonCode>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReturnReasonCode> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("returns_reason_codes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.Code).HasMaxLength(ReturnReasonCode.CodeMaxLength).IsRequired();
        _ = builder.Property(r => r.Label).HasMaxLength(ReturnReasonCode.LabelMaxLength).IsRequired();
        _ = builder.Property(r => r.IsDefect);
        _ = builder.Property(r => r.IsActive);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.Code });
    }
}
