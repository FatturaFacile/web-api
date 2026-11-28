<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;

/**
 * Shared validation building blocks of the equine requests: references stay inside the active company, enumerations come from the domain.
 */
trait EquineRules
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
     * @return array<string, array<int, mixed>>
     */
    protected function lamenessRules(string $prefix = 'lameness'): array
    {
        $max = (int) config('equine_vertical.lameness.max');

        return [
            $prefix => ['nullable', 'array'],
            $prefix.'.LF' => ['nullable', 'integer', 'between:0,'.$max],
            $prefix.'.RF' => ['nullable', 'integer', 'between:0,'.$max],
            $prefix.'.LH' => ['nullable', 'integer', 'between:0,'.$max],
            $prefix.'.RH' => ['nullable', 'integer', 'between:0,'.$max],
        ];
    }
}
