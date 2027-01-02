// <copyright file="PreviewCrmQuoteConfigurationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Computes the price of a quote without saving it.</summary>
/// <param name="Input">What is priced.</param>
public sealed record PreviewCrmQuoteConfigurationQuery(CrmQuoteInput Input) : IQuery<CrmQuotePreviewDto>;
