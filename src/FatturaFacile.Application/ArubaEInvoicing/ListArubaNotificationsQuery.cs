// <copyright file="ListArubaNotificationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Lists the notifications of the SDI of the company, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Direction">Shows only the notifications of the invoices of this direction: "in" or "out".</param>
/// <param name="Type">Shows only this type of notification.</param>
/// <param name="Search">Searches the file names and the SDI identifier.</param>
/// <param name="WithXml">Whether the notifications carry their XML.</param>
public sealed record ListArubaNotificationsQuery(GridRequest Grid, string? Direction, string? Type, string? Search, bool WithXml)
    : IRequest<GridResult<ArubaNotificationDto>>;
