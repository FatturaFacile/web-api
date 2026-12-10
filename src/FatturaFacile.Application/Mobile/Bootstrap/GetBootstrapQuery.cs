// <copyright file="GetBootstrapQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Bootstrap;

/// <summary>
/// Gets the payload the app loads at start: the user, the company, the workspaces and modules the roles open, the badges, the
/// attendance and the offline sync plan (Laravel "GetMobileBootstrapPayloadQuery").
/// </summary>
public sealed record GetBootstrapQuery : IQuery<IReadOnlyDictionary<string, object?>>;
