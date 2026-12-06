// <copyright file="PreviewPayableBatchQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Previews a payment batch: the candidates, the credit notes, the items left out and the batch the criteria would produce.
/// Nothing is saved.
/// </summary>
/// <param name="Criteria">The body of the request.</param>
public sealed record PreviewPayableBatchQuery(PayableBatchCriteriaInput Criteria) : IQuery<PayableBatchPreviewDto>;
