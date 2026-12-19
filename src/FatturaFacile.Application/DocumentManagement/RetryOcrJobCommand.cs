// <copyright file="RetryOcrJobCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Reads the file of an OCR job again.</summary>
/// <param name="Id">The job.</param>
public sealed record RetryOcrJobCommand(Guid Id) : ICommand<DmsOcrJobDto>, ITransactionalRequest;
