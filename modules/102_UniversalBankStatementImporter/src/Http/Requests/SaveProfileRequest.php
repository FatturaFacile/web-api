<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Enums\ProviderType;
use Modules\UniversalBankStatementImporter\Http\Requests\Concerns\BankImportRules;

/**
 * Create or change an import profile (the reusable template of one bank, card or fintech export).
 */
final class SaveProfileRequest extends FormRequest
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
            'code' => [$required, 'string', 'max:60', 'regex:/^[A-Za-z0-9_.-]+$/'],
            'name' => [$required, 'string', 'max:160'],
            'description' => ['nullable', 'string', 'max:2000'],
            'provider_type' => [$required, Rule::enum(ProviderType::class)],
            'file_format' => [$required, Rule::enum(FileFormat::class)],
            'bank_account_id' => ['nullable', 'uuid', $this->inTenant('bank_accounts')],
            'is_active' => ['nullable', 'boolean'],
            'parser_config' => [$required, 'array'],
            ...$this->parserConfigRules('parser_config'),
        ];
    }
}
