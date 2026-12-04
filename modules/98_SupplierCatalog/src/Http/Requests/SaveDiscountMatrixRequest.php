<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierCatalog\Domain\Enums\DiscountRuleType;

/**
 * Create or change a discount rule of a supplier.
 */
final class SaveDiscountMatrixRequest extends FormRequest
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
        $create = $this->isMethod('POST');
        $required = $create ? 'required' : 'sometimes';
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'supplier_id' => [$create ? 'required' : 'prohibited', 'uuid', Rule::exists('suppliers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'rule_type' => [$required, Rule::enum(DiscountRuleType::class)],
            'code' => [$required, 'string', 'max:60'],
            'description' => ['nullable', 'string', 'max:255'],
            'discount_1' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'discount_2' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'discount_3' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'net_override_price' => ['nullable', 'numeric', 'min:0'],
            'multiplier_override' => ['nullable', 'integer', Rule::in([1, 10, 100, 1000])],
            'valid_from' => ['nullable', 'date'],
            'valid_until' => ['nullable', 'date', 'after_or_equal:valid_from'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
