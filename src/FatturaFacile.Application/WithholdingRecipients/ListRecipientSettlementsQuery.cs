// <copyright file="ListRecipientSettlementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>The tax register of the posted compensations, latest payment first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="RecipientProfileId">Only this recipient.</param>
/// <param name="Regime">Only this regime.</param>
/// <param name="Jurisdiction">Only this jurisdiction.</param>
/// <param name="TaxYear">Only this tax year.</param>
/// <param name="AccrualMonth">Only this month, "yyyy-MM".</param>
public sealed record ListRecipientSettlementsQuery(GridRequest Grid, Guid? RecipientProfileId, string? Regime, string? Jurisdiction, int? TaxYear, string? AccrualMonth)
    : IRequest<GridResult<RecipientSettlementDto>>;
