// <copyright file="DeleteWaveRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// Removes a wave rule ("DELETE /api/v1/wms/wave-rules/{id}"): a soft delete.
/// </summary>
/// <param name="WaveRuleId">The rule.</param>
public sealed record DeleteWaveRuleCommand(Guid WaveRuleId) : ICommand<Unit>, ITransactionalRequest;
