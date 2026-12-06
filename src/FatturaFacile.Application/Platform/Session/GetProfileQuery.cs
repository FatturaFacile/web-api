// <copyright file="GetProfileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Platform.Session;

/// <summary>
/// Reads the profile of the caller.
/// </summary>
public sealed record GetProfileQuery : IQuery<ProfileDto>;
