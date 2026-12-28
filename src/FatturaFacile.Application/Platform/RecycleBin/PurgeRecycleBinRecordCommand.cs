// <copyright file="PurgeRecycleBinRecordCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.RecycleBin;

/// <summary>Destroys a deleted record for good.</summary>
/// <param name="Type">The type.</param>
/// <param name="Id">The record.</param>
public sealed record PurgeRecycleBinRecordCommand(string Type, Guid Id) : IRequest<bool>;
