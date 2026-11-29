<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use Illuminate\Support\Facades\DB;
use Modules\Wms\Models\PickingWave;
use Modules\Wms\Models\PickingWaveRule;
use Modules\Wms\Picking\Enums\PickingStrategy;

/**
 * Entry point of wave planning for the API: turns the request (typed filters and/or a saved rule) into criteria and
 * strategy, simulates the wave, or creates it and releases it at once when the request or the rule says so.
 */
final class PickingWavePlanningService
{
    public function __construct(
        private readonly WaveConsolidationService $consolidation,
        private readonly PickingWaveService $waves,
    ) {}

    /**
     * @param  array<string, mixed>  $data  validated request
     * @return array<string, mixed>
     */
    public function preview(string $tenantId, array $data): array
    {
        [$criteria, $strategy] = $this->resolve($tenantId, $data);

        return $this->consolidation->preview($tenantId, $criteria, $strategy, isset($data['cart_id']) ? (string) $data['cart_id'] : null);
    }

    /**
     * @param  array<string, mixed>  $data  validated request
     */
    public function create(string $tenantId, array $data, ?string $userId): PickingWave
    {
        return DB::transaction(function () use ($tenantId, $data, $userId): PickingWave {
            [$criteria, $strategy, $rule] = $this->resolve($tenantId, $data);

            $wave = $this->consolidation->generate($tenantId, $criteria, $strategy, [
                'rule_id' => $rule?->id,
                'cart_id' => $data['cart_id'] ?? null,
                'staging_bin_id' => $data['staging_bin_id'] ?? null,
                'assigned_user_id' => $data['assigned_user_id'] ?? null,
                'planned_start_at' => $data['planned_start_at'] ?? null,
                'notes' => $data['notes'] ?? null,
            ], $userId);

            $autoRelease = array_key_exists('auto_release', $data) && $data['auto_release'] !== null ? (bool) $data['auto_release'] : (bool) $rule?->auto_release;

            return $autoRelease ? $this->waves->release($wave) : $wave;
        });
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array{0: WaveCriteria, 1: PickingStrategy, 2: PickingWaveRule|null}
     */
    private function resolve(string $tenantId, array $data): array
    {
        $overrides = array_filter(array_diff_key($data, array_flip(['rule_id', 'strategy', 'cart_id', 'staging_bin_id', 'assigned_user_id', 'planned_start_at', 'notes', 'auto_release'])), static fn (mixed $value): bool => $value !== null);

        if (isset($data['rule_id'])) {
            $rule = PickingWaveRule::query()->where('tenant_id', $tenantId)->findOrFail((string) $data['rule_id']);
            $resolved = $this->consolidation->fromRule($tenantId, (string) $rule->id, $overrides);

            return [$resolved['criteria'], isset($data['strategy']) ? PickingStrategy::from((string) $data['strategy']) : $resolved['strategy'], $rule];
        }

        return [WaveCriteria::fromArray($overrides), PickingStrategy::from((string) ($data['strategy'] ?? PickingStrategy::Wave->value)), null];
    }
}
