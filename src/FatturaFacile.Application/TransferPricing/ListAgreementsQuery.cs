// <copyright file="ListAgreementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Lists the intercompany agreements by contract code.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">Only this status.</param>
/// <param name="ServiceCategory">Only this service category.</param>
/// <param name="RecipientTenantId">Only this recipient.</param>
/// <param name="Search">A part of the contract code or title.</param>
public sealed record ListAgreementsQuery(GridRequest Grid, string? Status, string? ServiceCategory, Guid? RecipientTenantId, string? Search)
    : IQuery<GridResult<AgreementDto>>;
