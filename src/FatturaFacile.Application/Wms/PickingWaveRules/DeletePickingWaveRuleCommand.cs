// <copyright file="DeletePickingWaveRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Deletes a picking wave rule ("DELETE /api/v1/wms/picking/wave-rules/{id}", soft delete).
/// </summary>
/// <param name="RuleId">The rule.</param>
public sealed record DeletePickingWaveRuleCommand(Guid RuleId) : ICommand<Unit>, ITransactionalRequest;
