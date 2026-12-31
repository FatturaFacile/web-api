// <copyright file="ListDockBookingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to list dock bookings.</summary>
/// <param name="DateFrom">The date from.</param>
/// <param name="DateTo">The date to.</param>
/// <param name="Status">The status.</param>
/// <param name="LoadingDockId">The loading dock id.</param>
/// <param name="Search">The search.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListDockBookingsQuery(string? DateFrom, string? DateTo, string? Status, Guid? LoadingDockId, string? Search, int? Page, int? PerPage) : IQuery<GridPagedResult<DockAppointmentDto>>;
