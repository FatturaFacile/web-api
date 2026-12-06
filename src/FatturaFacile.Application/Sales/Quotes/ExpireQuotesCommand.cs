// <copyright file="ExpireQuotesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Moves the open quotes of the active tenant past their validity date to expired ("POST
/// /api/v1/sales/quotes/expire").
/// </summary>
public sealed record ExpireQuotesCommand : ICommand<ExpireQuotesResult>, ITransactionalRequest;
