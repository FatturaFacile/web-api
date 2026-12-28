// <copyright file="CalculateQrContentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.QrGenerator;

/// <summary>Builds the content of a QR code; nothing is stored.</summary>
/// <param name="Input">What was entered.</param>
public sealed record CalculateQrContentQuery(QrContentInput Input) : IRequest<QrContentDto>;
