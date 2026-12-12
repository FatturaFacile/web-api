// <copyright file="DepositChecksCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Builds a cheque deposit list and presents it in one step.</summary>
/// <param name="Body">The deposit.</param>
public sealed record DepositChecksCommand(DiscountListRequest Body) : ICommand<DiscountListDto>, ITransactionalRequest;
