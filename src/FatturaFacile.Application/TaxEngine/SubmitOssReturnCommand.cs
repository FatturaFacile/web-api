// <copyright file="SubmitOssReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Records that an exported return was filed; a submitted return is final.</summary>
/// <param name="Id">The return.</param>
public sealed record SubmitOssReturnCommand(Guid Id) : IRequest<OssReturnDto>;
