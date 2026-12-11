// <copyright file="ClaimValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Returns.Claims;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.UnitTests.Application.Returns;

public sealed class ClaimValidatorsTests
{
    [Fact]
    public void NewClaim_NeedsAWarrantyAndADescription()
    {
        var validator = new CreateWarrantyClaimCommandValidator();
        var valid = new CreateWarrantyClaimCommand { WarrantyId = Some<Guid?>(Guid.NewGuid()), Description = Some<string?>("Dead on arrival") };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { RmaId = Some<Guid?>(Guid.NewGuid()), ClaimDate = Some<DateOnly?>(new DateOnly(2026, 1, 1)) }).IsValid);
        Assert.Equal(["description", "warranty_id"], Keys(validator.Validate(new CreateWarrantyClaimCommand())));
        Assert.Equal(["description"], Keys(validator.Validate(valid with { Description = Some<string?>(new string('d', WarrantyClaim.DescriptionMaxLength + 1)) })));
        Assert.Equal(["claim_date", "rma_id"], Keys(validator.Validate(valid with { RmaId = Some<Guid?>(null), ClaimDate = Some<DateOnly?>(null) })));
    }

    [Fact]
    public void Decision_ChecksItsNotesAndReason()
    {
        var accept = new AcceptWarrantyClaimCommandValidator();
        var reject = new RejectWarrantyClaimCommandValidator();

        Assert.True(accept.Validate(new AcceptWarrantyClaimCommand()).IsValid);
        Assert.True(accept.Validate(new AcceptWarrantyClaimCommand { Notes = Some<string?>("ok"), OverrideValidity = Some<bool?>(true) }).IsValid);
        Assert.Equal(["notes", "override_validity"], Keys(accept.Validate(new AcceptWarrantyClaimCommand { Notes = Some<string?>(new string('n', AcceptWarrantyClaimCommand.NotesMaxLength + 1)), OverrideValidity = Some<bool?>(null) })));
        Assert.Equal(["reason"], Keys(reject.Validate(new RejectWarrantyClaimCommand())));
        Assert.Equal(["reason"], Keys(reject.Validate(new RejectWarrantyClaimCommand { Reason = Some<string?>(new string('r', RejectWarrantyClaimCommand.ReasonMaxLength + 1)) })));
        Assert.True(reject.Validate(new RejectWarrantyClaimCommand { Reason = Some<string?>("Misuse") }).IsValid);
    }

    [Fact]
    public void ClaimList_ChecksItsFilters()
    {
        var validator = new ListWarrantyClaimsQueryValidator();
        var grid = new GridRequest();

        Assert.True(validator.Validate(new ListWarrantyClaimsQuery(grid, null, null, null)).IsValid);
        Assert.True(validator.Validate(new ListWarrantyClaimsQuery(grid, "open", Guid.NewGuid().ToString(), Guid.NewGuid().ToString())).IsValid);
        Assert.Equal(["RmaId", "Status", "WarrantyId"], Keys(validator.Validate(new ListWarrantyClaimsQuery(grid, "gone", "x", "y"))));
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static string[] Keys(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
