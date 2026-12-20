// <copyright file="PagoPaAppIoMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa.Gateways;

/// <summary>A message about a payment notice for the App IO.</summary>
/// <param name="FiscalCode">The fiscal code of the debtor.</param>
/// <param name="ServiceId">The service of the creditor.</param>
/// <param name="Subject">The subject.</param>
/// <param name="Markdown">The text, in Markdown.</param>
/// <param name="NoticeNumber">The number of the payment notice.</param>
/// <param name="AmountCents">The amount, in cents.</param>
/// <param name="DueDate">The due date.</param>
public sealed record PagoPaAppIoMessage(string FiscalCode, string ServiceId, string Subject, string Markdown, string NoticeNumber, long AmountCents, DateOnly DueDate);
