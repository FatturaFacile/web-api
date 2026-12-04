<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierPortal\SelfBilling\Enums\AgreementStatus;
use Modules\SupplierPortal\SelfBilling\Enums\FiscalRegime;

/**
 * Filters of the list of agreements.
 */
final class AgreementListRequest extends FormRequest
{
    /**
     * Access is decided by the module.access middleware and the policy.
     */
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
            'status' => ['nullable', Rule::in(AgreementStatus::values())],
            'supplier_id' => ['nullable', 'uuid'],
            'fiscal_regime' => ['nullable', Rule::in(FiscalRegime::values())],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:100'],
        ];
    }
}
