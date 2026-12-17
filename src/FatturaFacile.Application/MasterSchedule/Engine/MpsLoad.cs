// <copyright file="MpsLoad.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Engine;

/// <summary>The load of a work centre in a bucket.</summary>
/// <param name="WorkCenterId">The work centre.</param>
/// <param name="BucketIndex">The bucket.</param>
/// <param name="AvailableHours">The available hours.</param>
/// <param name="RequiredHours">The required hours.</param>
/// <param name="LoadPct">The load percentage.</param>
/// <param name="Overloaded">Whether it is above capacity.</param>
public sealed record MpsLoad(Guid WorkCenterId, int BucketIndex, decimal AvailableHours, decimal RequiredHours, decimal LoadPct, bool Overloaded);
