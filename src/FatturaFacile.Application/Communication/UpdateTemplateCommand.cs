// <copyright file="UpdateTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Communication;

/// <summary>Replaces the content of a template.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Input">The template.</param>
public sealed record UpdateTemplateCommand(Guid Id, TemplateInput Input) : ICommand<CommunicationTemplateDto>;
