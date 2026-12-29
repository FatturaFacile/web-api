// <copyright file="BillingBuild.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Strategies.Swiss;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>A checked invoice or quote.</summary>
/// <param name="Result">The answer to the client.</param>
/// <param name="Print">The content to print.</param>
/// <param name="Bill">The payment part, for an unpaid invoice without issues.</param>
/// <param name="BillInformation">The billing information of the payment part.</param>
public sealed record BillingBuild(BillingDto Result, BillingPrint Print, SwissQrBillRequest? Bill, string? BillInformation);
