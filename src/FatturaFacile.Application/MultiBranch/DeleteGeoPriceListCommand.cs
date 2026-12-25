// <copyright file="DeleteGeoPriceListCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Deletes a geographic price list that no branch uses as default.</summary>
/// <param name="Id">The list.</param>
public sealed record DeleteGeoPriceListCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
