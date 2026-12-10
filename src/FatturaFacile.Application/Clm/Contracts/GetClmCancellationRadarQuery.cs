// <copyright file="GetClmCancellationRadarQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Draws the cancellation notice radar: the active and pending contracts whose notice deadline is within 30, 60 or 90 days or
/// has passed.
/// </summary>
/// <param name="AsOf">The day to draw the radar for, or null for today.</param>
/// <param name="LegalEntityId">The legal entity to keep, or null.</param>
public sealed record GetClmCancellationRadarQuery(DateOnly? AsOf, Guid? LegalEntityId) : IQuery<ClmRadarDto>;
