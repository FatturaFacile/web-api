// <copyright file="UpdateToolDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Tools;

/// <summary>Replaces the content of a draft of the current user.</summary>
/// <param name="Tool">The tool.</param>
/// <param name="Id">The identifier.</param>
/// <param name="Input">The new content and the version it is based on.</param>
public sealed record UpdateToolDocumentCommand(string Tool, Guid Id, ToolDocumentInput Input) : ICommand<ToolDocumentDto>;
