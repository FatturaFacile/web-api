// <copyright file="GetItalianTfrLedgerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Reads the severance pay (TFR) accrued month by month in a year, with its revaluation when the inflation index is given.</summary>
/// <param name="Year">The year.</param>
/// <param name="LegalEntityId">The legal entity, or null for the whole company.</param>
/// <param name="FoiPercent">The yearly increase of the ISTAT FOI index in percent, or null to leave the revaluation out.</param>
public sealed record GetItalianTfrLedgerQuery(int? Year, Guid? LegalEntityId, decimal? FoiPercent) : IQuery<ItalianTfrLedgerDto>;
