// <copyright file="GetArubaFinancialCommunicationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Shows a financial communication.</summary>
/// <param name="Id">The communication.</param>
public sealed record GetArubaFinancialCommunicationQuery(Guid Id) : IRequest<ArubaFinancialCommunicationDto>;
