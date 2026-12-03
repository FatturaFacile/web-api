<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\TransferPricing\Domain\Enums\CenterType;
use Modules\TransferPricing\Domain\Enums\InternalPricingRule;

/**
 * Create or change a responsibility center.
 */
final class SaveResponsibilityCenterRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'parent_id' => ['nullable', 'uuid'],
            'company_id' => ['nullable', 'uuid'],
            'analytical_cost_center_id' => ['nullable', 'uuid'],
            'code' => [$required, 'string', 'max:40', Rule::unique('rc_responsibility_centers', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))],
            'name' => [$required, 'string', 'max:160'],
            'description' => ['nullable', 'string', 'max:5000'],
            'center_type' => [$required, Rule::enum(CenterType::class)],
            'manager_user_id' => ['nullable', 'uuid'],
            'manager_name' => ['nullable', 'string', 'max:160'],
            'currency' => ['nullable', Rule::in(['CHF', 'EUR'])],
            'invested_capital' => ['nullable', 'numeric', 'min:0', 'max:999999999999'],
            'internal_transfer_pricing_rule' => ['nullable', Rule::enum(InternalPricingRule::class)],
            'internal_markup_pct' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'is_active' => ['nullable', 'boolean'],
            'valid_from' => ['nullable', 'date'],
            'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'],
        ];
    }
}
