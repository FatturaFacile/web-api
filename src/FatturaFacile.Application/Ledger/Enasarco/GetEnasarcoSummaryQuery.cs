// <copyright file="GetEnasarcoSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// Gets the ENASARCO summary of a year, or of one quarter of it (Laravel "EnasarcoController@summary").
/// </summary>
/// <param name="Year">The year.</param>
/// <param name="Quarter">The quarter (1 to 4), if the summary is limited to one.</param>
public sealed record GetEnasarcoSummaryQuery(int? Year, int? Quarter) : IQuery<EnasarcoSummaryDto>;
