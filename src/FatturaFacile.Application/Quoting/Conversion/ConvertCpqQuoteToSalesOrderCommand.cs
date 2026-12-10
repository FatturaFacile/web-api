// <copyright file="ConvertCpqQuoteToSalesOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quoting.Conversion;

/// <summary>
/// Converts an accepted quote into a sales order; repeated, it returns the same order ("POST /api/v1/cpq/quotes/{id}/convert-to-order").
/// </summary>
/// <param name="Id">The accepted revision.</param>
public sealed record ConvertCpqQuoteToSalesOrderCommand(Guid Id) : ICommand<CpqOrderConversionDto>, ITransactionalRequest;
