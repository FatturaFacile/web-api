// <copyright file="UpdateWorkSiteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// Changes the sent fields of a work site (Laravel "MobileWorkforceController@updateWorkSite", "sometimes" rules).
/// </summary>
/// <param name="Id">The work site.</param>
/// <param name="Name">The new name.</param>
/// <param name="Latitude">The new latitude.</param>
/// <param name="Longitude">The new longitude.</param>
/// <param name="RadiusMeters">The new radius, in metres.</param>
/// <param name="IsActive">Whether the site is offered to the employees.</param>
public sealed record UpdateWorkSiteCommand(
    Guid Id,
    Optional<string?> Name,
    Optional<decimal?> Latitude,
    Optional<decimal?> Longitude,
    Optional<int?> RadiusMeters,
    Optional<bool?> IsActive) : ICommand<WorkSiteDto>, ITransactionalRequest;
