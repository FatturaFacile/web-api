// <copyright file="DeleteTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Communication;

/// <summary>Removes a template.</summary>
/// <param name="Id">The identifier.</param>
public sealed record DeleteTemplateCommand(Guid Id) : ICommand<bool>;
