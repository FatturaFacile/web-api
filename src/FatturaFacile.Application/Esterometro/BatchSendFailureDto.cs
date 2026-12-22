// <copyright file="BatchSendFailureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>A self-invoice a batch could not send.</summary>
/// <param name="Id">The identifier that was asked for.</param>
/// <param name="Error">The reason.</param>
public sealed record BatchSendFailureDto(string Id, string Error);
