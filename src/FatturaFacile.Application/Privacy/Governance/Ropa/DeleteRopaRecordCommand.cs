// <copyright file="DeleteRopaRecordCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// Deletes a processing activity ("DELETE /api/v1/privacy/ropa/{id}").
/// </summary>
/// <param name="Id">The activity identifier.</param>
public sealed record DeleteRopaRecordCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
