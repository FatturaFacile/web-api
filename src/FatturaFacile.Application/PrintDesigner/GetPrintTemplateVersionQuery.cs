// <copyright file="GetPrintTemplateVersionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Gets a version of a template with its snapshot.</summary>
/// <param name="Id">The template.</param>
/// <param name="VersionNumber">The number of the version.</param>
public sealed record GetPrintTemplateVersionQuery(Guid Id, int VersionNumber) : IQuery<PrintTemplateVersionDetailDto>;
