// <copyright file="SimulateSdiNotificationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Sandbox: simulates the receipt SDI would send for an envelope.
/// </summary>
/// <param name="Id">The envelope.</param>
/// <param name="Type">The receipt code.</param>
/// <param name="Outcome">"EC01" or "EC02" for a public administration outcome.</param>
/// <param name="ErrorCode">The error code of a rejection.</param>
/// <param name="ErrorDescription">The error description of a rejection.</param>
public sealed record SimulateSdiNotificationCommand(Guid Id, string? Type, string? Outcome, string? ErrorCode, string? ErrorDescription)
    : ICommand<FpaDocumentDto>, ITransactionalRequest;
