<?php

declare(strict_types=1);

namespace Modules\Transportation\Services;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Validation\ValidationException;
use Modules\Transportation\Models\TmsTariffSurcharge;
use Modules\Transportation\Models\TmsTariffTable;

/**
 * Typed surcharges of a carrier (adr, tail_lift, island, toll, fuel, other), a percent of the base amount or a fixed amount, optionally limited to one
 * tariff table of the same carrier.
 */
final class TariffSurchargeService extends TransportationCrudService
{
    protected function modelClass(): string
    {
        return TmsTariffSurcharge::class;
    }

    protected function prepare(string $tenantId, array $data, ?Model $existing): array
    {
        $merged = [...($existing?->only(['carrier_id', 'tariff_table_id', 'calc_mode', 'value']) ?? []), ...$data];

        if (($merged['tariff_table_id'] ?? null) !== null) {
            $table = TmsTariffTable::query()->where('tenant_id', $tenantId)->find($merged['tariff_table_id']);

            if ($table === null || $table->carrier_id !== $merged['carrier_id']) {
                throw ValidationException::withMessages(['tariff_table_id' => [__('transportation_errors.surcharge.table_other_carrier')]]);
            }
        }

        if (($merged['calc_mode'] ?? TmsTariffSurcharge::Fixed) === TmsTariffSurcharge::Percent && bccomp((string) ($merged['value'] ?? '0'), '100', 4) > 0) {
            throw ValidationException::withMessages(['value' => [__('transportation_errors.surcharge.percent_range')]]);
        }

        return $data;
    }
}
