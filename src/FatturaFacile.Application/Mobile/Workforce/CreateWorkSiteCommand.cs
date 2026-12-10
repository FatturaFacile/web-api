// <copyright file="CreateWorkSiteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// Creates a work site (Laravel "MobileWorkforceController@storeWorkSite").
/// </summary>
/// <param name="Name">The name, 150 characters at most.</param>
/// <param name="Latitude">The latitude, from -90 to 90.</param>
/// <param name="Longitude">The longitude, from -180 to 180.</param>
/// <param name="RadiusMeters">The radius of the geofence, from 10 to 5000 metres; 150 when empty.</param>
/// <param name="IsActive">Whether the site is offered to the employees; active when empty.</param>
public sealed record CreateWorkSiteCommand(string? Name, decimal? Latitude, decimal? Longitude, int? RadiusMeters, bool? IsActive)
    : ICommand<WorkSiteDto>, ITransactionalRequest;
