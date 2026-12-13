// <copyright file="SddCandidate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>A receivable that a mandate can collect on a date.</summary>
/// <param name="Item">The receivable.</param>
/// <param name="Mandate">The mandate.</param>
/// <param name="Notice">The notice covering the debit, or else the latest notice of the receivable.</param>
/// <param name="NoticeValid">Whether the notice covers this very debit.</param>
public sealed record SddCandidate(ReceivableOpenItem Item, SddMandate Mandate, SddPreNotification? Notice, bool NoticeValid);
