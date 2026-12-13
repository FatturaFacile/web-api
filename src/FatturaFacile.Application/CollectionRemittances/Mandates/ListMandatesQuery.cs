// <copyright file="ListMandatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Lists the mandates, newest first.</summary>
/// <param name="Grid">The paging and column filters.</param>
/// <param name="Search">A part of the reference, the debtor name or the IBAN.</param>
/// <param name="SchemeType">The scheme to keep.</param>
/// <param name="Status">The status to keep.</param>
/// <param name="CustomerId">The customer to keep.</param>
/// <param name="SequenceType">The sequence type to keep.</param>
public sealed record ListMandatesQuery(GridRequest Grid, string? Search, string? SchemeType, string? Status, string? CustomerId, string? SequenceType)
    : IQuery<GridResult<MandateDto>>;
