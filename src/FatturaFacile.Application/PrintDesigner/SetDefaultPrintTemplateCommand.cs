// <copyright file="SetDefaultPrintTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Makes a template of the company the default of its document type.</summary>
/// <param name="Id">The template.</param>
public sealed record SetDefaultPrintTemplateCommand(Guid Id) : ICommand<PrintTemplateDetailDto>, ITransactionalRequest;
