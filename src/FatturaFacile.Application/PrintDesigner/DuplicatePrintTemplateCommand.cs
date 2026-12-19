// <copyright file="DuplicatePrintTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Copies a template, also a system template, into the company; the copy is never the default.</summary>
/// <param name="Id">The template to copy.</param>
public sealed record DuplicatePrintTemplateCommand(Guid Id) : ICommand<PrintTemplateDetailDto>, ITransactionalRequest;
