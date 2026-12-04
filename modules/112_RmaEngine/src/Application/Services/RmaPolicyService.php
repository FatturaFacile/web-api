<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Services;

use Illuminate\Support\Facades\DB;
use Modules\RmaEngine\Models\RmaPolicy;

/**
 * Reads and writes the return policy of a legal entity (one policy per company and legal entity).
 */
final class RmaPolicyService
{
    /**
     * @return list<RmaPolicy>
     */
    public function all(string $tenantId): array
    {
        return RmaPolicy::query()->where('tenant_id', $tenantId)->orderBy('legal_entity_id')->get()->all();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function upsert(string $tenantId, array $data): RmaPolicy
    {
        return DB::transaction(function () use ($tenantId, $data): RmaPolicy {
            $policy = RmaPolicy::query()
                ->where('tenant_id', $tenantId)
                ->when(
                    ($data['legal_entity_id'] ?? null) === null,
                    static fn ($query) => $query->whereNull('legal_entity_id'),
                    static fn ($query) => $query->where('legal_entity_id', $data['legal_entity_id']),
                )
                ->first();

            $values = [
                'legal_entity_id' => $data['legal_entity_id'] ?? null,
                'fiscal_country' => $data['fiscal_country'],
                'return_window_days' => $data['return_window_days'],
                'warranty_months' => $data['warranty_months'],
                'restocking_fee_percent' => $data['restocking_fee_percent'],
                'default_carrier_code' => $data['default_carrier_code'] ?? null,
                'require_lot_match' => $data['require_lot_match'] ?? true,
                'is_active' => $data['is_active'] ?? true,
            ];

            if ($policy === null) {
                return RmaPolicy::create(['tenant_id' => $tenantId, ...$values]);
            }

            $policy->update($values);

            return $policy->refresh();
        });
    }
}
