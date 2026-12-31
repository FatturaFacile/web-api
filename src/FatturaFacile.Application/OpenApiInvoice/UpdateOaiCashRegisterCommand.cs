// <copyright file="UpdateOaiCashRegisterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Renames a cash register of an Italian store.</summary>
/// <param name="Id">The configuration.</param>
/// <param name="StoreId">The store at OpenAPI.com.</param>
/// <param name="CashRegisterId">The cash register at OpenAPI.com.</param>
/// <param name="Label">The new label.</param>
public sealed record UpdateOaiCashRegisterCommand(Guid Id, string StoreId, string CashRegisterId, string? Label) : IRequest<OaiConfigurationDto>;
