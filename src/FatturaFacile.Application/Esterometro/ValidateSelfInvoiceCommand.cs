// <copyright file="ValidateSelfInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Builds and validates the file of a self-invoice and, when asked, posts the VAT registers (Laravel "validateAndBuildXml").</summary>
/// <param name="Id">The self-invoice.</param>
/// <param name="ReconcileVat">Whether to post the VAT registers.</param>
/// <param name="IncludeXml">Whether the answer carries the file.</param>
public sealed record ValidateSelfInvoiceCommand(Guid Id, bool ReconcileVat, bool IncludeXml) : ICommand<SelfInvoiceDto>, ITransactionalRequest;
