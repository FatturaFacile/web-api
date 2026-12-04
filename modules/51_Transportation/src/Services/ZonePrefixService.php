<?php

declare(strict_types=1);

namespace Modules\Transportation\Services;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\Transportation\Models\TmsZone;
use Modules\Transportation\Models\TmsZonePrefix;

/**
 * Postcode prefixes of the zones of a company. The prefix is stored in upper case without spaces and dashes and is unique per country inside the company;
 * the country of the prefix is the one of its zone.
 */
final class ZonePrefixService extends TransportationCrudService
{
    protected function modelClass(): string
    {
        return TmsZonePrefix::class;
    }

    protected function prepare(string $tenantId, array $data, ?Model $existing): array
    {
        $zoneId = (string) ($data['zone_id'] ?? $existing?->getAttribute('zone_id'));
        $zone = TmsZone::query()->where('tenant_id', $tenantId)->findOrFail($zoneId);

        $prefix = isset($data['postcode_prefix'])
            ? Str::upper((string) preg_replace('/[\s-]+/', '', (string) $data['postcode_prefix']))
            : (string) $existing?->getAttribute('postcode_prefix');

        $clash = TmsZonePrefix::query()
            ->where('tenant_id', $tenantId)
            ->where('country', $zone->country)
            ->where('postcode_prefix', $prefix)
            ->when($existing !== null, static fn ($query) => $query->where('id', '!=', $existing?->getKey()))
            ->exists();

        if ($clash) {
            throw ValidationException::withMessages(['postcode_prefix' => [__('transportation_errors.zone.prefix_exists', ['prefix' => $prefix])]]);
        }

        return [...$data, 'zone_id' => $zone->id, 'country' => $zone->country, 'postcode_prefix' => $prefix];
    }
}
