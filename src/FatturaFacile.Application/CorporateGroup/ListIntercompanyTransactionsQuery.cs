// <copyright file="ListIntercompanyTransactionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Lists the intercompany operations of the companies the user reaches.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListIntercompanyTransactionsQuery(GridRequest Grid) : IQuery<GridResult<IntercompanyTransactionDto>>;
