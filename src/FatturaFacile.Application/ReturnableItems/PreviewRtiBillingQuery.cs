// <copyright file="PreviewRtiBillingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Calculates a run without posting it.</summary>
/// <param name="Input">The input.</param>
public sealed record PreviewRtiBillingQuery(RtiBillingRunInput Input) : IQuery<IReadOnlyList<RtiBillingPreviewDto>>;
