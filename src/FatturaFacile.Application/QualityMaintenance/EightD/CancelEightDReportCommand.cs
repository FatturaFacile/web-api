// <copyright file="CancelEightDReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Cancels an active 8D report.</summary>
/// <param name="Id">The report.</param>
/// <param name="Reason">The reason.</param>
public sealed record CancelEightDReportCommand(Guid Id, Optional<string?> Reason) : ICommand<EightDDto>, ITransactionalRequest;
