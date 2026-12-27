// <copyright file="RevokeGovSodExceptionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Ends an exception before its expiry.</summary>
/// <param name="Id">The identifier.</param>
public sealed record RevokeGovSodExceptionCommand(Guid Id)
    : ICommand<GovSodExceptionDto>, ITransactionalRequest;
