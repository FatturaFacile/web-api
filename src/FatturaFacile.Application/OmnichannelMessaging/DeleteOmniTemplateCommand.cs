// <copyright file="DeleteOmniTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Removes a template.</summary>
/// <param name="Id">The template.</param>
public sealed record DeleteOmniTemplateCommand(Guid Id) : IRequest<bool>;
