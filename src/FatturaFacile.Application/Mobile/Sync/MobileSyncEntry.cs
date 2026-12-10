// <copyright file="MobileSyncEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Sync;

/// <summary>
/// An entity of the offline delta sync (an entry of the Laravel "mobile.sync_entities" setting).
/// </summary>
/// <param name="Name">The name the app asks for.</param>
/// <param name="Module">The module a member needs to read the entity (the Laravel "viewAny" policy), or <see langword="null"/> for the reference data every member may read.</param>
public sealed record MobileSyncEntry(string Name, string? Module);
