// <copyright file="ListPrintTemplateVersionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Lists the versions of a template, the latest first.</summary>
/// <param name="Id">The template.</param>
public sealed record ListPrintTemplateVersionsQuery(Guid Id) : IQuery<IReadOnlyList<PrintTemplateVersionDto>>;
