// <copyright file="DeleteToleranceSettingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// Removes a tolerance setting ("DELETE /api/v1/goods-receipts/tolerance-settings/{id}"); the company default cannot be removed.
/// </summary>
/// <param name="Id">The setting.</param>
public sealed record DeleteToleranceSettingCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
