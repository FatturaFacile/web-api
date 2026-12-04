<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use Modules\WorkshopTireShop\Domain\Contracts\WorkshopBayGateway;
use Modules\WorkshopTireShop\Domain\Enums\BayType;
use Modules\WorkshopTireShop\Domain\Exceptions\WorkshopTireShopException;
use Modules\WorkshopTireShop\Models\BayProfile;

/**
 * Bays of the vertical: the bay itself stays in the workshop module (workshop_bays); the vertical adds the bay type (mechanic, alignment, tire change), the
 * capacity and the planner colour in a profile.
 */
final readonly class BayService
{
    public function __construct(private WorkshopBayGateway $bays)
    {
    }

    /**
     * @return list<array{id: string, code: string, name: string, is_active: bool, bay_type: string, capacity: int, color: string|null, sort_order: int}>
     */
    public function all(): array
    {
        $profiles = BayProfile::query()->get()->keyBy('bay_id');
        $rows = array_map(fn (array $bay): array => $this->row($bay, $profiles->get($bay['id'])), $this->bays->bays());

        usort($rows, static fn (array $a, array $b): int => [$a['sort_order'], $a['code']] <=> [$b['sort_order'], $b['code']]);

        return $rows;
    }

    /**
     * @param  array<string, mixed>  $data  code, name, bay_type, capacity, color, sort_order
     * @return array{id: string, code: string, name: string, is_active: bool, bay_type: string, capacity: int, color: string|null, sort_order: int}
     */
    public function create(array $data): array
    {
        $code = strtoupper(trim((string) $data['code']));

        foreach ($this->bays->bays() as $bay) {
            if ($bay['code'] === $code) {
                throw WorkshopTireShopException::because('bay_code_taken', ['code' => $code]);
            }
        }

        $bay = $this->bays->create($code, (string) $data['name']);
        $profile = new BayProfile;
        $profile->fill([
            'bay_id' => $bay['id'], 'bay_type' => $data['bay_type'] ?? BayType::MECHANIC->value, 'capacity' => (int) ($data['capacity'] ?? 1),
            'color' => $data['color'] ?? null, 'sort_order' => (int) ($data['sort_order'] ?? 0),
        ]);
        $profile->save();

        return $this->row($bay, $profile);
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array{id: string, code: string, name: string, is_active: bool, bay_type: string, capacity: int, color: string|null, sort_order: int}
     */
    public function update(string $bayId, array $data): array
    {
        $bay = $this->bays->find($bayId) ?? throw WorkshopTireShopException::because('bay_not_found', [], 404);

        $this->bays->rename($bayId, (string) ($data['name'] ?? $bay['name']), (bool) ($data['is_active'] ?? $bay['is_active']));

        $profile = BayProfile::query()->where('bay_id', $bayId)->first() ?? new BayProfile(['bay_id' => $bayId]);
        $profile->fill(array_filter([
            'bay_type' => $data['bay_type'] ?? null,
            'capacity' => isset($data['capacity']) ? (int) $data['capacity'] : null,
            'sort_order' => isset($data['sort_order']) ? (int) $data['sort_order'] : null,
        ], static fn (mixed $value): bool => $value !== null));

        if (array_key_exists('color', $data)) {
            $profile->color = $data['color'];
        }

        $profile->save();

        return $this->row($this->bays->find($bayId) ?? $bay, $profile);
    }

    /**
     * @param  array{id: string, code: string, name: string, is_active: bool}  $bay
     * @return array{id: string, code: string, name: string, is_active: bool, bay_type: string, capacity: int, color: string|null, sort_order: int}
     */
    private function row(array $bay, ?BayProfile $profile): array
    {
        return $bay + [
            'bay_type' => ($profile?->bay_type ?? BayType::MECHANIC)->value, 'capacity' => (int) ($profile?->capacity ?? 1),
            'color' => $profile?->color, 'sort_order' => (int) ($profile?->sort_order ?? 0),
        ];
    }
}
