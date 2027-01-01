// <copyright file="InvoiceExpiredConsignmentLotsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Invoices the lots of an agreement whose deadline passed.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
public sealed record InvoiceExpiredConsignmentLotsCommand(
    Guid AgreementId)
    : ICommand<int>, ITransactionalRequest;
