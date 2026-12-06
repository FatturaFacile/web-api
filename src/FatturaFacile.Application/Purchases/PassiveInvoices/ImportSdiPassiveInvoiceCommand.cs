// <copyright file="ImportSdiPassiveInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Imports a FatturaPA file through the deprecated alias of the receive endpoint ("POST
/// /api/v1/purchases/passive-invoices/import-sdi", the "xml_file" field): it runs the same import and answers a summary.
/// </summary>
/// <param name="FileName">The name of the uploaded file.</param>
/// <param name="Content">The content of the uploaded file, or <see langword="null"/> when no file was sent.</param>
public sealed record ImportSdiPassiveInvoiceCommand(string? FileName, string? Content) : ICommand<ImportSdiResult>, ITransactionalRequest;
