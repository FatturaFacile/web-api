// <copyright file="EvaluateCrmPartnerTierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Recomputes the revenue and tier of one partner.</summary>
/// <param name="Id">The partner.</param>
public sealed record EvaluateCrmPartnerTierCommand(Guid Id) : ICommand<CrmPartnerDto>;
