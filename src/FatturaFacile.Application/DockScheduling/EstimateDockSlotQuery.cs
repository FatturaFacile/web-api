// <copyright file="EstimateDockSlotQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.DockScheduling;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to estimate dock slot.</summary>
/// <param name="LoadingDockId">The loading dock id.</param>
/// <param name="PalletCount">The pallet count.</param>
/// <param name="ParcelCount">The parcel count.</param>
public sealed record EstimateDockSlotQuery(Guid? LoadingDockId, int? PalletCount, int? ParcelCount) : IQuery<SlotEstimate>;
