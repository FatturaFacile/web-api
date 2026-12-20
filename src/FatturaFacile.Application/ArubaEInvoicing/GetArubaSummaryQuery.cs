// <copyright file="GetArubaSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Counts the invoices, the notifications and the pending requests of the company.</summary>
public sealed record GetArubaSummaryQuery : IRequest<ArubaSummaryDto>;
