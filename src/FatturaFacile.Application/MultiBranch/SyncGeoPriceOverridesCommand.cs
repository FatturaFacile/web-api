// <copyright file="SyncGeoPriceOverridesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Replaces the item prices of a geographic price list.</summary>
/// <param name="Id">The list.</param>
/// <param name="Overrides">The item prices; an empty list removes them all.</param>
public sealed record SyncGeoPriceOverridesCommand(Guid Id, IReadOnlyList<GeoPriceOverrideInput>? Overrides) : ICommand<GeoPriceListDto>, ITransactionalRequest;
