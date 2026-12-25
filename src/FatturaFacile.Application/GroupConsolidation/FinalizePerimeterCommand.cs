// <copyright file="FinalizePerimeterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Finalizes an executed perimeter.</summary>
/// <param name="PerimeterId">The perimeter.</param>
/// <param name="Force">Whether to accept unresolved differences.</param>
public sealed record FinalizePerimeterCommand(Guid PerimeterId, bool Force)
    : ICommand<PerimeterDto>, ITransactionalRequest;
