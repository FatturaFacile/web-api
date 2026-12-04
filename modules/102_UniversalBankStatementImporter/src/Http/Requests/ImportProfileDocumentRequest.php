<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Enums\MatchField;
use Modules\UniversalBankStatementImporter\Domain\Enums\ProviderType;
use Modules\UniversalBankStatementImporter\Domain\Enums\RuleActionType;
use Modules\UniversalBankStatementImporter\Http\Requests\Concerns\BankImportRules;

/**
 * A profile exported by the engine (profile + rules) to create in this company.
 */
final class ImportProfileDocumentRequest extends FormRequest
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
            'version' => ['required', 'integer', 'in:1'],
            'profile' => ['required', 'array'],
            'profile.code' => ['nullable', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.-]+$/'],
            'profile.name' => ['required', 'string', 'max:160'],
            'profile.description' => ['nullable', 'string', 'max:2000'],
            'profile.provider_type' => ['required', Rule::enum(ProviderType::class)],
            'profile.file_format' => ['required', Rule::enum(FileFormat::class)],
            'profile.parser_config' => ['required', 'array'],
            ...$this->parserConfigRules('profile.parser_config'),
            'rules' => ['nullable', 'array', 'max:500'],
            'rules.*.name' => ['required', 'string', 'max:160'],
            'rules.*.priority' => ['nullable', 'integer', 'min:0', 'max:100000'],
            'rules.*.is_active' => ['nullable', 'boolean'],
            'rules.*.stop_on_match' => ['nullable', 'boolean'],
            'rules.*.match_field' => ['required', Rule::enum(MatchField::class)],
            'rules.*.pattern' => ['required', 'string', 'max:500'],
            'rules.*.conditions' => ['nullable', 'array'],
            'rules.*.action_type' => ['required', Rule::enum(RuleActionType::class)],
            'rules.*.extraction_group' => ['nullable', 'string', 'max:60'],
            'rules.*.booking_template' => ['nullable', 'array'],
        ];
    }
}
