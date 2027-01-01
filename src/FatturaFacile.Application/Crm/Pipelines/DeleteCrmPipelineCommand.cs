// <copyright file="DeleteCrmPipelineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Deletes a pipeline.</summary>
/// <param name="Id">The id.</param>
public sealed record DeleteCrmPipelineCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
