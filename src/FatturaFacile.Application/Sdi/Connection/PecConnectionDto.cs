// <copyright file="PecConnectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Connection;

/// <summary>
/// The check of a certified mailbox.
/// </summary>
/// <param name="Smtp">The outgoing server.</param>
/// <param name="Imap">The incoming server.</param>
/// <param name="Ok">Whether both work.</param>
public sealed record PecConnectionDto(PecServerCheckDto Smtp, PecServerCheckDto Imap, bool Ok);
