// <copyright file="DuplicateCustomPrintTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Copies a template into the company.</summary>
/// <param name="Id">The template.</param>
public sealed record DuplicateCustomPrintTemplateCommand(Guid Id) : IRequest<PrintTemplateDto>;
