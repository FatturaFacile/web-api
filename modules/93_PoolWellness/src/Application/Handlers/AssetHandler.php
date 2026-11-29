<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Carbon;
use Modules\PoolWellness\Domain\Exceptions\PoolWellnessException;
use Modules\PoolWellness\Models\Installation;
use Modules\PoolWellness\Models\TechnicalRoomAsset;

/**
 * Writes of the technical room assets: the next maintenance and replacement dates follow from the intervals when they are not given.
 */
final class AssetHandler
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws PoolWellnessException installation_not_found
     */
    public function create(string $installationId, array $data): TechnicalRoomAsset
    {
        Installation::query()->find($installationId) ?? throw PoolWellnessException::because('installation_not_found', [], 404);

        return TechnicalRoomAsset::query()->create($this->dates($data) + ['tenant_id' => (string) $this->tenantContext->getTenantId(), 'installation_id' => $installationId]);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws PoolWellnessException asset_not_found
     */
    public function update(string $id, array $data): TechnicalRoomAsset
    {
        $asset = TechnicalRoomAsset::query()->find($id) ?? throw PoolWellnessException::because('asset_not_found', [], 404);
        $asset->update($this->dates($data));

        return $asset->refresh();
    }

    /**
     * @throws PoolWellnessException asset_not_found
     */
    public function delete(string $id): void
    {
        (TechnicalRoomAsset::query()->find($id) ?? throw PoolWellnessException::because('asset_not_found', [], 404))->delete();
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function dates(array $data): array
    {
        $installed = empty($data['installed_on']) ? null : Carbon::parse((string) $data['installed_on']);

        if (empty($data['next_maintenance_due']) && ! empty($data['maintenance_interval_months'])) {
            $data['next_maintenance_due'] = ($installed ?? now())->copy()->addMonths((int) $data['maintenance_interval_months'])->toDateString();
        }

        if (empty($data['replacement_due_on']) && ! empty($data['replacement_interval_months']) && $installed !== null) {
            $data['replacement_due_on'] = $installed->copy()->addMonths((int) $data['replacement_interval_months'])->toDateString();
        }

        return $data;
    }
}
