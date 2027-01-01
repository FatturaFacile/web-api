// <copyright file="DeleteCrmStageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Deletes an unused stage.</summary>
/// <param name="Id">The id.</param>
public sealed record DeleteCrmStageCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
