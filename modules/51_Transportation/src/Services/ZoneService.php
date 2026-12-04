<?php

declare(strict_types=1);

namespace Modules\Transportation\Services;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\Transportation\Models\TmsTariffBand;
use Modules\Transportation\Models\TmsZone;

/**
 * Rating zones of a company. The code is stored in upper case; a zone that a tariff band of the company still names cannot be deleted. The global
 * reference zones (no tenant) are read only.
 */
final class ZoneService extends TransportationCrudService
{
    protected function modelClass(): string
    {
        return TmsZone::class;
    }

    protected function prepare(string $tenantId, array $data, ?Model $existing): array
    {
        if (isset($data['code'])) {
            $data['code'] = Str::upper(trim((string) $data['code']));
        }

        if (isset($data['country'])) {
            $data['country'] = Str::upper((string) $data['country']);
        }

        return $data;
    }

    protected function assertDeletable(Model $record): void
    {
        $code = (string) $record->getAttribute('code');
        $used = TmsTariffBand::query()
            ->where('tenant_id', $record->getAttribute('tenant_id'))
            ->where(static fn ($query) => $query->where('origin_zone', $code)->orWhere('destination_zone', $code))
            ->exists();

        if ($used) {
            throw ValidationException::withMessages(['id' => [__('transportation_errors.zone.in_use')]]);
        }

        $record->getRelationValue('prefixes')->each->delete();
    }
}
