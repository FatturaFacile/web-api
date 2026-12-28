// <copyright file="GetIntercompanySettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads the settings of a group.
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record GetIntercompanySettingsQuery(Guid GroupId) : IRequest<IntercompanySettingsDto>;
