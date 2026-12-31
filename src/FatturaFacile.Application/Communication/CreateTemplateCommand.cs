// <copyright file="CreateTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Communication;

/// <summary>Creates a template.</summary>
/// <param name="Input">The template.</param>
public sealed record CreateTemplateCommand(TemplateInput Input) : ICommand<CommunicationTemplateDto>;
