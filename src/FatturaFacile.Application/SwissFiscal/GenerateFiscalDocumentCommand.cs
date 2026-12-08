// <copyright file="GenerateFiscalDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Builds the fiscal document of an existing invoice with the strategy of a country. Nothing is stored.
/// </summary>
/// <param name="Country">The country; only "IT" has a strategy.</param>
/// <param name="InvoiceId">The invoice.</param>
public sealed record GenerateFiscalDocumentCommand(string? Country, Guid? InvoiceId) : IRequest<FiscalDocumentFile>;
