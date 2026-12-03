<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AiGovernance\Domain\Enums\FeatureCode;

/**
 * Create or change a monthly token and cost budget (company, department, user or feature).
 */
final class SaveBudgetRequest extends FormRequest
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
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'user_id' => ['sometimes', 'nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $tenantId)],
            'department_id' => ['sometimes', 'nullable', 'uuid'],
            'feature_code' => ['sometimes', Rule::in(FeatureCode::budgetValues())],
            'currency' => [$this->isMethod('POST') ? 'required' : 'sometimes', Rule::in(['CHF', 'EUR'])],
            'monthly_token_limit' => ['sometimes', 'nullable', 'integer', 'min:0', 'max:100000000000'],
            'monthly_cost_limit' => ['sometimes', 'nullable', 'numeric', 'min:0', 'max:100000000'],
            'alert_threshold_percent' => ['sometimes', 'integer', 'min:1', 'max:100'],
            'hard_cap_enabled' => ['sometimes', 'boolean'],
        ];
    }

    /**
     * @return array<int, callable>
     */
    public function after(): array
    {
        return [function ($validator): void {
            if ($this->isMethod('POST') && $this->input('monthly_token_limit') === null && $this->input('monthly_cost_limit') === null) {
                $validator->errors()->add('monthly_token_limit', 'a_limit_is_required');
            }
        }];
    }
}
