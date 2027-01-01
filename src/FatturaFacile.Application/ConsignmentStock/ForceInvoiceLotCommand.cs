// <copyright file="ForceInvoiceLotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Invoices at once what is open on a lot.
/// </summary>
/// <param name="LotId">The lot.</param>
public sealed record ForceInvoiceLotCommand(
    Guid LotId)
    : ICommand<ConsignmentForceInvoiceResultDto>, ITransactionalRequest;
