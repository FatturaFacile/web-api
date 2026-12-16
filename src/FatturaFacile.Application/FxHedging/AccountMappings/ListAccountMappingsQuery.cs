// <copyright file="ListAccountMappingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.AccountMappings;

/// <summary>Lists the posting roles with the template of the jurisdiction and the account the company mapped.</summary>
public sealed record ListAccountMappingsQuery : IQuery<IReadOnlyList<AccountMappingDto>>;
