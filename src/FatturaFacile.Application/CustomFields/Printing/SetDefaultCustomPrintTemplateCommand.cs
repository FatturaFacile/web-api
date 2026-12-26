// <copyright file="SetDefaultCustomPrintTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Makes a template the default; a system one is copied first.</summary>
/// <param name="Id">The template.</param>
public sealed record SetDefaultCustomPrintTemplateCommand(Guid Id) : IRequest<PrintTemplateDto>;
