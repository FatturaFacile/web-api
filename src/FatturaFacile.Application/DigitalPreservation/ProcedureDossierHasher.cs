// <copyright file="ProcedureDossierHasher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DigitalPreservation;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Hashes the content of a procedure dossier so that a later change can be told from the approved text.</summary>
public static class ProcedureDossierHasher
{
    /// <summary>Computes the SHA-256 of the content of a dossier (the text and the date it applies from, not the version or the state).</summary>
    /// <param name="dossier">The dossier.</param>
    /// <returns>The hash, in lower case hexadecimal.</returns>
    public static string Compute(PreservationProcedureDossier dossier)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        var content = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["title"] = dossier.Title,
            ["organisation_description"] = dossier.OrganisationDescription,
            ["responsibilities"] = dossier.Responsibilities,
            ["process_description"] = dossier.ProcessDescription,
            ["technical_description"] = dossier.TechnicalDescription,
            ["security_measures"] = dossier.SecurityMeasures,
            ["periodic_check_policy"] = dossier.PeriodicCheckPolicy,
            ["valid_from"] = dossier.ValidFrom.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        };
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(PreservationJson.Write(content))));
    }
}
