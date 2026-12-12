// <copyright file="PaymentFlowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>A payment file flow.</summary>
/// <param name="Flow">The key.</param>
/// <param name="PainVersion">The pain.001.001 version.</param>
/// <param name="Currencies">The currencies.</param>
/// <param name="RequiresCuc">Whether the CUC is needed.</param>
/// <param name="IsSepa">Whether it is a SEPA flow.</param>
public sealed record PaymentFlowDto(string Flow, string PainVersion, IReadOnlyList<string> Currencies, bool RequiresCuc, bool IsSepa);
