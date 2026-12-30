// <copyright file="GetCustomPrintTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Gets one template.</summary>
/// <param name="Id">The template.</param>
public sealed record GetCustomPrintTemplateQuery(Guid Id) : IRequest<PrintTemplateDto>;
