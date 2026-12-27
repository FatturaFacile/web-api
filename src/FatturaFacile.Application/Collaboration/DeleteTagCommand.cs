// <copyright file="DeleteTagCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Deletes a tag and removes it from every record.</summary>
/// <param name="Id">The tag.</param>
public sealed record DeleteTagCommand(Guid Id) : ICommand<bool>;
