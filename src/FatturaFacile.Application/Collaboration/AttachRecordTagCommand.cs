// <copyright file="AttachRecordTagCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Attaches a tag to a record; attaching twice keeps one link.</summary>
/// <param name="RecordType">The record type key.</param>
/// <param name="RecordId">The record.</param>
/// <param name="Input">The tag.</param>
public sealed record AttachRecordTagCommand(string RecordType, Guid RecordId, CollabAttachTagInput Input) : ICommand<IReadOnlyList<CollabTagDto>>;
