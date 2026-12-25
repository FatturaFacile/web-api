// <copyright file="SaveBranchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Validates <see cref="SaveBranchCommand"/>; the registry rules of the jurisdiction are checked by the handler.</summary>
public sealed class SaveBranchCommandValidator : AbstractValidator<SaveBranchCommand>
{
    private static readonly string[] Languages = ["it", "de", "fr", "en"];
    private static readonly string[] Countries = ["CH", "IT", "LI"];

    /// <summary>Initializes a new instance of the <see cref="SaveBranchCommandValidator"/> class.</summary>
    public SaveBranchCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(SaveBranchCommand command, ValidationContext<SaveBranchCommand> context)
    {
        var creating = command.Id is null;
        MultiBranchChecks.Required(context, "branch_code", command.BranchCode, 30, creating);
        MultiBranchChecks.Code(context, "branch_code", command.BranchCode.Value);
        MultiBranchChecks.Required(context, "name", command.Name, 200, creating);
        MultiBranchChecks.Required(context, "branch_type", command.BranchType, 60, creating);
        MultiBranchChecks.OneOf(context, "branch_type", command.BranchType.Value, MultiBranchChecks.BranchTypes);
        MultiBranchChecks.Length(context, "bur_ree_establishment_id", command.BurReeEstablishmentId.Value, 30);
        MultiBranchChecks.Length(context, "zefix_branch_uid", command.ZefixBranchUid.Value, 30);
        MultiBranchChecks.Length(context, "canton_code", command.CantonCode.Value, 2);
        MultiBranchChecks.OneOf(context, "default_language", command.DefaultLanguage.Value, Languages);
        MultiBranchChecks.Length(context, "qr_iban", command.QrIban.Value, 40);
        MultiBranchChecks.Length(context, "rea_office_province", command.ReaOfficeProvince.Value, 2);
        MultiBranchChecks.Length(context, "rea_local_unit_number", command.ReaLocalUnitNumber.Value, 20);
        MultiBranchChecks.Length(context, "address_street", command.AddressStreet.Value, 200);
        MultiBranchChecks.Length(context, "address_city", command.AddressCity.Value, 120);
        MultiBranchChecks.Length(context, "address_postal_code", command.AddressPostalCode.Value, 12);
        MultiBranchChecks.OneOf(context, "address_country", command.AddressCountry.Value, Countries);
        MultiBranchChecks.Length(context, "letterhead_header_html", command.LetterheadHeaderHtml.Value, 20000);
        MultiBranchChecks.Length(context, "letterhead_footer_html", command.LetterheadFooterHtml.Value, 20000);
    }
}
