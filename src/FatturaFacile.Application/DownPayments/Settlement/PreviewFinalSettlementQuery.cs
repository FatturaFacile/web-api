// <copyright file="PreviewFinalSettlementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Settlement;

/// <summary>
/// Previews what the final settlement invoice of a chain will state, with the references of the XML and the closing entry of the
/// customer advances.
/// </summary>
/// <param name="ChainId">The chain.</param>
public sealed record PreviewFinalSettlementQuery(Guid ChainId) : IQuery<FinalSettlementPreviewDto>;
