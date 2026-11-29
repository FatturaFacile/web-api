<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Extraction;

use DateTimeImmutable;
use Illuminate\Database\Query\Builder;
use Illuminate\Support\Facades\Schema;
use Modules\StatisticalSurveys\Domain\Enums\LineageKind;
use Modules\StatisticalSurveys\Domain\Enums\SourceDomain;
use Modules\StatisticalSurveys\Domain\Services\SurveyCatalog;

/**
 * Hospitality front desk for HESTA: guest arrivals (check-ins of the window, persons), overnight stays (nights of the window times persons, computed per
 * stay) by guest country of residence (criteria `country`: an ISO code of the reported markets or OTHER, which also takes the unknown country), and the
 * capacity: rooms, beds (maximum occupancy of the room types) and the bed nights available in the window.
 */
final class HospitalityExtractor extends AbstractExtractor
{
    public function domain(): SourceDomain
    {
        return SourceDomain::HOSPITALITY_FRONT_DESK;
    }

    protected function kind(ExtractionSpec $spec): LineageKind
    {
        return LineageKind::STAYS;
    }

    protected function columns(ExtractionSpec $spec): array
    {
        return match ($spec->metric()) {
            'arrivals', 'overnights' => [$this->col('reference'), $this->col('guest'), $this->col('country'), $this->col('check_in', 'date'), $this->col('check_out', 'date'), $this->col('persons', 'number'), $this->col('amount', 'number')],
            default => [$this->col('room'), $this->col('category'), $this->col('amount', 'number')],
        };
    }

    protected function computesInPhp(ExtractionSpec $spec): bool
    {
        return $spec->metric() === 'overnights';
    }

    protected function rowAmount(object $row, ExtractionSpec $spec): float
    {
        if ($spec->metric() !== 'overnights') {
            return (float) ($row->amount ?? 0);
        }

        $start = max(new DateTimeImmutable((string) $row->check_in), $spec->from);
        $end = min(new DateTimeImmutable((string) $row->check_out), $spec->to->modify('+1 day'));
        $nights = $end > $start ? (int) $start->diff($end)->days : 0;

        return (float) $nights * max(1, (int) ($row->persons ?? 1));
    }

    protected function query(ExtractionSpec $spec): ?Builder
    {
        if (! $this->hasTables(['hosp_stays', 'hosp_accommodations', 'hosp_room_types'])) {
            return null;
        }

        return match ($spec->metric()) {
            'arrivals' => $this->stays($spec, true),
            'overnights' => $this->stays($spec, false),
            'rooms' => $this->rooms($spec, '1'),
            'beds' => $this->rooms($spec, 'COALESCE(rt.max_occupancy, 2)'),
            'bed_nights' => $this->rooms($spec, 'COALESCE(rt.max_occupancy, 2) * '.$spec->days()),
            default => null,
        };
    }

    private function rooms(ExtractionSpec $spec, string $amount): Builder
    {
        return $this->table('hosp_accommodations', 'a', $spec)
            ->leftJoin('hosp_room_types as rt', 'rt.id', '=', 'a.room_type_id')
            ->selectRaw("a.id as id, a.id as subject_key, a.number as room, rt.name as category, {$amount} as amount");
    }

    private function stays(ExtractionSpec $spec, bool $arrivals): Builder
    {
        $country = Schema::hasColumn('hosp_stays', 'guest_country') ? "COALESCE(NULLIF(UPPER(st.guest_country), ''), 'XX')" : "'XX'";

        $query = $this->table('hosp_stays', 'st', $spec)
            ->whereIn('st.status', (array) config('statistical_surveys.stay_statuses'))
            ->selectRaw("st.id as id, st.id as subject_key, st.number as reference, st.guest_name as guest, {$country} as country, st.check_in_date as check_in, st.check_out_date as check_out, COALESCE(st.adults, 1) as persons, COALESCE(st.adults, 1) as amount");

        if ($arrivals) {
            $query->whereBetween('st.check_in_date', [$spec->fromDate(), $spec->toDate()]);
        } else {
            $query->where('st.check_in_date', '<=', $spec->toDate())->where('st.check_out_date', '>', $spec->fromDate());
        }

        $market = $spec->criterion('country');

        if (is_string($market)) {
            $listed = array_values(array_diff(SurveyCatalog::hestaCountries(), ['OTHER']));
            $marks = implode(',', array_fill(0, count($listed), '?'));
            $market === 'OTHER'
                ? $query->whereRaw("{$country} NOT IN ({$marks})", $listed)
                : $query->whereRaw("{$country} = ?", [$market]);
        }

        return $query;
    }
}
