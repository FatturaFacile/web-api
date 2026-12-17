// <copyright file="ReceiveMesFeedbackCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingMes.Feedback;

/// <summary>A batch of OEE, alarm and count events of the MES Core.</summary>
/// <param name="Credentials">The signed caller.</param>
public sealed record ReceiveMesFeedbackCommand(MesCredentials Credentials) : ICommand<MesFeedbackResultDto>;
