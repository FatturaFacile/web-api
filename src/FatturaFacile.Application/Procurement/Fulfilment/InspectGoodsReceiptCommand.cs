// <copyright file="InspectGoodsReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Records the quality inspection of a goods receipt that waits for it.
/// </summary>
/// <param name="Id">The receipt.</param>
/// <param name="Input">The outcome of the lines.</param>
public sealed record InspectGoodsReceiptCommand(Guid Id, InspectionInput Input) : ICommand<PurchaseReceiptDto>, ITransactionalRequest;
