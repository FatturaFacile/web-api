// <copyright file="DeleteCrmLossReasonCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Deletes an unused loss reason.</summary>
/// <param name="Id">The id.</param>
public sealed record DeleteCrmLossReasonCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
