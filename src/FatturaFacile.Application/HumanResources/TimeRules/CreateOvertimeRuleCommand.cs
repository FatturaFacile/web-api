// <copyright file="CreateOvertimeRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Creates an overtime rule.</summary>
public sealed record CreateOvertimeRuleCommand : OvertimeRuleFields, ICommand<OvertimeRuleDto>, ITransactionalRequest;
