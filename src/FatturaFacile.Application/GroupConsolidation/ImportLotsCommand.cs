// <copyright file="ImportLotsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Creates lots from the intragroup sales recorded in the general ledger.</summary>
/// <param name="PerimeterId">The perimeter.</param>
public sealed record ImportLotsCommand(Guid PerimeterId) : ICommand<IReadOnlyList<LotDto>>, ITransactionalRequest;
