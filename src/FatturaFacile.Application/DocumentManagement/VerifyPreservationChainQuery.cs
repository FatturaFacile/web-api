// <copyright file="VerifyPreservationChainQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Checks every link of the preservation chain.</summary>
public sealed record VerifyPreservationChainQuery : IRequest<DmsPreservationVerificationDto>;
