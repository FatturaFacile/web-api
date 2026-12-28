// <copyright file="StatutoryPackageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The deposit package of a dossier; fields made stale by a later change of the dossier are empty.</summary>
public sealed record StatutoryPackageDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the dossier.</summary>
    public Guid DossierId { get; init; }

    /// <summary>Gets the XBRL instance that matches the dossier.</summary>
    [JsonPropertyName("generated_xbrl_instance_file_id")]
    public Guid? GeneratedXbrlInstanceFileId { get; init; }

    /// <summary>Gets the validation report.</summary>
    [JsonPropertyName("tebeni_validation_report")]
    public JsonNode? TebeniValidationReport { get; init; }

    /// <summary>Gets the outcome of the validation.</summary>
    public string? ValidationStatus { get; init; }

    /// <summary>Gets the management report.</summary>
    [JsonPropertyName("management_report_pdf_a_id")]
    public Guid? ManagementReportPdfAId { get; init; }

    /// <summary>Gets the minutes of the shareholders.</summary>
    [JsonPropertyName("shareholders_minutes_pdf_a_id")]
    public Guid? ShareholdersMinutesPdfAId { get; init; }

    /// <summary>Gets the minutes of the board.</summary>
    [JsonPropertyName("board_minutes_pdf_a_id")]
    public Guid? BoardMinutesPdfAId { get; init; }

    /// <summary>Gets the dossier document.</summary>
    [JsonPropertyName("dossier_pdf_a_id")]
    public Guid? DossierPdfAId { get; init; }

    /// <summary>Gets the stored ratios and crisis indicators.</summary>
    [JsonPropertyName("financial_ratios_crisi_impresa")]
    public JsonNode? FinancialRatiosCrisiImpresa { get; init; }

    /// <summary>Gets when the XBRL instance was exported.</summary>
    public DateTime? ExportedAt { get; init; }
}
