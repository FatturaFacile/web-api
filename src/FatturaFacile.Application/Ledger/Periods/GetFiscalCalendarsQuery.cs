// <copyright file="GetFiscalCalendarsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Lists the templates and the fiscal calendars of the tenant.
/// </summary>
public sealed record GetFiscalCalendarsQuery : IQuery<IReadOnlyList<FiscalCalendarDto>>;
