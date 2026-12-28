// <copyright file="CreateCustomPrintTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Creates a template.</summary>
/// <param name="Input">The template.</param>
public sealed record CreateCustomPrintTemplateCommand(PrintTemplateInput Input) : IRequest<PrintTemplateDto>;
