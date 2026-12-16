// <copyright file="SaveAccountMappingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.AccountMappings;

/// <summary>Maps posting roles to ledger accounts of the company; a role already mapped is replaced.</summary>
public sealed record SaveAccountMappingsCommand : ICommand<IReadOnlyList<AccountMappingDto>>, ITransactionalRequest
{
    /// <summary>Gets the roles to map.</summary>
    public Optional<IReadOnlyList<AccountMappingInput>?> Mappings { get; init; }
}
