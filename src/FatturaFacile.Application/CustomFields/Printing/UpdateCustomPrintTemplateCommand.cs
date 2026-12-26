// <copyright file="UpdateCustomPrintTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Changes a template.</summary>
/// <param name="Id">The template.</param>
/// <param name="Input">The sent fields.</param>
public sealed record UpdateCustomPrintTemplateCommand(Guid Id, PrintTemplateInput Input) : IRequest<PrintTemplateDto>;
