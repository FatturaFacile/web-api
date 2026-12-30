// <copyright file="SaveAccountMappingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Replaces the account mappings.</summary>
/// <param name="PerimeterId">The perimeter.</param>
/// <param name="Mappings">The new set.</param>
public sealed record SaveAccountMappingsCommand(Guid PerimeterId, IReadOnlyList<AccountMappingInput>? Mappings)
    : ICommand<IReadOnlyList<AccountMappingDto>>, ITransactionalRequest;
