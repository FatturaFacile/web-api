// <copyright file="IntrastatSourceBatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>The rows of the invoices of a period that are declared to INTRASTAT.</summary>
/// <param name="Documents">How many invoices with a partner in another member state the period has.</param>
/// <param name="Lines">The rows of those invoices.</param>
public sealed record IntrastatSourceBatch(int Documents, IReadOnlyList<IntrastatSourceLine> Lines);
