// <copyright file="ReissueQrCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Credentials;

/// <summary>Issues a new QR, revoking the current one.</summary>
/// <param name="MemberId">The person.</param>
public sealed record ReissueQrCommand(Guid MemberId)
    : IRequest<IssuedQrDto>;
