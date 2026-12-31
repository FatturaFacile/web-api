// <copyright file="ReadCamtFilesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>Validates <see cref="ReadCamtFilesQuery"/>.</summary>
public sealed class ReadCamtFilesQueryValidator : CamtFilesValidator<ReadCamtFilesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ReadCamtFilesQueryValidator"/> class.</summary>
    public ReadCamtFilesQueryValidator()
        : base(q => q.Files)
    {
    }
}
