// <copyright file="ListCreditLinesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.CreditLines;

/// <summary>Lists the credit lines, by facility.</summary>
/// <param name="Grid">The paging and column filters.</param>
/// <param name="BankAccountId">The bank account to keep.</param>
/// <param name="FacilityType">The facility to keep.</param>
/// <param name="Active">Whether to keep the active or the inactive lines.</param>
public sealed record ListCreditLinesQuery(GridRequest Grid, string? BankAccountId, string? FacilityType, string? Active) : IQuery<GridResult<CreditLineDto>>;
