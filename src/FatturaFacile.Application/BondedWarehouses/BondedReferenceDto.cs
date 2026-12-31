// <copyright file="BondedReferenceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// The codes the screens build their selects from.
/// </summary>
/// <param name="RegimeTypes">Regimes.</param>
/// <param name="WarehouseSubtypes">Subtypes.</param>
/// <param name="AeoStatuses">AEO certifications.</param>
/// <param name="DeclarationTypes">Inbound declarations.</param>
/// <param name="CustomsStatuses">Lot statuses.</param>
/// <param name="DischargeTypes">Discharge types.</param>
/// <param name="AllocationMethods">Allocation methods.</param>
/// <param name="UsualHandlingOperations">Usual handlings.</param>
/// <param name="CguReferenceTypes">Ledger references.</param>
/// <param name="CguDirections">Ledger directions.</param>
/// <param name="VatMovementTypes">IVA warehouse movements.</param>
/// <param name="SdiDocumentTypes">SdI documents.</param>
/// <param name="AuditTypes">Audit types.</param>
/// <param name="DiscrepancyStatuses">Audit outcomes.</param>
/// <param name="Currencies">Currencies.</param>
public sealed record BondedReferenceDto(
    IReadOnlyList<string> RegimeTypes,
    IReadOnlyList<string> WarehouseSubtypes,
    IReadOnlyList<string> AeoStatuses,
    IReadOnlyList<string> DeclarationTypes,
    IReadOnlyList<string> CustomsStatuses,
    IReadOnlyList<string> DischargeTypes,
    IReadOnlyList<string> AllocationMethods,
    IReadOnlyList<string> UsualHandlingOperations,
    IReadOnlyList<string> CguReferenceTypes,
    IReadOnlyList<string> CguDirections,
    IReadOnlyList<string> VatMovementTypes,
    IReadOnlyList<string> SdiDocumentTypes,
    IReadOnlyList<string> AuditTypes,
    IReadOnlyList<string> DiscrepancyStatuses,
    IReadOnlyList<string> Currencies);
