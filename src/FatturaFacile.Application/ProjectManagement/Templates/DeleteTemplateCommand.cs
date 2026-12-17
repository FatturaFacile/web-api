// <copyright file="DeleteTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Templates;

/// <summary>Deletes a template.</summary>
/// <param name="Id">The template.</param>
public sealed record DeleteTemplateCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
