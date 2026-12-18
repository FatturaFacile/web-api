// <copyright file="ApproveCorrectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Approves a correction request: the manual punch is written to the log.</summary>
/// <param name="Id">The request.</param>
public sealed record ApproveCorrectionCommand(Guid Id) : ICommand<AttCorrectionDto>, ITransactionalRequest;
