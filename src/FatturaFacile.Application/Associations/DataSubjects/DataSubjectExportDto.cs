// <copyright file="DataSubjectExportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>The data of a person in a structured, machine-readable form.</summary>
/// <param name="Person">The identity.</param>
/// <param name="Memberships">The memberships.</param>
/// <param name="Fees">The fees.</param>
/// <param name="Receipts">The receipts.</param>
/// <param name="Consents">The consents.</param>
public sealed record DataSubjectExportDto(
    ExportedPersonDto Person,
    IReadOnlyList<ExportedMembershipDto> Memberships,
    IReadOnlyList<ExportedFeeDto> Fees,
    IReadOnlyList<ExportedReceiptDto> Receipts,
    IReadOnlyList<ExportedConsentDto> Consents);
