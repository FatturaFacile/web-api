// <copyright file="PecReceiptInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>A PEC receipt to record.</summary>
/// <param name="Kind">The kind of receipt.</param>
/// <param name="MessageId">The Message-ID of the receipt.</param>
/// <param name="ReceivedAt">When it arrived, or <see langword="null"/> for now.</param>
/// <param name="Notes">The notes.</param>
public sealed record PecReceiptInput(string Kind, string? MessageId, DateTime? ReceivedAt, string? Notes);
