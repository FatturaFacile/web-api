// <copyright file="RunCharge.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>What a run owes under one agreement.</summary>
/// <param name="Agreement">The agreement.</param>
/// <param name="Figures">The figures.</param>
/// <param name="Party">The intercompany party link.</param>
public sealed record RunCharge(TransferPricingAgreement Agreement, RunFigures Figures, IntercompanyPartyLink Party);
