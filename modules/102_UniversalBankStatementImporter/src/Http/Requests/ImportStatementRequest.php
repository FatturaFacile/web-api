<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Enums\MatchField;
use Modules\UniversalBankStatementImporter\Domain\Enums\PostingMode;
use Modules\UniversalBankStatementImporter\Domain\Enums\RuleActionType;
use Modules\UniversalBankStatementImporter\Http\Requests\Concerns\BankImportRules;

/**
 * Preview and commit of a statement file: the file, the bank account it is imported into, the profile (or reader settings sent inline) and, for the
 * commit, the per line choices of the user. `parser_config` and `overrides` may arrive as JSON text (multipart upload).
 */
final class ImportStatementRequest extends FormRequest
{
    use BankImportRules;

    public function authorize(): bool
    {
        return true;
    }

    protected function prepareForValidation(): void
    {
        $this->decodeJsonFields(['parser_config', 'overrides']);
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'file' => ['required', 'file', 'max:20480', 'extensions:mt940,sta,940,swi,mt942,bai,bai2,ofx,qfx,qif,csv,tsv,txt,xlsx,xls,ods'],
            'bank_account_id' => ['required', 'uuid', $this->inTenant('bank_accounts')],
            'profile_id' => ['nullable', 'uuid', $this->profileRef()],
            'format' => ['nullable', Rule::in(['auto', ...FileFormat::values()])],
            'parser_config' => ['nullable', 'array'],
            ...$this->parserConfigRules('parser_config'),
            'balance_tolerance' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'allow_balance_discrepancy' => ['nullable', 'boolean'],
            'allow_account_mismatch' => ['nullable', 'boolean'],
            'overrides' => ['nullable', 'array', 'max:20000'],
            'overrides.*.line_number' => ['required_with:overrides', 'integer', 'min:1'],
            'overrides.*.posting_mode' => ['nullable', Rule::enum(PostingMode::class)],
            'overrides.*.target_gl_account_id' => ['nullable', 'uuid', $this->ledgerAccount()],
            'overrides.*.remember' => ['nullable', 'boolean'],
            'overrides.*.rule' => ['nullable', 'array'],
            'overrides.*.rule.name' => ['nullable', 'string', 'max:160'],
            'overrides.*.rule.match_field' => ['required_with:overrides.*.rule', Rule::enum(MatchField::class)],
            'overrides.*.rule.pattern' => ['required_with:overrides.*.rule', 'string', 'max:500'],
            'overrides.*.rule.action_type' => ['required_with:overrides.*.rule', Rule::enum(RuleActionType::class)],
            'overrides.*.rule.extraction_group' => ['nullable', 'string', 'max:60'],
            'overrides.*.rule.target_gl_account_id' => ['nullable', 'uuid', $this->ledgerAccount()],
        ];
    }

    /**
     * Per line choices keyed by line number.
     *
     * @return array<int, array<string, mixed>>
     */
    public function overridesByLine(): array
    {
        $map = [];

        foreach ((array) $this->input('overrides', []) as $override) {
            $map[(int) $override['line_number']] = $override;
        }

        return $map;
    }

    /**
     * @return array<string, mixed>
     */
    public function parserConfig(): array
    {
        return (array) $this->input('parser_config', []);
    }

    public function formatHint(): ?FileFormat
    {
        $format = (string) $this->input('format', 'auto');

        return $format === 'auto' || $format === '' ? null : FileFormat::from($format);
    }

    public function tolerance(): string
    {
        return number_format((float) $this->input('balance_tolerance', 0), 2, '.', '');
    }
}
