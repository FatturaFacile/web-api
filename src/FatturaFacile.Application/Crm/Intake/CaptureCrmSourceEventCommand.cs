// <copyright file="CaptureCrmSourceEventCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>Takes the behaviour of a lead sent to a source; the delivery must be signed.</summary>
/// <param name="SourceId">The source.</param>
/// <param name="Call">The delivery.</param>
public sealed record CaptureCrmSourceEventCommand(Guid SourceId, CrmIntakeCall Call) : ICommand<CrmCaptureEventDto>, ITransactionalRequest;
