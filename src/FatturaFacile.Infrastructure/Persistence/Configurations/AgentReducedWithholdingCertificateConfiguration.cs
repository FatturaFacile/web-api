// <copyright file="AgentReducedWithholdingCertificateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.WithholdingRecipients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AgentReducedWithholdingCertificate"/> to the fiscal_agent_reduced_withholding_certs table.</summary>
public sealed class AgentReducedWithholdingCertificateConfiguration : IEntityTypeConfiguration<AgentReducedWithholdingCertificate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AgentReducedWithholdingCertificate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fiscal_agent_reduced_withholding_certs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RecipientProfileId);
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.ReceivedOn);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.Property(e => e.PecMessageId).HasMaxLength(200);
        _ = builder.Property(e => e.PecArchiveReference).HasMaxLength(200);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.RecipientProfileId, e.FiscalYear });
        _ = builder.HasIndex(e => new { e.TenantId, e.ValidTo });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RecipientProfile>().WithMany().HasForeignKey(e => e.RecipientProfileId).OnDelete(DeleteBehavior.Cascade);
    }
}
