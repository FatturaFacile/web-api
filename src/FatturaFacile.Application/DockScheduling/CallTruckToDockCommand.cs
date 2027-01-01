// <copyright file="CallTruckToDockCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to call truck to dock.</summary>
/// <param name="Id">The id.</param>
/// <param name="DockId">The dock id.</param>
/// <param name="Channels">The channels.</param>
public sealed record CallTruckToDockCommand(Guid Id, Guid? DockId, IReadOnlyList<string>? Channels) : ICommand<DockYardCardDto>, ITransactionalRequest;
