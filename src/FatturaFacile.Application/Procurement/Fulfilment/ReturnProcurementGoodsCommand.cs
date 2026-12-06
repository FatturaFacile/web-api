// <copyright file="ReturnProcurementGoodsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Returns received goods of a purchase order to the supplier.
/// </summary>
/// <param name="Id">The order.</param>
/// <param name="Input">The return.</param>
public sealed record ReturnProcurementGoodsCommand(Guid Id, ReturnInput Input) : ICommand<PurchaseReturnDto>, ITransactionalRequest;
