// <copyright file="ListSelfBillingAgreementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The agreements, newest first.</summary>
/// <param name="Status">The status.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="FiscalRegime">The fiscal regime.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListSelfBillingAgreementsQuery(string? Status, Guid? SupplierId, string? FiscalRegime, int? Page, int? PerPage) : IRequest<GridPagedResult<SelfBillingAgreementDto>>;
