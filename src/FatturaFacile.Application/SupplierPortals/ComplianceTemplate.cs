// <copyright file="ComplianceTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A standard document the buyer can require from a supplier.</summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Country">The country it applies to; none for every country.</param>
/// <param name="IsMandatory">Whether every supplier must provide it.</param>
/// <param name="RequiresExpiry">Whether it carries an expiry date.</param>
/// <param name="ValidityDays">How long it is usually valid.</param>
/// <param name="AlertThresholds">The days before the expiry at which a reminder is due.</param>
/// <param name="Criticality">BLOCKING or WARNING.</param>
/// <param name="LegalReference">The legal reference.</param>
/// <param name="IssuingAuthority">Who issues it.</param>
public sealed record ComplianceTemplate(string Code, string Name, string? Country, bool IsMandatory, bool RequiresExpiry, int? ValidityDays, IReadOnlyList<int> AlertThresholds, string Criticality, string LegalReference, string IssuingAuthority);
