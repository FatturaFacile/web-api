// <copyright file="RefreshArubaFinancialCommunicationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Reads the state of a financial communication at Aruba.</summary>
/// <param name="Id">The communication.</param>
public sealed record RefreshArubaFinancialCommunicationCommand(Guid Id) : ICommand<ArubaFinancialCommunicationDto>, ITransactionalRequest;
