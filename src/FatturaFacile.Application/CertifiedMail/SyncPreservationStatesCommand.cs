// <copyright file="SyncPreservationStatesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Marks as preserved the messages of the company whose batch was dispatched to the conservator.</summary>
public sealed record SyncPreservationStatesCommand : ICommand<int>;
