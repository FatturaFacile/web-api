// <copyright file="DeleteCustomPrintTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Deletes a template of the company.</summary>
/// <param name="Id">The template.</param>
public sealed record DeleteCustomPrintTemplateCommand(Guid Id) : IRequest<bool>;
