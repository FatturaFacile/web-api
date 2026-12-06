// <copyright file="CreditSalesReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Credits a received return with one credit note on the original invoice ("POST /api/v1/sales/returns/{id}/credit-note").
/// </summary>
/// <param name="Id">The return identifier.</param>
public sealed record CreditSalesReturnCommand(Guid Id) : ICommand<SalesReturnDto>, ITransactionalRequest;
