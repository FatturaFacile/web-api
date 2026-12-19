// <copyright file="SavePrintTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Validates a template against the layout and compliance rules and stores it: a new template, or a new version of an existing one.</summary>
/// <param name="Id">The template to change, or <see langword="null"/> to create one.</param>
/// <param name="Input">The content.</param>
public sealed record SavePrintTemplateCommand(Guid? Id, PrintTemplateInput Input) : ICommand<PrintTemplateDetailDto>, ITransactionalRequest;
