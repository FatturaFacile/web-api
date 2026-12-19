// <copyright file="CreateTagCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Creates a tag.</summary>
/// <param name="Name">The name, unique in the company.</param>
/// <param name="Color">The display color.</param>
public sealed record CreateTagCommand(string? Name, string? Color) : ICommand<DmsTagItemDto>, ITransactionalRequest;
