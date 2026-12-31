// <copyright file="VerifySiemChainsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Verifies the hash chains.</summary>
public sealed record VerifySiemChainsQuery : IRequest<ChainVerificationDto>;
