<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;
use Illuminate\Validation\Rules\Unique;

/**
 * Unique and exists rules scoped to the active company.
 */
trait TenantRules
{
    private function tenantId(): ?string
    {
        $id = app(TenantContext::class)->getTenantId();

        return $id === null ? null : (string) $id;
    }

    private function uniqueInTenant(string $table, string $column): Unique
    {
        return Rule::unique($table, $column)->where('tenant_id', $this->tenantId())->whereNull('deleted_at');
    }

    private function existsInTenant(string $table, string $column = 'id'): Exists
    {
        return Rule::exists($table, $column)->where('tenant_id', $this->tenantId());
    }
}
