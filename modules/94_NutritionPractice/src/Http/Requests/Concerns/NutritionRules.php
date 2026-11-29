<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Rules\Exists;

/**
 * Shared validation building blocks of the practice requests: references stay inside the active company (the food reference table also accepts the
 * global rows without company).
 */
trait NutritionRules
{
    protected function tenantId(): ?string
    {
        return app(TenantContext::class)->getTenantId();
    }

    protected function inTenant(string $table): Exists
    {
        return Rule::exists($table, 'id')->where('tenant_id', $this->tenantId());
    }

    protected function foodReference(): Exists
    {
        $tenantId = $this->tenantId();

        return Rule::exists('nutrition_food_references', 'id')->where(static fn ($query) => $query->whereNull('tenant_id')->orWhere('tenant_id', $tenantId));
    }
}
