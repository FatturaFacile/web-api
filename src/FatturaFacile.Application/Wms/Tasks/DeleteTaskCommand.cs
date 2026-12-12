// <copyright file="DeleteTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Deletes an open or cancelled task ("DELETE /api/v1/wms/tasks/{id}").
/// </summary>
/// <param name="TaskId">The task.</param>
public sealed record DeleteTaskCommand(Guid TaskId) : ICommand<Unit>, ITransactionalRequest;
