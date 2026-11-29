<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;

/**
 * Shared validation building blocks of the notary requests: references stay inside the active company.
 */
trait NotaryRules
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
     * Rules of the data of a deed shared by the simulator and the dossier (scenario, cadastral data, mortgage, Swiss capital gain).
     *
     * @return array<string, array<int, mixed>>
     */
    protected function scenarioRules(): array
    {
        return [
            'canton' => ['nullable', 'string', Rule::in((array) config('notary_vertical.cantons'))],
            'prezzo_valore' => ['nullable', 'boolean'],
            'mortgage_amount' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'previous_home_tax_paid' => ['nullable', 'numeric', 'min:0', 'max:100000000'],
            'acquisition_price' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'investments' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'holding_years' => ['nullable', 'integer', 'min:0', 'max:100'],
            'client_is_withholding_agent' => ['nullable', 'boolean'],
        ];
    }
}
