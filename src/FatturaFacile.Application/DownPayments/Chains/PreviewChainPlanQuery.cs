// <copyright file="PreviewChainPlanQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Previews the installment plan the wizard would build for a source, with its cent-exact split over the VAT rates, without storing
/// anything.
/// </summary>
/// <param name="Plan">The source and the plan.</param>
public sealed record PreviewChainPlanQuery(ChainPlanSpec Plan) : IQuery<PlanPreviewDto>;
