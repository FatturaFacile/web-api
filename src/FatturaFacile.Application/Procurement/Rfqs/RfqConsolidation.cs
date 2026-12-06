// <copyright file="RfqConsolidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The RFQ lines built from requisition lines.
/// </summary>
/// <param name="Lines">The RFQ lines.</param>
/// <param name="ExtraLocks">The quantity to book on the requisition lines whose RFQ line merged several of them (a merged line has no single source line).</param>
public sealed record RfqConsolidation(IReadOnlyList<RfqLineInput> Lines, IReadOnlyDictionary<Guid, decimal> ExtraLocks);
