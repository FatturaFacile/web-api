// <copyright file="RevokeCertificateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Certificates;

/// <summary>Withdraws a certificate so that it stops counting.</summary>
/// <param name="Id">The certificate.</param>
public sealed record RevokeCertificateCommand(Guid Id) : IRequest;
