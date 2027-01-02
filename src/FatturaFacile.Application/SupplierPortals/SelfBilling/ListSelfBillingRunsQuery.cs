// <copyright file="ListSelfBillingRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The runs, newest first.</summary>
/// <param name="Status">The status.</param>
/// <param name="AgreementId">The agreement id.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListSelfBillingRunsQuery(string? Status, Guid? AgreementId, Guid? SupplierId, int? Page, int? PerPage) : IRequest<GridPagedResult<SelfBillingRunDto>>;
