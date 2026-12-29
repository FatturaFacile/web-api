// <copyright file="CertificateFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Certificates;

/// <summary>The values of a certificate, as submitted.</summary>
/// <param name="Kind">non_competitive or competitive.</param>
/// <param name="DisciplineId">The discipline.</param>
/// <param name="IssuedOn">The day of issue (yyyy-MM-dd).</param>
/// <param name="ExpiresOn">The last day (yyyy-MM-dd).</param>
/// <param name="Physician">The physician.</param>
/// <param name="Notes">The notes.</param>
public sealed record CertificateFields(string? Kind, string? DisciplineId, string? IssuedOn, string? ExpiresOn, string? Physician, string? Notes);
