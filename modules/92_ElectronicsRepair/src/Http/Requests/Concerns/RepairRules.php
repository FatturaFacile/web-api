<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;
use Illuminate\Validation\Rules\Unique;

/**
 * Shared validation building blocks of the repair requests: references and unique values stay inside the active company.
 */
trait RepairRules
{
    protected function tenantId(): ?string
    {
        return app(TenantContext::class)->getTenantId();
    }

    protected function inTenant(string $table): Exists
    {
        return Rule::exists($table, 'id')->where('tenant_id', $this->tenantId());
    }

    protected function uniqueInTenant(string $table, string $column, ?string $ignoreId = null): Unique
    {
        $rule = Rule::unique($table, $column)->where('tenant_id', $this->tenantId())->whereNull('deleted_at');

        return $ignoreId === null ? $rule : $rule->ignore($ignoreId);
    }
}
