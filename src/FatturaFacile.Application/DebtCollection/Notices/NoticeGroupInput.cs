// <copyright file="NoticeGroupInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>A group of the proposal that becomes one notice.</summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Level">The dunning level.</param>
/// <param name="ReceivableItemIds">The open items.</param>
public sealed record NoticeGroupInput(Guid CustomerId, string Currency, int Level, IReadOnlyList<Guid> ReceivableItemIds);
