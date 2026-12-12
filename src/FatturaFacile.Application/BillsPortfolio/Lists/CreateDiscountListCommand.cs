// <copyright file="CreateDiscountListCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Creates a draft list and reserves its effects.</summary>
/// <param name="Body">The list.</param>
public sealed record CreateDiscountListCommand(DiscountListRequest Body) : ICommand<DiscountListDto>, ITransactionalRequest;
