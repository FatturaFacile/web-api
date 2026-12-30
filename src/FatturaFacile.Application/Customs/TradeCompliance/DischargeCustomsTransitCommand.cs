// <copyright file="DischargeCustomsTransitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>Records that the transit of a declaration was discharged.</summary>
/// <param name="Id">The declaration.</param>
public sealed record DischargeCustomsTransitCommand(Guid Id) : ICommand<CustomsDeclarationDto>, ITransactionalRequest;
