// <copyright file="ListDueMailboxesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Lists the active mailboxes of the company whose polling interval has elapsed.</summary>
public sealed record ListDueMailboxesQuery : IRequest<IReadOnlyList<Guid>>;
