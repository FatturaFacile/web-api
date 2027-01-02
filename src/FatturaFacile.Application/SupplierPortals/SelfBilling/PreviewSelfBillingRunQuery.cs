// <copyright file="PreviewSelfBillingRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The dry run: writes nothing and claims no source.</summary>
/// <param name="Input">The input.</param>
public sealed record PreviewSelfBillingRunQuery(SelfBillingRunInput Input) : IRequest<SelfBillingRunPreviewDto>;
