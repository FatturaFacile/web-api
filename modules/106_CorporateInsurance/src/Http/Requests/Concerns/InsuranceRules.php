<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;
use Illuminate\Validation\Rules\Unique;

/**
 * Shared validation building blocks of the insurance requests: every reference and every unique value stays inside the active company.
 */
trait InsuranceRules
{
    protected function tenantId(): ?string
    {
        return app(TenantContext::class)->getTenantId();
    }

    protected function inTenant(string $table): Exists
    {
        return Rule::exists($table, 'id')->where('tenant_id', $this->tenantId())->whereNull('deleted_at');
    }

    protected function uniqueInTenant(string $table, string $column, ?string $ignoreId = null): Unique
    {
        return Rule::unique($table, $column)->where('tenant_id', $this->tenantId())->whereNull('deleted_at')->ignore($ignoreId);
    }

    protected function isCreate(): bool
    {
        return $this->isMethod('POST');
    }
}
