// <copyright file="GetSyncDeltaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Sync;

/// <summary>
/// Reads the records of an entity changed since an instant, a cursor-paged page at a time. A completed pass refreshes the server-side
/// manifest of the device (Laravel "MobileSyncController@delta"), so it is a command although the route is a GET.
/// </summary>
/// <param name="Entity">The entity, as the list of entities names it.</param>
/// <param name="UpdatedSince">Only the records changed at or after this instant.</param>
/// <param name="Cursor">The cursor of the previous page.</param>
/// <param name="Limit">The size of the page, from 1 to 500; the server page size when empty.</param>
public sealed record GetSyncDeltaCommand(string Entity, DateTime? UpdatedSince, string? Cursor, int? Limit) : ICommand<MobileSyncDelta>, ITransactionalRequest;
