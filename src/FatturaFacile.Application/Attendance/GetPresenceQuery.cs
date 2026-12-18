// <copyright file="GetPresenceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Reads the live presence board of the personnel office.</summary>
/// <param name="State">The state filter: working, break or out.</param>
/// <param name="DepartmentId">The department filter.</param>
public sealed record GetPresenceQuery(string? State, Guid? DepartmentId) : IQuery<AttPresenceDto>;
