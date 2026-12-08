// <copyright file="GenerateSdiXmlCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// Builds the file of an invoice, validates it against the schema and keeps it on the invoice.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
public sealed record GenerateSdiXmlCommand(Guid InvoiceId) : ICommand<GeneratedSdiXmlDto>, ITransactionalRequest;
