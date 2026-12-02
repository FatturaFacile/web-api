<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * The ledger account of a posting role of the portfolio.
 */
final class AccountDefaultRequest extends FormRequest
{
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
            'account_code' => ['required', 'string', 'max:20'],
            'account_name' => ['required', 'string', 'max:120'],
            'account_type' => ['required', Rule::in(['asset', 'liability', 'expense', 'revenue'])],
            'normal_balance' => ['required', Rule::in(['debit', 'credit'])],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
