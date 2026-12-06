// <copyright file="DispatchProcurementOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Transmits a purchase order to the supplier by PDF, e-mail, EDI or Peppol.
/// </summary>
/// <param name="Id">The order.</param>
/// <param name="Input">The channel and the recipient.</param>
public sealed record DispatchProcurementOrderCommand(Guid Id, DispatchOrderInput Input) : ICommand<PurchaseOrderDispatchDto>, ITransactionalRequest;
