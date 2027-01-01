// <copyright file="SaveRtiRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Creates or changes a demurrage rule.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Input">The input.</param>
public sealed record SaveRtiRuleCommand(Guid? Id, RtiRuleInput Input) : ICommand<RtiRuleDto>, ITransactionalRequest;
