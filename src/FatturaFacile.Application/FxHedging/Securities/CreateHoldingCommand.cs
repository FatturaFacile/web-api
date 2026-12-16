// <copyright file="CreateHoldingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Registers a security (ISIN) of the portfolio.</summary>
public sealed record CreateHoldingCommand : HoldingFields, ICommand<HoldingDto>, ITransactionalRequest;
