// <copyright file="AdvanceEightDReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Moves an 8D report to the next discipline.</summary>
/// <param name="Id">The report.</param>
public sealed record AdvanceEightDReportCommand(Guid Id) : ICommand<EightDDto>, ITransactionalRequest;
