// <copyright file="ProposalOverrides.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// The choices made when a proposal is confirmed; values override those of the proposal.
/// </summary>
/// <param name="AuthorizationId">The authorization.</param>
/// <param name="VatRatePercent">The VAT rate.</param>
/// <param name="DutyRatePercent">The duty rate.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitOfMeasure">The unit; "PCE" when omitted.</param>
/// <param name="CountryOfOrigin">The country of origin.</param>
/// <param name="WmsLotId">The warehouse management lot.</param>
public sealed record ProposalOverrides(
    Guid? AuthorizationId,
    decimal? VatRatePercent,
    decimal? DutyRatePercent,
    Guid? ProductId,
    decimal? Quantity,
    string? UnitOfMeasure,
    string? CountryOfOrigin,
    Guid? WmsLotId);
