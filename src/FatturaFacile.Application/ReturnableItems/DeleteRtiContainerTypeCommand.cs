// <copyright file="DeleteRtiContainerTypeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Deletes an unused container type.</summary>
/// <param name="Id">The identifier.</param>
public sealed record DeleteRtiContainerTypeCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
