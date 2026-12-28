// <copyright file="ComputeStatutoryIndicatorsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Computes the indicators and keeps them in the deposit package.</summary>
/// <param name="Id">The dossier.</param>
/// <param name="WhatIf">The simulation parameters.</param>
public sealed record ComputeStatutoryIndicatorsCommand(Guid Id, WhatIf WhatIf) : ICommand<IndicatorsDto>, ITransactionalRequest;
