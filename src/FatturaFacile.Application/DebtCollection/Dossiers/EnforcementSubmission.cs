// <copyright file="EnforcementSubmission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>A Betreibungsbegehren to hand to the enforcement office.</summary>
/// <param name="DossierId">The dossier.</param>
/// <param name="Number">The number of the dossier.</param>
/// <param name="Office">The competent enforcement office, if one was found.</param>
/// <param name="Locale">The language of the request.</param>
/// <param name="RequestPdf">The request form as a PDF.</param>
/// <param name="Bundle">The bundle with the request, the manifest and the notices, as a zip.</param>
public sealed record EnforcementSubmission(Guid DossierId, string Number, DossierOfficeSnapshot? Office, string Locale, ReadOnlyMemory<byte> RequestPdf, ReadOnlyMemory<byte> Bundle);
