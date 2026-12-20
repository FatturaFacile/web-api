// <copyright file="DigitalPreservationAdminTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DigitalPreservation;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Reads and seeds the configuration, the dossiers and the documents of the digital preservation HTTP tests.</summary>
public static class DigitalPreservationAdminTestSupport
{
    /// <summary>The routes of the documents of the batches.</summary>
    public const string Items = DigitalPreservationTestSupport.Root + "/items";

    /// <summary>The route of the configuration.</summary>
    public const string Configuration = DigitalPreservationTestSupport.Root + "/configuration";

    /// <summary>The routes of the procedure dossiers.</summary>
    public const string Dossiers = DigitalPreservationTestSupport.Root + "/gebuev/dossiers";

    /// <summary>Reads the stored configurations of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The rows.</returns>
    public static Task<IReadOnlyList<PreservationConfiguration>> StoredConfigurationsAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<PreservationConfiguration>>(async db =>
            await db.Set<PreservationConfiguration>().IgnoreQueryFilters().Where(c => c.TenantId == tenantId).ToListAsync());
    }

    /// <summary>Reads the stored dossiers of a company, the oldest version first.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The rows.</returns>
    public static Task<IReadOnlyList<PreservationProcedureDossier>> StoredDossiersAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<PreservationProcedureDossier>>(async db =>
            await db.Set<PreservationProcedureDossier>().IgnoreQueryFilters().Where(d => d.TenantId == tenantId).OrderBy(d => d.Version).ToListAsync());
    }

    /// <summary>Seeds a dossier of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="version">The version.</param>
    /// <param name="status">The state.</param>
    /// <returns>The dossier.</returns>
    public static Task<Guid> SeedDossierAsync(this ApiFactory factory, Guid tenantId, int version, string status = PreservationDossierStatuses.Draft)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var dossier = new PreservationProcedureDossier
            {
                Version = version,
                Title = "Seeded",
                OrganisationDescription = "Organisation",
                Responsibilities = "Responsibilities",
                ProcessDescription = "Process",
                TechnicalDescription = "Technical",
                SecurityMeasures = "Security",
                PeriodicCheckPolicy = "Policy",
                ValidFrom = new DateOnly(2025, 1, 1),
                Status = status,
                ContentSha256 = new string('a', 64),
            };
            dossier.AssignTenant(tenantId);
            _ = db.Set<PreservationProcedureDossier>().Add(dossier);
            _ = await db.SaveChangesAsync();
            return dossier.Id;
        });
    }

    /// <summary>Gets a valid body of the configuration.</summary>
    /// <param name="provider">The conservator.</param>
    /// <returns>The body.</returns>
    public static IDictionary<string, object?> ConfigurationBody(string provider = "local") => new Dictionary<string, object?>(StringComparer.Ordinal)
    {
        ["jurisdiction"] = "both",
        ["provider"] = provider,
        ["credentials"] = new { api_key = "secret-value-123" },
        ["preservation_officer_name"] = "Mario Rossi",
        ["preservation_officer_tax_code"] = "RSSMRA80A01H501U",
        ["tsa_url"] = DocumentTrustSettingsTestSupport.PublicTsaUrl,
        ["tsa_credentials"] = new { user = "tsa-user", password = "tsa-secret-456" },
        ["auto_seal_frequency"] = "weekly",
        ["default_retention_years"] = 12,
        ["is_active"] = true,
    };

    /// <summary>Gets a valid body of a dossier.</summary>
    /// <param name="title">The title.</param>
    /// <returns>The body.</returns>
    public static object DossierBody(string title = "Preservation procedure") => new
    {
        title,
        organisation_description = "The organisation",
        responsibilities = "The responsibilities",
        process_description = "The process",
        technical_description = "The technical setup",
        security_measures = "The security measures",
        periodic_check_policy = "Every quarter",
        valid_from = "2026-01-01",
    };
}
