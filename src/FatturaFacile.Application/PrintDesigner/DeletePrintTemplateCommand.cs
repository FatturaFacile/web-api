// <copyright file="DeletePrintTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Deletes a template of the company; a system template cannot be deleted.</summary>
/// <param name="Id">The template.</param>
public sealed record DeletePrintTemplateCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
