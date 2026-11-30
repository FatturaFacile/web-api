<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;

/**
 * Shared validation building blocks of the MSP requests: references stay inside the active company.
 */
trait MspRules
{
    protected function tenantId(): ?string
    {
        return app(TenantContext::class)->getTenantId();
    }

    protected function inTenant(string $table): Exists
    {
        return Rule::exists($table, 'id')->where('tenant_id', $this->tenantId())->whereNull('deleted_at');
    }

    protected function required(): string
    {
        return $this->isMethod('POST') ? 'required' : 'sometimes';
    }
}
