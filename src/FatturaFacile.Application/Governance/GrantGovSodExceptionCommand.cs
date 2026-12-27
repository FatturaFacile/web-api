// <copyright file="GrantGovSodExceptionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Lets one member hold the conflicting duties of a rule until a date within one year.</summary>
/// <param name="Input">The fields.</param>
public sealed record GrantGovSodExceptionCommand(GovSodExceptionInput Input)
    : ICommand<GovSodExceptionDto>, ITransactionalRequest;
