// <copyright file="RfqLineAward.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// One allocation of a split award: the bid line that wins an RFQ line.
/// </summary>
/// <param name="RfqLineId">The RFQ line.</param>
/// <param name="SupplierBidLineId">The winning bid line.</param>
public sealed record RfqLineAward(Guid RfqLineId, Guid SupplierBidLineId);
