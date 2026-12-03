<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\UniversalBankStatementImporter\Domain\Enums\MatchField;
use Modules\UniversalBankStatementImporter\Domain\Enums\PostingMode;
use Modules\UniversalBankStatementImporter\Domain\Enums\RuleActionType;
use Modules\UniversalBankStatementImporter\Http\Requests\Concerns\BankImportRules;

/**
 * Remember a choice made on an imported line as a rule of the profile (auto-learning). Either an explicit rule, or the posting choice the rule is derived from.
 */
final class LearnRuleRequest extends FormRequest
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
            'line_id' => ['required', 'uuid', $this->inTenant('imported_statement_lines')],
            'profile_id' => ['nullable', 'uuid', $this->profileRef()],
            'posting_mode' => ['nullable', Rule::enum(PostingMode::class)],
            'target_gl_account_id' => ['nullable', 'uuid', $this->ledgerAccount()],
            'rule' => ['nullable', 'array'],
            'rule.name' => ['nullable', 'string', 'max:160'],
            'rule.match_field' => ['required_with:rule', Rule::enum(MatchField::class)],
            'rule.pattern' => ['required_with:rule', 'string', 'max:500'],
            'rule.action_type' => ['required_with:rule', Rule::enum(RuleActionType::class)],
            'rule.extraction_group' => ['nullable', 'string', 'max:60'],
            'rule.target_gl_account_id' => ['nullable', 'uuid', $this->ledgerAccount()],
        ];
    }
}
