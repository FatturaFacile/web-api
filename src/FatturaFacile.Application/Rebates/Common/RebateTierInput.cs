// <copyright file="RebateTierInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// A step of the rebate scale as sent by the client.
/// </summary>
/// <param name="ThresholdAmount">The cumulative volume from which the tier applies.</param>
/// <param name="RatePercent">The rate in percent.</param>
/// <param name="FlatAmount">The flat amount earned on reaching the tier.</param>
public sealed record RebateTierInput(Optional<decimal?> ThresholdAmount, Optional<decimal?> RatePercent, Optional<decimal?> FlatAmount);
