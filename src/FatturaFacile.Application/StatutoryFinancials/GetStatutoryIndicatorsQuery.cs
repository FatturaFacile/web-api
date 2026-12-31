// <copyright file="GetStatutoryIndicatorsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The indicators of a dossier, optionally simulated; nothing is stored.</summary>
/// <param name="Id">The dossier.</param>
/// <param name="WhatIf">The simulation parameters.</param>
public sealed record GetStatutoryIndicatorsQuery(Guid Id, WhatIf WhatIf) : IQuery<IndicatorsDto>;
