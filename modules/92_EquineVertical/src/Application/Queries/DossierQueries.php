<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Queries;

use DateTimeImmutable;
use Illuminate\Pagination\LengthAwarePaginator;
use Modules\EquineVertical\Domain\Enums\ComplianceKey;
use Modules\EquineVertical\Domain\Enums\ComplianceStatus;
use Modules\EquineVertical\Domain\Enums\FoodChainStatus;
use Modules\EquineVertical\Domain\Exceptions\EquineException;
use Modules\EquineVertical\Domain\Services\ComplianceCalculator;
use Modules\EquineVertical\Models\BillableExpense;
use Modules\EquineVertical\Models\PatientDossier;

/**
 * Reads of the equine dossier: search, the 360 degree view and the compliance dashboard (vaccinations, Coggins, deworming, dentistry, farrier, antidoping).
 */
final class DossierQueries
{
    /** @var array<string, string> compliance key => dossier column */
    private const array DEADLINES = [
        'FEI_FLU' => 'next_fei_flu_due_date',
        'EHV' => 'next_ehv_due_date',
        'COGGINS' => 'next_coggins_due_date',
        'DEWORMING' => 'next_deworming_due_date',
        'DENTISTRY' => 'next_dentistry_due_date',
        'FARRIER' => 'next_farrier_due_date',
    ];

    public function __construct(private readonly ComplianceCalculator $compliance) {}

    /**
     * @param  array<string, mixed>  $filters  q (name, UELN or microchip), food_chain_status
     * @return LengthAwarePaginator<int, PatientDossier>
     */
    public function search(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = PatientDossier::query()->with(['shares.owner'])->orderBy('name');

        if (! empty($filters['q'])) {
            $term = '%'.mb_strtolower(trim((string) $filters['q'])).'%';
            $query->where(static function ($inner) use ($term): void {
                $inner->whereRaw('LOWER(name) LIKE ?', [$term])->orWhereRaw('LOWER(ueln_code) LIKE ?', [$term])->orWhereRaw('LOWER(microchip_code) LIKE ?', [$term]);
            });
        }

        if (! empty($filters['food_chain_status']) && FoodChainStatus::tryFrom((string) $filters['food_chain_status']) !== null) {
            $query->where('food_chain_status', $filters['food_chain_status']);
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws EquineException dossier_not_found
     */
    public function find(string $id): PatientDossier
    {
        return PatientDossier::query()->with(['shares.owner'])->find($id) ?? throw EquineException::because('dossier_not_found', [], 404);
    }

    /**
     * The 360 degree view: the dossier with visits, medications, farrier sessions, reproduction cycles and the unbilled total.
     *
     * @throws EquineException dossier_not_found
     */
    public function detail(string $id): PatientDossier
    {
        $dossier = PatientDossier::query()
            ->with(['shares.owner', 'visits.ppe', 'medications', 'farrierLogs', 'reproductionCycles.exams'])
            ->find($id) ?? throw EquineException::because('dossier_not_found', [], 404);

        $dossier->setAttribute('unbilled_total_net', number_format((float) BillableExpense::query()->where('dossier_id', $id)->whereNull('billed_at')->sum('amount_net'), 2, '.', ''));

        return $dossier;
    }

    /**
     * @return list<array{key: string, due_date: string|null, status: string, days_left: int|null}>
     */
    public function complianceOf(PatientDossier $dossier): array
    {
        $today = now()->startOfDay()->toDateTimeImmutable();
        $items = [];

        foreach (self::DEADLINES as $key => $column) {
            $due = $dossier->{$column};
            $state = $this->compliance->status($due === null ? null : new DateTimeImmutable($due->toDateString()), $today);
            $items[] = ['key' => ComplianceKey::from($key)->value, 'due_date' => $due?->toDateString(), 'status' => $state['status']->value, 'days_left' => $state['days_left']];
        }

        return $items;
    }

    /**
     * @return array{counts: array<string, int>, antidoping_blocked: list<array<string, mixed>>, items: list<array<string, mixed>>}
     */
    public function dashboard(): array
    {
        $counts = array_fill_keys(ComplianceStatus::values(), 0);
        $items = [];
        $blocked = [];

        foreach (PatientDossier::query()->orderBy('name')->get() as $dossier) {
            foreach ($this->complianceOf($dossier) as $item) {
                $counts[$item['status']]++;

                if ($item['status'] !== ComplianceStatus::OK->value) {
                    $items[] = ['dossier_id' => (string) $dossier->id, 'dossier_name' => $dossier->name] + $item;
                }
            }

            if ($dossier->antidoping_clearance_at !== null && $dossier->antidoping_clearance_at->isFuture()) {
                $blocked[] = ['dossier_id' => (string) $dossier->id, 'name' => $dossier->name, 'clearance_at' => $dossier->antidoping_clearance_at->toIso8601String()];
            }
        }

        usort($items, static fn (array $a, array $b): int => [$a['days_left'] ?? PHP_INT_MIN, $a['dossier_name']] <=> [$b['days_left'] ?? PHP_INT_MIN, $b['dossier_name']]);

        return ['counts' => $counts, 'antidoping_blocked' => $blocked, 'items' => $items];
    }
}
