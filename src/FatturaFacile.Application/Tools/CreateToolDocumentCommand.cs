// <copyright file="CreateToolDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Tools;

/// <summary>Creates a draft for the current user.</summary>
/// <param name="Tool">The tool.</param>
/// <param name="Input">The draft.</param>
public sealed record CreateToolDocumentCommand(string Tool, ToolDocumentInput Input) : ICommand<ToolDocumentDto>;
