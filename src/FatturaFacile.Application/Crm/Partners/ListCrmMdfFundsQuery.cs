// <copyright file="ListCrmMdfFundsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Lists the funds, newest year first, or reads one.</summary>
/// <param name="Id">The fund to read.</param>
/// <param name="PartnerId">The partner filter.</param>
/// <param name="FiscalYear">The year filter.</param>
public sealed record ListCrmMdfFundsQuery(Guid? Id = null, Guid? PartnerId = null, int? FiscalYear = null) : IQuery<IReadOnlyList<CrmMdfFundDto>>;
