// <copyright file="CreateClmVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Records a manual version snapshot of a contract.
/// </summary>
/// <param name="Id">The contract.</param>
/// <param name="ChangeSummary">What changed.</param>
/// <param name="DiffPayload">The changes, or null.</param>
/// <param name="DocumentFileId">The document file of the version, or null.</param>
public sealed record CreateClmVersionCommand(Guid Id, string? ChangeSummary, JsonElement? DiffPayload, Guid? DocumentFileId)
    : ICommand<ClmVersionDto>, ITransactionalRequest;
