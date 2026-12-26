// <copyright file="ImportCustomPrintTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Imports an exported template.</summary>
/// <param name="Envelope">The envelope.</param>
/// <param name="Strategy">skip, rename (default) or replace.</param>
public sealed record ImportCustomPrintTemplateCommand(JsonElement? Envelope, string? Strategy) : IRequest<PrintImportResult>;
