<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;

/**
 * Tenant scoped rules shared by the portfolio requests.
 */
trait PortfolioRules
{
    protected function tenantId(): ?string
    {
        return app(TenantContext::class)->getTenantId();
    }

    protected function inTenant(string $table): Exists
    {
        return Rule::exists($table, 'id')->where('tenant_id', $this->tenantId());
    }

    /**
     * The rules the draft of a presentation list and its simulation share.
     *
     * @return array<string, mixed>
     */
    protected function listRules(): array
    {
        return [
            'company_bank_account_id' => ['required', 'uuid', $this->inTenant('bank_accounts')],
            'effect_ids' => ['required', 'array', 'min:1', 'max:500'],
            'effect_ids.*' => ['uuid', 'distinct', $this->inTenant('portfolio_effects')],
            'presentation_date' => ['nullable', 'date_format:Y-m-d'],
            'discount_rate_percentage' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'advance_percentage' => ['nullable', 'numeric', 'min:1', 'max:100'],
            'value_days' => ['nullable', 'integer', 'min:0', 'max:30'],
            'commission_percentage' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'commission_fixed_per_effect' => ['nullable', 'numeric', 'min:0', 'max:100000'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
