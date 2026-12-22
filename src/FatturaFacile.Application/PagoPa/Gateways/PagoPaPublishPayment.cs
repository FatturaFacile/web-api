// <copyright file="PagoPaPublishPayment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa.Gateways;

/// <summary>One payment option of a debt position: the position itself, or an installment of its plan.</summary>
/// <param name="Iuv">The unique payment identifier.</param>
/// <param name="NoticeNumber">The number of the payment notice.</param>
/// <param name="AmountCents">The amount, in cents.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Transfers">How the amount goes to the beneficiaries.</param>
public sealed record PagoPaPublishPayment(string Iuv, string NoticeNumber, long AmountCents, DateOnly DueDate, IReadOnlyList<PagoPaTransferLine> Transfers);
