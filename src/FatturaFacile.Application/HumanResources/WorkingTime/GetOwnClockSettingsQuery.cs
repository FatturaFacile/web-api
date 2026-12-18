// <copyright file="GetOwnClockSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Reads the geolocation and privacy state of the own clock.</summary>
public sealed record GetOwnClockSettingsQuery : IRequest<ClockSettingsDto>;
