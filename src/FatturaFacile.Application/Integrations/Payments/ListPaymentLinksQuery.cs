// <copyright file="ListPaymentLinksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>The payment links of the tenant.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="InvoiceId">Only the links of this invoice.</param>
public sealed record ListPaymentLinksQuery(GridRequest Grid, Guid? InvoiceId) : IRequest<GridResult<PaymentLinkDto>>;
