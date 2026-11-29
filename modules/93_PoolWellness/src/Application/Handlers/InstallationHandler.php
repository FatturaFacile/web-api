<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\PoolWellness\Domain\Enums\VisitStatus;
use Modules\PoolWellness\Domain\Exceptions\PoolWellnessException;
use Modules\PoolWellness\Models\Installation;
use Modules\PoolWellness\Models\ServiceVisit;

/**
 * Writes of the technical registry of installations (code generation, defaults, delete guard).
 */
final class InstallationHandler
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data): Installation
    {
        return DB::transaction(function () use ($data): Installation {
            $data['code'] = ! empty($data['code']) ? $data['code'] : $this->nextCode();

            return Installation::query()->create($this->attributes($data) + ['tenant_id' => (string) $this->tenantContext->getTenantId()]);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws PoolWellnessException installation_not_found
     */
    public function update(string $id, array $data): Installation
    {
        $installation = Installation::query()->find($id) ?? throw PoolWellnessException::because('installation_not_found', [], 404);
        $data['code'] = ! empty($data['code']) ? $data['code'] : $installation->code;
        $installation->update($this->attributes($data));

        return $installation->refresh();
    }

    /**
     * @throws PoolWellnessException installation_not_found, installation_has_open_visits
     */
    public function delete(string $id): void
    {
        $installation = Installation::query()->find($id) ?? throw PoolWellnessException::because('installation_not_found', [], 404);

        if (ServiceVisit::query()->where('installation_id', $id)->where('status', VisitStatus::PLANNED->value)->exists()) {
            throw PoolWellnessException::because('installation_has_open_visits');
        }

        $installation->delete();
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data): array
    {
        foreach (['has_heat_pump', 'has_winter_cover', 'has_dosing_control_unit'] as $flag) {
            $data[$flag] = (bool) ($data[$flag] ?? false);
        }

        $data['is_active'] = (bool) ($data['is_active'] ?? true);
        $data['spa_features'] = array_values((array) ($data['spa_features'] ?? []));

        return $data;
    }

    private function nextCode(): string
    {
        $last = Installation::query()->withTrashed()->where('code', 'like', 'PI-%')->max('code');
        $sequence = is_string($last) ? (int) substr($last, 3) : 0;

        return 'PI-'.str_pad((string) ($sequence + 1), 5, '0', STR_PAD_LEFT);
    }
}
