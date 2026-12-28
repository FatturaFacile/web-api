// <copyright file="DeleteToolDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Tools;

/// <summary>Deletes a draft of the current user.</summary>
/// <param name="Tool">The tool.</param>
/// <param name="Id">The identifier.</param>
public sealed record DeleteToolDocumentCommand(string Tool, Guid Id) : ICommand<bool>;
