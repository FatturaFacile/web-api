// <copyright file="GetSignatureDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Reads the cards of the signature center.</summary>
public sealed record GetSignatureDashboardQuery : IRequest<SignatureDashboardDto>;
