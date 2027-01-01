// <copyright file="DeleteRtiRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Deletes a demurrage rule.</summary>
/// <param name="Id">The identifier.</param>
public sealed record DeleteRtiRuleCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
