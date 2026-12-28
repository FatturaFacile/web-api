// <copyright file="SyncRetailSalesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Takes in a batch of sales a till made offline.</summary>
/// <param name="PosTerminalId">The till.</param>
/// <param name="Sales">The sales.</param>
public sealed record SyncRetailSalesCommand(Guid? PosTerminalId, IReadOnlyList<RetailSaleInput>? Sales) : IRequest<IReadOnlyList<RetailSyncOutcomeDto>>;
