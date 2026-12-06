// <copyright file="ImportPaymentsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// Imports a camt.053 or camt.054 statement and books its credits on the open invoices
/// ("POST /api/v1/sales/payment-imports", Laravel "ImportPaymentsRequest").
/// </summary>
/// <param name="FileName">The name of the uploaded file (an ".xml" or ".txt" file).</param>
/// <param name="Content">The text of the file (at most 10 MB).</param>
public sealed record ImportPaymentsCommand(string? FileName, string? Content) : ICommand<PaymentImportDto>, ITransactionalRequest;
