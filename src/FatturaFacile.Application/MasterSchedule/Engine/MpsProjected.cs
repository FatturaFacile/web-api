// <copyright file="MpsProjected.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Engine;

/// <summary>The projection of one bucket.</summary>
/// <param name="Suggested">The suggested receipt.</param>
/// <param name="Receipt">The receipt counted in the balance.</param>
/// <param name="Confirmed">The confirmed receipt.</param>
/// <param name="Balance">The projected available balance.</param>
/// <param name="Atp">The available to promise, null outside the buckets that own supply.</param>
public sealed record MpsProjected(decimal Suggested, decimal Receipt, decimal? Confirmed, decimal Balance, decimal? Atp);
