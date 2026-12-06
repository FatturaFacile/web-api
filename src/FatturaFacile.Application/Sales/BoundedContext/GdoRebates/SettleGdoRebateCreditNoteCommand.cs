// <copyright file="SettleGdoRebateCreditNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.GdoRebates;

/// <summary>
/// Settles a GDO rebate agreement with a credit note ("POST /api/v1/sales-bounded-context/gdo-rebates/{id}/settle-credit-note").
/// </summary>
/// <param name="Id">The agreement.</param>
public sealed record SettleGdoRebateCreditNoteCommand(Guid Id) : ICommand<SbcGdoRebateAgreementDto>, ITransactionalRequest;
