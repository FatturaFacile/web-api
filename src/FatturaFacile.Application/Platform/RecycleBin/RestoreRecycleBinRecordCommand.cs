// <copyright file="RestoreRecycleBinRecordCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.RecycleBin;

/// <summary>Restores a deleted record.</summary>
/// <param name="Type">The type.</param>
/// <param name="Id">The record.</param>
public sealed record RestoreRecycleBinRecordCommand(string Type, Guid Id) : IRequest<RecycleBinRecordDto>;
