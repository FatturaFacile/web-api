// <copyright file="ApproveSalesReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Authorises a requested return ("POST /api/v1/sales/returns/{id}/approve"); reserved to the sales managers.
/// </summary>
/// <param name="Id">The return identifier.</param>
public sealed record ApproveSalesReturnCommand(Guid Id) : ICommand<SalesReturnDto>, ITransactionalRequest;
