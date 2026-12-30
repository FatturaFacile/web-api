// <copyright file="StartImportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Starts a background CSV import.</summary>
/// <param name="Target">The imported dataset.</param>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The file.</param>
public sealed record StartImportCommand(string? Target, string? FileName, ReadOnlyMemory<byte> Content) : IRequest<BackgroundTaskDto>, ITransactionalRequest;
