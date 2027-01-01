// <copyright file="CaptureCrmEndpointLeadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>Takes a lead sent to a web-to-lead address.</summary>
/// <param name="Token">The token of the address.</param>
/// <param name="Call">The delivery.</param>
public sealed record CaptureCrmEndpointLeadCommand(string Token, CrmIntakeCall Call) : ICommand<CrmEndpointCaptureDto>, ITransactionalRequest;
