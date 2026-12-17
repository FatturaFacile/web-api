// <copyright file="GetBomDiffQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.Plm.BomDiff;

/// <summary>Validates the identifiers.</summary>
public sealed class GetBomDiffQueryValidator : AbstractValidator<GetBomDiffQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetBomDiffQueryValidator"/> class.</summary>
    public GetBomDiffQueryValidator()
    {
        this.Check((query, failures) =>
        {
            QueryRules.Uuid(failures, "from_revision_id", query.FromRevisionId);
            QueryRules.Uuid(failures, "to_revision_id", query.ToRevisionId);
            QueryRules.Uuid(failures, "from_bom_id", query.FromBomId);
            QueryRules.Uuid(failures, "to_bom_id", query.ToBomId);
            QueryRules.Uuid(failures, "revision_id", query.RevisionId);
        });
    }
}
