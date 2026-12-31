// <copyright file="DeleteOaiCashierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Deletes a cashier at OpenAPI.com.</summary>
/// <param name="Id">The identifier.</param>
public sealed record DeleteOaiCashierCommand(Guid Id) : IRequest<bool>;
