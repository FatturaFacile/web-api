// <copyright file="PreviewRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Simulates a recharge without storing it.</summary>
/// <param name="Input">The period and scope.</param>
public sealed record PreviewRunQuery(RunInput Input) : IQuery<RunPreviewDto>;
