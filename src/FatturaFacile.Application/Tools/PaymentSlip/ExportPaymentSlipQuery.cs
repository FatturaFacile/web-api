// <copyright file="ExportPaymentSlipQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Tools.PaymentSlip;

/// <summary>Prints a payment slip; nothing is stored.</summary>
/// <param name="Input">What was entered.</param>
public sealed record ExportPaymentSlipQuery(PaymentSlipInput Input) : IRequest<LedgerExportFile>;
