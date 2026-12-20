// <copyright file="SubmitArubaFinancialCommunicationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Sends a financial communication file to the Tax Agency through Aruba.</summary>
/// <param name="ComunicationType">The type: "DTE", "DTR" or "ANN".</param>
/// <param name="FileName">The name of the uploaded file.</param>
/// <param name="Content">The bytes of the file, <see langword="null"/> when none was uploaded.</param>
/// <param name="ArubaUserId">The user of Aruba the file is sent for.</param>
public sealed record SubmitArubaFinancialCommunicationCommand(string? ComunicationType, string? FileName, ReadOnlyMemory<byte>? Content, string? ArubaUserId)
    : ICommand<ArubaFinancialCommunicationDto>, ITransactionalRequest;
