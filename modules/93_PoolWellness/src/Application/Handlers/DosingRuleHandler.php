<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Modules\PoolWellness\Domain\Exceptions\PoolWellnessException;
use Modules\PoolWellness\Models\ChemicalDosingRule;

/**
 * Writes of the company dosing rules. The global reference rules (tenant_id null) are read-only; a company rule of the same target with a lower
 * priority number replaces them in the calculator.
 */
final class DosingRuleHandler
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data): ChemicalDosingRule
    {
        return ChemicalDosingRule::query()->create($this->attributes($data) + ['tenant_id' => (string) $this->tenantContext->getTenantId()]);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws PoolWellnessException rule_not_found, global_rule_read_only
     */
    public function update(string $id, array $data): ChemicalDosingRule
    {
        $rule = ChemicalDosingRule::query()->find($id) ?? throw PoolWellnessException::because('rule_not_found', [], 404);

        if ($rule->tenant_id === null) {
            throw PoolWellnessException::because('global_rule_read_only', [], 403);
        }

        $rule->update($this->attributes($data));

        return $rule->refresh();
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data): array
    {
        $data['priority'] = (int) ($data['priority'] ?? 100);
        $data['is_active'] = (bool) ($data['is_active'] ?? true);

        return $data;
    }
}
