// <copyright file="PartnerCheckInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Security check of a carrier or supplier.
/// </summary>
/// <param name="PartnerOrCarrierName">The partner.</param>
/// <param name="PartnerAeoStatus">Its AEO status.</param>
/// <param name="SecuritySealVerified">Whether the seal was verified.</param>
/// <param name="Findings">The findings.</param>
/// <param name="CorrectiveAction">The corrective action.</param>
public sealed record PartnerCheckInput(
    string? PartnerOrCarrierName,
    string? PartnerAeoStatus,
    bool? SecuritySealVerified,
    string? Findings,
    string? CorrectiveAction);
