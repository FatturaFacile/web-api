// <copyright file="CaptureCrmSourceLeadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>Takes a lead sent to a source; the credential of the call is checked.</summary>
/// <param name="SourceId">The source.</param>
/// <param name="Call">The delivery.</param>
public sealed record CaptureCrmSourceLeadCommand(Guid SourceId, CrmIntakeCall Call) : ICommand<CrmCaptureResultDto>, ITransactionalRequest;
