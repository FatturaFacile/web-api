// <copyright file="ReopenPerimeterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reopens a finalized perimeter.</summary>
/// <param name="PerimeterId">The perimeter.</param>
public sealed record ReopenPerimeterCommand(Guid PerimeterId)
    : ICommand<PerimeterDto>, ITransactionalRequest;
