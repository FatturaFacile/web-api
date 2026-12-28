// <copyright file="PreviewRetailPromotionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Prices a ticket with the promotions running now, registering nothing.</summary>
/// <param name="PosTerminalId">The till whose price list applies.</param>
/// <param name="Items">The lines.</param>
public sealed record PreviewRetailPromotionsQuery(Guid? PosTerminalId, IReadOnlyList<RetailTicketItemInput>? Items) : IRequest<RetailTicketPreviewDto>;
