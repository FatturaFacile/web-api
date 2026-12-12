// <copyright file="ImportStatementFileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Statements;

/// <summary>
/// Validates <see cref="ImportStatementFileCommand"/>, worded like the Laravel "StatementImportRequest": a file of at most 10 MB, a
/// known format and, for a CSV, either a profile or a mapping with the account and the columns.
/// </summary>
public sealed class ImportStatementFileCommandValidator : BankStatementUploadValidator<ImportStatementFileCommand>
{
    /// <summary>The format that needs a column mapping.</summary>
    public const string CsvFormat = "csv";

    private static readonly string[] Formats = ["auto", "camt053", "camt054", "cbi", CsvFormat];

    /// <summary>
    /// Initializes a new instance of the <see cref="ImportStatementFileCommandValidator"/> class.
    /// </summary>
    public ImportStatementFileCommandValidator()
        : base(".xml", ".txt", ".cbi", ".csv", ".dat")
    {
        _ = RuleFor(c => c.Format)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The format field is required.")
            .Must(value => Formats.Contains(value!, StringComparer.Ordinal))
            .WithMessage("The selected format is invalid.");
        _ = When(c => c.CsvProfileId is not null, () =>
            RuleFor(c => c.CsvProfileId)
                .Must(value => Guid.TryParse(value, out _))
                .WithMessage("The csv profile id field must be a valid UUID.")
                .OverridePropertyName("csv_profile_id"));
        _ = When(c => c.Csv is not null, () =>
        {
            _ = RuleFor(c => c.Csv!.Currency).Must(value => value is null || value.Length == 3).WithMessage("The csv.currency field must be 3 characters.").OverridePropertyName("csv.currency");
            _ = RuleFor(c => c.Csv!.Delimiter).Must(value => value is null || value.Length == 1).WithMessage("The csv.delimiter field must be 1 characters.").OverridePropertyName("csv.delimiter");
            _ = RuleFor(c => c.Csv!.HasHeader).Must(value => value is null || BankStatementUpload.TryReadFlag(value, out _)).WithMessage("The csv.has header field must be true or false.").OverridePropertyName("csv.has_header");
            _ = RuleFor(c => c.Csv!.DateFormat).Must(value => value is null || value.Length <= 30).WithMessage("The csv.date format field must not be greater than 30 characters.").OverridePropertyName("csv.date_format");
            _ = RuleFor(c => c.Csv!.DecimalSeparator).Must(value => value is null || value.Length == 1).WithMessage("The csv.decimal separator field must be 1 characters.").OverridePropertyName("csv.decimal_separator");
            _ = RuleFor(c => c.Csv!.ThousandsSeparator).Must(value => value is null || value.Length <= 1).WithMessage("The csv.thousands separator field must not be greater than 1 characters.").OverridePropertyName("csv.thousands_separator");
            _ = RuleFor(c => c.Csv!.AccountIban).Must(value => value is null || value.Length <= 34).WithMessage("The csv.account iban field must not be greater than 34 characters.").OverridePropertyName("csv.account_iban");
        });
        _ = When(c => string.Equals(c.Format, CsvFormat, StringComparison.Ordinal) && string.IsNullOrEmpty(c.CsvProfileId), () =>
        {
            _ = RuleFor(c => c.Csv).Must(csv => !string.IsNullOrEmpty(csv?.AccountIban)).WithMessage("The csv.account iban field is required.").OverridePropertyName("csv.account_iban");
            _ = RuleFor(c => c.Csv).Must(csv => csv?.Columns is { Count: > 0 }).WithMessage("The csv.columns field is required.").OverridePropertyName("csv.columns");
        });
    }
}
