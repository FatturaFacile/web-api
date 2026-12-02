<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\UniversalBankStatementImporter\Http\Requests\Concerns\BankImportRules;

/**
 * Clone a profile (typically a system preset) into the company, optionally bound to a bank account.
 */
final class CloneProfileRequest extends FormRequest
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
            'name' => ['nullable', 'string', 'max:160'],
            'bank_account_id' => ['nullable', 'uuid', $this->inTenant('bank_accounts')],
        ];
    }
}
