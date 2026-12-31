// <copyright file="DischargeMrnLotsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Discharges bonded stock, or only simulates the discharge.
/// </summary>
/// <param name="Simulate">Whether nothing is written.</param>
/// <param name="AuthorizationId">The authorization.</param>
/// <param name="DischargeType">The discharge type.</param>
/// <param name="AllocationMethod">The allocation method.</param>
/// <param name="DischargeDate">The date.</param>
/// <param name="ProductId">The product of a FIFO discharge.</param>
/// <param name="Quantity">The quantity of a FIFO discharge.</param>
/// <param name="Allocations">The lots of a specific MRN discharge.</param>
/// <param name="DischargeMrnNumber">The MRN of the discharge declaration.</param>
/// <param name="UsualHandlingCode">The usual handling operation.</param>
/// <param name="UsualHandlingNotes">The usual handling notes.</param>
/// <param name="CustomsProspectusDocumentId">The documenting customs declaration.</param>
public sealed record DischargeMrnLotsCommand(
    bool Simulate,
    Guid? AuthorizationId,
    string? DischargeType,
    string? AllocationMethod,
    DateOnly? DischargeDate,
    Guid? ProductId,
    decimal? Quantity,
    IReadOnlyList<DischargeAllocationInput>? Allocations,
    string? DischargeMrnNumber,
    string? UsualHandlingCode,
    string? UsualHandlingNotes,
    Guid? CustomsProspectusDocumentId) : ICommand<DischargeResultDto>;
