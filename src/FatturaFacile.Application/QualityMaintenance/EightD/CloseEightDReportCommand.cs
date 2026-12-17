// <copyright file="CloseEightDReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Signs off an 8D report and closes its non-conformities.</summary>
/// <param name="Id">The report.</param>
/// <param name="RecognitionNotes">The recognition of the team.</param>
/// <param name="ClosureNotes">The closure notes of the non-conformities.</param>
public sealed record CloseEightDReportCommand(Guid Id, Optional<string?> RecognitionNotes, Optional<string?> ClosureNotes) : ICommand<EightDDto>, ITransactionalRequest;
