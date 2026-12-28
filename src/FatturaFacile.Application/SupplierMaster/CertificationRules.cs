// <copyright file="CertificationRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The validity rules of the certificate vault (Laravel "CertificationService").</summary>
public static class CertificationRules
{
    private static readonly string[] Usable = ["valid", "expiring_soon", "pending_verification"];

    /// <summary>Gets the state of a certificate on a day.</summary>
    /// <param name="document">The document.</param>
    /// <param name="day">The day.</param>
    /// <returns>expired, pending_verification, expiring_soon or valid.</returns>
    public static string State(SupplierDocument document, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(document);
        var soon = document.ExpiresAt is { } expiry && expiry <= day.AddDays(SupplierMasterRules.ExpiringSoonDays);
        var current = soon ? "expiring_soon" : "valid";
        var unverified = string.Equals(document.VerificationStatus, "pending", StringComparison.Ordinal);
        var pending = unverified ? "pending_verification" : current;
        return document.IsExpired(day) ? "expired" : pending;
    }

    /// <summary>Gets the days left until the expiry of a certificate.</summary>
    /// <param name="expiresAt">The expiry day.</param>
    /// <param name="day">Today.</param>
    /// <returns>The days, negative once expired, or <see langword="null"/>.</returns>
    public static int? DaysLeft(DateOnly? expiresAt, DateOnly day) => expiresAt is { } expiry ? expiry.DayNumber - day.DayNumber : null;

    /// <summary>Gets the country whose certificates a supplier needs.</summary>
    /// <param name="profileCountry">The country of the master data.</param>
    /// <param name="vatNumber">The VAT number of the supplier.</param>
    /// <returns>CH or IT.</returns>
    public static string Country(string? profileCountry, string? vatNumber)
    {
        var fromVat = (vatNumber ?? string.Empty).StartsWith("CH", StringComparison.OrdinalIgnoreCase) ? "CH" : "IT";
        return string.IsNullOrEmpty(profileCountry) ? fromVat : profileCountry;
    }

    /// <summary>Builds the validity matrix: a row for each required type and each type held (the newest document).</summary>
    /// <param name="documents">The documents of the supplier.</param>
    /// <param name="country">The country.</param>
    /// <param name="day">Today.</param>
    /// <returns>The matrix.</returns>
    public static IReadOnlyList<CertificationMatrixRow> Matrix(IEnumerable<SupplierDocument> documents, string country, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(documents);
        var required = SupplierMasterRules.RequiredTypes(country);
        var held = documents
            .OrderByDescending(d => d.ExpiresAt is null)
            .ThenByDescending(d => d.ExpiresAt)
            .ThenByDescending(d => d.CreatedAt)
            .GroupBy(d => d.DocumentType, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        var rows = required.Where(t => !held.ContainsKey(t))
            .Select(t => new CertificationMatrixRow(t, Required: true, DocumentId: null, "missing", CertificateNumber: null, ExpiresAt: null, DaysLeft: null, IsBlocking: true, VerificationStatus: null))
            .ToList();
        rows.AddRange(held.Values.Select(d =>
        {
            var isRequired = required.Contains(d.DocumentType, StringComparer.Ordinal);
            return new CertificationMatrixRow(d.DocumentType, isRequired, d.Id, State(d, day), d.Reference, d.ExpiresAt, DaysLeft(d.ExpiresAt, day), d.IsBlocking || isRequired, d.VerificationStatus);
        }));
        return rows;
    }

    /// <summary>Gets the blocking certificate issues of a matrix.</summary>
    /// <param name="matrix">The matrix.</param>
    /// <returns>The issues.</returns>
    public static IReadOnlyList<ComplianceIssue> BlockingIssues(IEnumerable<CertificationMatrixRow> matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        return [.. matrix.Where(r => r.IsBlocking).Select(Issue).OfType<ComplianceIssue>()];
    }

    /// <summary>Gets the share of required and blocking certificates that are valid.</summary>
    /// <param name="matrix">The matrix.</param>
    /// <returns>The share from 0 to 100, or <see langword="null"/> when nothing is required.</returns>
    public static decimal? ValidityScore(IEnumerable<CertificationMatrixRow> matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        var rows = matrix.Where(r => r.IsBlocking || r.Required).ToList();
        if (rows.Count == 0)
        {
            return null;
        }

        var valid = rows.Count(r => Usable.Contains(r.State, StringComparer.Ordinal) && !string.Equals(r.VerificationStatus, "rejected", StringComparison.Ordinal));
        return Math.Round(valid * 100m / rows.Count, 2, MidpointRounding.AwayFromZero);
    }

    private static ComplianceIssue? Issue(CertificationMatrixRow row) => row.State switch
    {
        "missing" => new("certification_missing", row.DocumentType),
        "expired" => new("certification_expired", row.DocumentType),
        _ when string.Equals(row.VerificationStatus, "rejected", StringComparison.Ordinal) => new("certification_rejected", row.DocumentType),
        _ => null,
    };
}
