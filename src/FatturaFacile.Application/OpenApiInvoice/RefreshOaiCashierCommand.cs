// <copyright file="RefreshOaiCashierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Reads a cashier again from OpenAPI.com.</summary>
/// <param name="Id">The identifier.</param>
public sealed record RefreshOaiCashierCommand(Guid Id) : IRequest<OaiCashierDto>;
