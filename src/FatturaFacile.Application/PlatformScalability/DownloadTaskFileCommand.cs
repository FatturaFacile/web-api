// <copyright file="DownloadTaskFileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Downloads the result or the error report of a task.</summary>
/// <param name="Id">The task.</param>
/// <param name="Errors">Whether the error report is asked.</param>
public sealed record DownloadTaskFileCommand(Guid Id, bool Errors) : IRequest<PlatformFileDto>, ITransactionalRequest;
