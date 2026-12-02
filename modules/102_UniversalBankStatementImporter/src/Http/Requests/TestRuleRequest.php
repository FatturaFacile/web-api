<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\UniversalBankStatementImporter\Application\Services\RegexTesterService;
use Modules\UniversalBankStatementImporter\Domain\Enums\MatchField;
use Modules\UniversalBankStatementImporter\Domain\Enums\RuleActionType;
use Modules\UniversalBankStatementImporter\Http\Requests\Concerns\BankImportRules;

/**
 * Live regex tester: a draft rule and sample lines. An invalid pattern is not a validation error here: the tester answers it (valid = false) so the
 * editor can show it while the user types.
 */
final class TestRuleRequest extends FormRequest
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
        return [
            'rule' => ['required', 'array'],
            'rule.match_field' => ['required', Rule::enum(MatchField::class)],
            'rule.pattern' => ['required', 'string', 'max:2000'],
            'rule.action_type' => ['required', Rule::enum(RuleActionType::class)],
            'rule.extraction_group' => ['nullable', 'string', 'max:60'],
            'rule.conditions' => ['nullable', 'array'],
            'rule.target_gl_account_id' => ['nullable', 'uuid', $this->ledgerAccount()],
            'rule.booking_template' => ['nullable', 'array'],
            'samples' => ['required', 'array', 'min:1', 'max:'.RegexTesterService::MAX_SAMPLES],
            'samples.*.index' => ['nullable', 'integer', 'min:0'],
            'samples.*.description' => ['nullable', 'string', 'max:4000'],
            'samples.*.reference' => ['nullable', 'string', 'max:500'],
            'samples.*.counterparty_name' => ['nullable', 'string', 'max:255'],
            'samples.*.counterparty_iban' => ['nullable', 'string', 'max:34'],
            'samples.*.amount' => ['nullable', 'numeric'],
            'samples.*.currency' => ['nullable', 'string', 'size:3'],
        ];
    }
}
