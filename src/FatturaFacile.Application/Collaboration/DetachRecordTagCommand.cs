// <copyright file="DetachRecordTagCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Removes a tag from a record.</summary>
/// <param name="RecordType">The record type key.</param>
/// <param name="RecordId">The record.</param>
/// <param name="TagId">The tag.</param>
public sealed record DetachRecordTagCommand(string RecordType, Guid RecordId, Guid TagId) : ICommand<bool>;
