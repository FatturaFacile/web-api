<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Queries;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Pagination\LengthAwarePaginator;
use Modules\EquineVertical\Domain\Enums\LotLocation;
use Modules\EquineVertical\Domain\Exceptions\EquineException;
use Modules\EquineVertical\Models\ClinicalVisit;
use Modules\EquineVertical\Models\FarrierLog;
use Modules\EquineVertical\Models\MedicationAdministration;
use Modules\EquineVertical\Models\MedicationLot;
use Modules\EquineVertical\Models\PatientDossier;
use Modules\EquineVertical\Models\PpeExam;
use Modules\EquineVertical\Models\ReproductionCycle;

/**
 * Reads of the clinical side: visits, the pre-purchase examinations, medication lots and administrations, the farrier schedule and the mare cycles.
 */
final class ClinicalQueries
{
    /**
     * @param  array<string, mixed>  $filters  dossier_id, visit_type
     * @return LengthAwarePaginator<int, ClinicalVisit>
     */
    public function visits(array $filters, int $perPage): LengthAwarePaginator
    {
        return ClinicalVisit::query()->with('ppe')
            ->when(! empty($filters['dossier_id']), static fn ($query) => $query->where('dossier_id', $filters['dossier_id']))
            ->when(! empty($filters['visit_type']), static fn ($query) => $query->where('visit_type', $filters['visit_type']))
            ->orderByDesc('visited_at')
            ->paginate($perPage);
    }

    /**
     * @throws EquineException visit_not_found
     */
    public function visit(string $id): ClinicalVisit
    {
        return ClinicalVisit::query()->with('ppe')->find($id) ?? throw EquineException::because('visit_not_found', [], 404);
    }

    /**
     * @throws EquineException ppe_not_found
     */
    public function ppe(string $id): PpeExam
    {
        return PpeExam::query()->find($id) ?? throw EquineException::because('ppe_not_found', [], 404);
    }

    /**
     * @return Collection<int, MedicationLot>
     */
    public function lots(?string $location): Collection
    {
        return MedicationLot::query()
            ->when($location !== null && LotLocation::tryFrom($location) !== null, static fn ($query) => $query->where('location_type', $location))
            ->orderBy('expires_on')->orderBy('product_name')
            ->get();
    }

    /**
     * @param  array<string, mixed>  $filters  dossier_id
     * @return LengthAwarePaginator<int, MedicationAdministration>
     */
    public function medications(array $filters, int $perPage): LengthAwarePaginator
    {
        return MedicationAdministration::query()
            ->when(! empty($filters['dossier_id']), static fn ($query) => $query->where('dossier_id', $filters['dossier_id']))
            ->orderByDesc('administered_at')
            ->paginate($perPage);
    }

    /**
     * The farrier cycle of every horse: last service, interval and the next due date with its status.
     *
     * @return list<array<string, mixed>>
     */
    public function farrierSchedule(): array
    {
        $today = now()->startOfDay();
        $rows = [];

        foreach (PatientDossier::query()->orderBy('next_farrier_due_date')->orderBy('name')->get() as $dossier) {
            $last = FarrierLog::query()->where('dossier_id', $dossier->id)->orderByDesc('performed_on')->orderByDesc('created_at')->first();
            $due = $dossier->next_farrier_due_date;
            $rows[] = [
                'dossier_id' => (string) $dossier->id,
                'dossier_name' => $dossier->name,
                'next_farrier_due_date' => $due?->toDateString(),
                'last_service_date' => $last?->performed_on->toDateString(),
                'last_service_type' => $last?->service_type->value,
                'interval_weeks' => $last?->interval_weeks,
                'status' => match (true) {
                    $due === null => 'MISSING',
                    $due->lt($today) => 'OVERDUE',
                    $due->lte($today->copy()->addDays((int) config('equine_vertical.compliance.due_soon_days'))) => 'DUE_SOON',
                    default => 'OK',
                },
            ];
        }

        return $rows;
    }

    /**
     * @return Collection<int, ReproductionCycle>
     */
    public function cycles(?string $mareId): Collection
    {
        return ReproductionCycle::query()->with(['mare', 'exams'])
            ->when($mareId !== null, static fn ($query) => $query->where('mare_dossier_id', $mareId))
            ->orderByDesc('season_year')->orderByDesc('created_at')
            ->get();
    }

    /**
     * @throws EquineException cycle_not_found
     */
    public function cycle(string $id): ReproductionCycle
    {
        return ReproductionCycle::query()->with(['mare', 'exams'])->find($id) ?? throw EquineException::because('cycle_not_found', [], 404);
    }
}
