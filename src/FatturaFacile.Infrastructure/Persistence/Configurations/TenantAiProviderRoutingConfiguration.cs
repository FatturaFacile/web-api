// <copyright file="TenantAiProviderRoutingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiOrchestrator;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="TenantAiProviderRouting"/> to the Laravel table "tenant_ai_provider_routings".
/// </summary>
public sealed class TenantAiProviderRoutingConfiguration : IEntityTypeConfiguration<TenantAiProviderRouting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TenantAiProviderRouting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tenant_ai_provider_routings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TaskCapability).HasMaxLength(TaskCapabilities.MaxLength).IsRequired();
        _ = builder.Property(e => e.PrimaryProvider).HasMaxLength(OrchestratorProviders.MaxLength).IsRequired();
        _ = builder.Property(e => e.ModelIdentifier).HasMaxLength(TenantAiProviderRouting.ModelMaxLength).IsRequired();
        _ = builder.Property(e => e.EndpointBaseUrl).HasMaxLength(TenantAiProviderRouting.EndpointMaxLength);
        _ = builder.Property(e => e.EncryptedApiKey);
        _ = builder.Property(e => e.FallbackProvider).HasMaxLength(OrchestratorProviders.MaxLength);
        _ = builder.Property(e => e.FallbackModelIdentifier).HasMaxLength(TenantAiProviderRouting.ModelMaxLength);
        _ = builder.Property(e => e.FallbackEndpointBaseUrl).HasMaxLength(TenantAiProviderRouting.EndpointMaxLength);
        _ = builder.Property(e => e.FallbackEncryptedApiKey);
        _ = builder.Property(e => e.DataResidencyMode).HasMaxLength(DataResidencyModes.MaxLength).IsRequired();
        _ = builder.Property(e => e.EnablePiiScrubbingBeforeCloudCall);
        _ = builder.Property(e => e.MonthlyTokenBudgetCapAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.BudgetCurrency).HasMaxLength(BudgetCurrencies.Length).IsRequired();
        _ = builder.Property(e => e.DegradeToLocalOnBudgetExceeded);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Ignore(e => e.HasApiKey);
        _ = builder.Ignore(e => e.HasFallbackApiKey);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.TaskCapability }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
