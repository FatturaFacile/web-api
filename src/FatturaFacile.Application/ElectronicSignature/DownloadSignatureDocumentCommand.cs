// <copyright file="DownloadSignatureDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Downloads the original document, the signed document or the certificate of completion; the download goes to the audit trail.</summary>
/// <param name="Id">The envelope.</param>
/// <param name="Kind">What to download: original, signed or certificate.</param>
/// <param name="Ip">The network address of the user.</param>
/// <param name="UserAgent">The browser of the user.</param>
public sealed record DownloadSignatureDocumentCommand(Guid Id, string Kind, string? Ip, string? UserAgent) : ICommand<SignatureFile>, ITransactionalRequest;
