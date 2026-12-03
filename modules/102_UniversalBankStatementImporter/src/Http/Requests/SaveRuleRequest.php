<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Requests;

use Closure;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\UniversalBankStatementImporter\Domain\Enums\MatchField;
use Modules\UniversalBankStatementImporter\Domain\Enums\RuleActionType;
use Modules\UniversalBankStatementImporter\Domain\Support\SafeRegex;
use Modules\UniversalBankStatementImporter\Http\Requests\Concerns\BankImportRules;

/**
 * Create or change a regex rule. The pattern is validated as PCRE (without delimiters, always case-insensitive and Unicode aware).
 */
final class SaveRuleRequest extends FormRequest
{
    use BankImportRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'bank_import_profile_id' => ['nullable', 'uuid', $this->inTenant('bank_import_profiles')],
            'priority' => ['nullable', 'integer', 'min:0', 'max:100000'],
            'name' => [$required, 'string', 'max:160'],
            'is_active' => ['nullable', 'boolean'],
            'stop_on_match' => ['nullable', 'boolean'],
            'match_field' => [$required, Rule::enum(MatchField::class)],
            'pattern' => [$required, 'string', 'max:'.SafeRegex::MAX_PATTERN_LENGTH, static function (string $attribute, mixed $value, Closure $fail): void {
                if (is_string($value) && ! SafeRegex::isValid($value)) {
                    $fail(__('bank_statement_import.errors.regex_invalid'));
                }
            }],
            'conditions' => ['nullable', 'array'],
            'conditions.direction' => ['nullable', Rule::in(['credit', 'debit', 'any'])],
            'conditions.min_amount' => ['nullable', 'numeric', 'min:0'],
            'conditions.max_amount' => ['nullable', 'numeric', 'min:0'],
            'conditions.currency' => ['nullable', 'string', 'size:3'],
            'action_type' => [$required, Rule::enum(RuleActionType::class)],
            'extraction_group' => ['nullable', 'string', 'max:60', 'regex:/^[A-Za-z0-9_]+$/'],
            'target_gl_account_id' => ['nullable', 'uuid', $this->ledgerAccount()],
            'tax_code_id' => ['nullable', 'uuid', Rule::exists('vat_codes', 'id')],
            'booking_template' => ['nullable', 'array'],
            'booking_template.category' => ['nullable', Rule::in(['bank_expense'])],
            'booking_template.description' => ['nullable', 'string', 'max:255'],
        ];
    }
}
