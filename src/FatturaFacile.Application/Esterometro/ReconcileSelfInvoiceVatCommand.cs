// <copyright file="ReconcileSelfInvoiceVatCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Posts a validated self-invoice to the VAT registers and the ledger; a self-invoice that was posted is returned as it is.</summary>
/// <param name="Id">The self-invoice.</param>
/// <param name="IncludeXml">Whether the answer carries the file.</param>
public sealed record ReconcileSelfInvoiceVatCommand(Guid Id, bool IncludeXml) : ICommand<SelfInvoiceDto>, ITransactionalRequest;
