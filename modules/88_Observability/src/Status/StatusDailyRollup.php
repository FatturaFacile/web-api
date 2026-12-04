<?php

declare(strict_types=1);

namespace Modules\Observability\Status;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Observability\Domain\Enums\StatusComponent;
use Modules\Observability\Slo\SloCalculator;

/**
 * Keeps the per-day availability of every component (the uptime bars of the status page): today's row is recomputed on every evaluation, past days
 * stay as they were.
 */
final class StatusDailyRollup
{
    public function __construct(private readonly SloCalculator $slo) {}

    /**
     * @return int rows written
     */
    public function record(?Carbon $now = null): int
    {
        $now ??= now();
        $written = 0;

        foreach (StatusComponent::cases() as $component) {
            $availability = $this->slo->availability($component, $now->copy()->startOfDay(), $now);

            if ($availability === null) {
                continue;
            }

            $day = $now->toDateString();
            $existing = DB::table('observability_status_daily')->where('component', $component->value)->where('day', $day)->first();

            if ($existing === null) {
                DB::table('observability_status_daily')->insert([
                    'id' => (string) Str::uuid7(),
                    'tenant_id' => null,
                    'component' => $component->value,
                    'day' => $day,
                    'availability' => round($availability, 3),
                    'created_at' => $now,
                    'updated_at' => $now,
                ]);
            } else {
                DB::table('observability_status_daily')->where('id', $existing->id)->update(['availability' => round($availability, 3), 'updated_at' => $now]);
            }

            $written++;
        }

        return $written;
    }
}
