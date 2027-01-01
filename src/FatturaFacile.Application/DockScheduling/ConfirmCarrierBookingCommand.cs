// <copyright file="ConfirmCarrierBookingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to confirm carrier booking.</summary>
/// <param name="Token">The token.</param>
/// <param name="Input">The input.</param>
public sealed record ConfirmCarrierBookingCommand(string Token, CarrierConfirmationInput Input) : ICommand<DockAccessPassDto>, ITransactionalRequest;
