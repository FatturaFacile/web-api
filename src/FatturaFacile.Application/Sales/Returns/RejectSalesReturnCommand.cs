// <copyright file="RejectSalesReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Refuses a requested return with the reason told to the customer ("POST /api/v1/sales/returns/{id}/reject"); reserved to
/// the sales managers.
/// </summary>
/// <param name="Id">The return identifier.</param>
/// <param name="Reason">The reason (required, at most 1000 characters).</param>
public sealed record RejectSalesReturnCommand(Guid Id, string? Reason) : ICommand<SalesReturnDto>, ITransactionalRequest;
