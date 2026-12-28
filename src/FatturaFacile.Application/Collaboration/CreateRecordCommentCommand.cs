// <copyright file="CreateRecordCommentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Comments a record.</summary>
/// <param name="RecordType">The record type key.</param>
/// <param name="RecordId">The record.</param>
/// <param name="Input">The comment.</param>
public sealed record CreateRecordCommentCommand(string RecordType, Guid RecordId, CollabCommentInput Input) : ICommand<CollabCommentDto>;
