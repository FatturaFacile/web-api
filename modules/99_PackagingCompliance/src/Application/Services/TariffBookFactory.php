<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Services;

use Modules\PackagingCompliance\Domain\Enums\TariffBasis;
use Modules\PackagingCompliance\Domain\Enums\TariffScheme;
use Modules\PackagingCompliance\Domain\ValueObjects\TariffBook;
use Modules\PackagingCompliance\Domain\ValueObjects\TariffRate;
use Modules\PackagingCompliance\Models\PackagingTariff;

/**
 * Builds the tariff book valid on a document date: the version in force on that date, the company tariffs overriding the global reference ones.
 */
final class TariffBookFactory
{
    public function forDate(string $date): TariffBook
    {
        $rows = PackagingTariff::query()
            ->whereDate('valid_from', '<=', $date)
            ->where(static fn ($query) => $query->whereNull('valid_to')->orWhereDate('valid_to', '>=', $date))
            ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 0 ELSE 1 END')
            ->orderBy('valid_from')
            ->get();

        $rates = [];

        foreach ($rows as $row) {
            $rates[] = new TariffRate(
                (string) $row->id,
                TariffScheme::from($row->scheme),
                $row->tariff_code,
                TariffBasis::from($row->basis),
                $row->rate_per_ton === null ? null : (string) $row->rate_per_ton,
                $row->rate_per_kg === null ? null : (string) $row->rate_per_kg,
                $row->rate_per_unit === null ? null : (string) $row->rate_per_unit,
                $row->currency,
            );
        }

        return new TariffBook($rates);
    }
}
