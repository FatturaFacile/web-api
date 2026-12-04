<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Http\Requests\Concerns;

use App\Services\Tenancy\TenantContext;
use Illuminate\Validation\Rule;
use Modules\MultiEchelonInventory\Domain\Services\AbcXyzClassifier;

/**
 * Rules shared by the requests of the optimization workspace.
 */
trait ValidatesOptimizationInput
{
    /**
     * A warehouse of the active company.
     *
     * @return list<mixed>
     */
    protected function warehouseRules(bool $nullable = true): array
    {
        return [$nullable ? 'nullable' : 'required', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())];
    }

    /**
     * Service levels per quadrant: percent between 50 and 99.99.
     *
     * @return array<string, mixed>
     */
    protected function serviceLevelRules(string $field = 'service_levels'): array
    {
        $rules = [$field => ['array']];
        foreach (AbcXyzClassifier::quadrants() as $quadrant) {
            $rules[$field.'.'.$quadrant] = ['sometimes', 'numeric', 'min:50', 'max:99.99'];
        }

        return $rules;
    }

    /**
     * @return array<string, mixed>
     */
    protected function pagingRules(): array
    {
        return [
            'page' => ['sometimes', 'integer', 'min:1'],
            'per_page' => ['sometimes', 'integer', 'min:1', 'max:200'],
            'search' => ['sometimes', 'nullable', 'string', 'max:100'],
        ];
    }
}
