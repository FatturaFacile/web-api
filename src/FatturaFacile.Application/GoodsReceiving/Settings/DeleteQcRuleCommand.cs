// <copyright file="DeleteQcRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// Removes an incoming quality-control protocol ("DELETE /api/v1/goods-receipts/qc-rules/{id}").
/// </summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteQcRuleCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
