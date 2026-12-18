// <copyright file="DeleteGeofenceSiteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Deletes a geofence site; the punches already recorded keep their reference.</summary>
/// <param name="Id">The site.</param>
public sealed record DeleteGeofenceSiteCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
