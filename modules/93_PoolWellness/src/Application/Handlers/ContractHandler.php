<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\PoolWellness\Application\Services\NumberGenerator;
use Modules\PoolWellness\Domain\Enums\ContractType;
use Modules\PoolWellness\Domain\Exceptions\PoolWellnessException;
use Modules\PoolWellness\Models\Installation;
use Modules\PoolWellness\Models\SeasonalContract;

/**
 * Writes of the seasonal contracts: number, currency and VAT of the country of the installation, customer of the installation, and the rule that a
 * fixed price all-inclusive contract includes the chemicals.
 */
final class ContractHandler
{
    public function __construct(private readonly TenantContext $tenantContext, private readonly NumberGenerator $numbers) {}

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws PoolWellnessException installation_not_found
     */
    public function create(array $data): SeasonalContract
    {
        $installation = Installation::query()->find((string) $data['installation_id']) ?? throw PoolWellnessException::because('installation_not_found', [], 404);

        return DB::transaction(function () use ($data, $installation): SeasonalContract {
            [$number] = $this->numbers->next(SeasonalContract::class, 'PWC', (int) $data['season_year'], 4);

            return SeasonalContract::query()->create($this->attributes($data, $installation) + ['tenant_id' => (string) $this->tenantContext->getTenantId(), 'number' => $number]);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws PoolWellnessException contract_not_found, installation_not_found
     */
    public function update(string $id, array $data): SeasonalContract
    {
        $contract = SeasonalContract::query()->find($id) ?? throw PoolWellnessException::because('contract_not_found', [], 404);
        $installation = Installation::query()->find((string) $data['installation_id']) ?? throw PoolWellnessException::because('installation_not_found', [], 404);
        $contract->update($this->attributes($data, $installation));

        return $contract->refresh();
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data, Installation $installation): array
    {
        $data['customer_id'] ??= $installation->customer_id;
        $data['currency'] ??= config('pool_wellness.currency.'.$installation->country, 'EUR');
        $data['vat_rate'] ??= config('pool_wellness.vat.'.$installation->country, 0);
        $data['includes_opening'] = (bool) ($data['includes_opening'] ?? true);
        $data['includes_winterizing'] = (bool) ($data['includes_winterizing'] ?? true);
        $data['weekly_visits_count'] = (int) ($data['weekly_visits_count'] ?? 0);
        $data['visit_frequency'] ??= 'WEEKLY';
        $data['shock_treatments_included'] = (int) ($data['shock_treatments_included'] ?? 0);
        $data['chemicals_included'] = $data['contract_type'] === ContractType::FIXED_ALL_INCLUSIVE->value ? true : (bool) ($data['chemicals_included'] ?? false);
        $data['bills_extra_consumables'] = (bool) ($data['bills_extra_consumables'] ?? true);

        return $data;
    }
}
