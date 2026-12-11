// <copyright file="PreviewAdvanceCreditNoteQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Settlement;

/// <summary>
/// Previews a credit note against an advance invoice: what it would take back and what the order would hold open afterwards.
/// </summary>
/// <param name="ChainId">The chain.</param>
/// <param name="LinkId">The link of the advance invoice.</param>
/// <param name="Credit">The credit note as sent.</param>
public sealed record PreviewAdvanceCreditNoteQuery(Guid ChainId, Guid LinkId, CreditNoteSpec Credit) : IQuery<CreditNotePreviewDto>;
