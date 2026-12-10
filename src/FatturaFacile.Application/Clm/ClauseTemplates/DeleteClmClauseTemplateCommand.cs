// <copyright file="DeleteClmClauseTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Clm.ClauseTemplates;

/// <summary>
/// Deletes a clause template of the active company (a soft delete); a global template cannot be deleted.
/// </summary>
/// <param name="Id">The template.</param>
public sealed record DeleteClmClauseTemplateCommand(Guid Id) : ICommand<Unit>;
