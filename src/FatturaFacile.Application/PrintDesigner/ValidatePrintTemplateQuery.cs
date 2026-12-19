// <copyright file="ValidatePrintTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Validates a draft template against the layout and compliance rules without storing it.</summary>
/// <param name="Input">The content of the draft.</param>
public sealed record ValidatePrintTemplateQuery(PrintTemplateInput Input) : IQuery<PrintTemplateValidationDto>;
