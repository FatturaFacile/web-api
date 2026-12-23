// <copyright file="SendSelfInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Sends one self-invoice to SDI. It is not transactional on purpose: the dispatcher commits the outcome of the channel on its own
/// before it reports a failure.
/// </summary>
/// <param name="Id">The self-invoice.</param>
/// <param name="IncludeXml">Whether the answer carries the file.</param>
public sealed record SendSelfInvoiceCommand(Guid Id, bool IncludeXml) : ICommand<SelfInvoiceDto>;
