// <copyright file="DeleteSlottingRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// Removes a slotting rule ("DELETE /api/v1/wms/slotting-rules/{id}"): a soft delete.
/// </summary>
/// <param name="SlottingRuleId">The rule.</param>
public sealed record DeleteSlottingRuleCommand(Guid SlottingRuleId) : ICommand<Unit>, ITransactionalRequest;
