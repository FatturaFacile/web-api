// <copyright file="ActivateCashPoolCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>
/// Activates a draft or suspended pool after validating every participant rate against the ESTV safe harbour. It is not transactional: the audit
/// trail of a blocked activation is kept.
/// </summary>
/// <param name="Id">The pool.</param>
public sealed record ActivateCashPoolCommand(Guid Id) : ICommand<ActivateCashPoolResultDto>;
