// <copyright file="CreateCashPoolCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>Creates a draft group cash pool structure.</summary>
public sealed record CreateCashPoolCommand : CashPoolFields, ICommand<CashPoolDto>, ITransactionalRequest;
