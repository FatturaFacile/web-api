// <copyright file="MpsBucketInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Engine;

/// <summary>The input of the projection of one bucket.</summary>
/// <param name="NetDemand">The net demand.</param>
/// <param name="FirmOrders">The confirmed orders.</param>
/// <param name="Frozen">Whether the confirmed receipt is kept.</param>
/// <param name="Confirmed">The confirmed receipt.</param>
/// <param name="ConfirmedIsManual">Whether the receipt was typed.</param>
public sealed record MpsBucketInput(decimal NetDemand, decimal FirmOrders, bool Frozen, decimal? Confirmed, bool ConfirmedIsManual);
