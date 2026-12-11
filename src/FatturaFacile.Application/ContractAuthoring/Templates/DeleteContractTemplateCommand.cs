// <copyright file="DeleteContractTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Templates;

/// <summary>
/// Deletes a contract template; the texts that were assembled from it stay unchanged.
/// </summary>
/// <param name="Id">The template.</param>
public sealed record DeleteContractTemplateCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
