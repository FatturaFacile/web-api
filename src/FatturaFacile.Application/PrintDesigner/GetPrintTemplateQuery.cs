// <copyright file="GetPrintTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Gets a template with its protected zones, its version history and the binding fields of its document type.</summary>
/// <param name="Id">The template.</param>
public sealed record GetPrintTemplateQuery(Guid Id) : IQuery<PrintTemplateDetailDto>;
