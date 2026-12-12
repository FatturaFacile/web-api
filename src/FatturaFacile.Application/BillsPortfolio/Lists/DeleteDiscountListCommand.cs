// <copyright file="DeleteDiscountListCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Deletes a draft list and frees its effects.</summary>
/// <param name="Id">The list.</param>
public sealed record DeleteDiscountListCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
