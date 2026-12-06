// <copyright file="ReceivePassiveInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Receives a FatturaPA file from SDI and registers its documents ("POST
/// /api/v1/purchases/passive-invoices/receive-xml", the "file" field).
/// </summary>
/// <param name="FileName">The name of the uploaded file.</param>
/// <param name="Content">The content of the uploaded file, or <see langword="null"/> when no file was sent.</param>
public sealed record ReceivePassiveInvoiceCommand(string? FileName, string? Content) : ICommand<IReadOnlyList<ReceivedPassiveInvoiceDto>>, ITransactionalRequest;
