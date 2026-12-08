// <copyright file="SwissVatOtherFlowsData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// The amounts reported directly in the "other flows" boxes of a return.
/// </summary>
/// <param name="Box900">Subsidies, tourist taxes and contributions.</param>
/// <param name="Box910">Other cash flows that are not a consideration.</param>
public sealed record SwissVatOtherFlowsData(decimal? Box900, decimal? Box910);
