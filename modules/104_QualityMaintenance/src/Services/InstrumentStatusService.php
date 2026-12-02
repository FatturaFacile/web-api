<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\Quality\Models\QmsInstrument;

/**
 * Calibration status of the measuring instruments of the quality module, reusing QmsInstrument::calibrationStatus():
 * calibrated (valid), due_soon (due within QmsInstrument::DueSoonDays days), overdue (due date past or never calibrated) and out_of_service (quarantined
 * or retired). The instruments themselves and their calibrations stay in the /api/v1/quality endpoints.
 */
final readonly class InstrumentStatusService
{
    public const array Statuses = ['calibrated', 'due_soon', 'overdue', 'out_of_service'];

    /**
     * @param  array<string, mixed>  $filters
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = QmsInstrument::query();
        $today = now()->toDateString();
        $soon = now()->addDays(QmsInstrument::DueSoonDays)->toDateString();

        match ($filters['status'] ?? null) {
            'out_of_service' => $query->where('status', '!=', 'active'),
            'overdue' => $query->where('status', 'active')->where(static fn ($inner) => $inner->whereNull('next_due_on')->orWhereDate('next_due_on', '<', $today)),
            'due_soon' => $query->where('status', 'active')->whereDate('next_due_on', '>=', $today)->whereDate('next_due_on', '<=', $soon),
            'calibrated' => $query->where('status', 'active')->whereDate('next_due_on', '>', $soon),
            default => null,
        };

        if (! empty($filters['q'])) {
            $term = '%'.mb_strtolower((string) $filters['q']).'%';
            $query->where(static fn ($inner) => $inner->whereRaw('LOWER(code) LIKE ?', [$term])->orWhereRaw('LOWER(name) LIKE ?', [$term]));
        }

        return $query->orderByRaw('CASE WHEN next_due_on IS NULL THEN 0 ELSE 1 END')->orderBy('next_due_on')->orderBy('code')->paginate($perPage);
    }

    public function statusOf(QmsInstrument $instrument): string
    {
        return match ($instrument->calibrationStatus()) {
            'valid' => 'calibrated',
            'due_soon' => 'due_soon',
            'overdue' => 'overdue',
            default => 'out_of_service',
        };
    }

    public function daysToDue(QmsInstrument $instrument): ?int
    {
        return $instrument->next_due_on === null ? null : (int) now()->startOfDay()->diffInDays($instrument->next_due_on->copy()->startOfDay(), false);
    }
}
