// <copyright file="PresentDiscountListCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Presents a draft list to the bank.</summary>
/// <param name="Id">The list.</param>
public sealed record PresentDiscountListCommand(Guid Id) : ICommand<DiscountListDto>, ITransactionalRequest;
