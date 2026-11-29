<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Application\Queries;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\NotaryVertical\Application\Services\LedgerService;
use Modules\NotaryVertical\Domain\Enums\DossierStatus;
use Modules\NotaryVertical\Domain\Enums\DueDiligenceStatus;
use Modules\NotaryVertical\Domain\Enums\MuiStatus;
use Modules\NotaryVertical\Models\DeedDossier;
use Modules\NotaryVertical\Models\MuiSubmission;
use Modules\NotaryVertical\Models\RepertoryEntry;

/**
 * Read models of the vertical: the repertory register and the notary desk dashboard (KPIs, upcoming stipulations, compliance alerts).
 */
final class NotaryQueries
{
    /** Days after the deed within which the MUI must be filed (reference value of the practice). */
    private const int MUI_DEADLINE_DAYS = 30;

    public function __construct(private readonly LedgerService $ledger) {}

    /**
     * @param  array<string, mixed>  $filters  series, year, month, notary_code, q, from, to
     * @return LengthAwarePaginator<int, RepertoryEntry>
     */
    public function repertory(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = RepertoryEntry::query()->orderByDesc('year')->orderBy('series')->orderByDesc('repertory_number');

        foreach (['series', 'year', 'notary_code'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, $filters[$field]);
            }
        }

        if (! empty($filters['from'])) {
            $query->whereDate('entry_date', '>=', (string) $filters['from']);
        }

        if (! empty($filters['to'])) {
            $query->whereDate('entry_date', '<=', (string) $filters['to']);
        }

        if (! empty($filters['q'])) {
            $term = '%'.mb_strtolower((string) $filters['q']).'%';
            $query->where(static function ($inner) use ($term): void {
                $inner->whereRaw('LOWER(parties_summary) LIKE ?', [$term])->orWhereRaw('LOWER(legal_nature) LIKE ?', [$term]);
            });
        }

        return $query->paginate($perPage);
    }

    /**
     * @return array<string, mixed>
     */
    public function dashboard(): array
    {
        $now = CarbonImmutable::now();
        $pendingMui = MuiSubmission::query()->whereIn('status', [MuiStatus::PENDING_GENERATION->value, MuiStatus::GENERATED->value, MuiStatus::TRANSMITTED->value, MuiStatus::REGISTERED->value])->count();
        $held = $this->ledger->heldBalanceCents();

        $upcoming = DeedDossier::query()
            ->whereIn('status', [DossierStatus::DUE_DILIGENCE->value, DossierStatus::READY_FOR_DEED->value])
            ->whereNotNull('stipulation_at')->where('stipulation_at', '>=', $now)
            ->orderBy('stipulation_at')->limit(10)->get();

        $amlAlerts = DeedDossier::query()
            ->whereNotIn('status', [DossierStatus::ARCHIVED->value])
            ->whereIn('aml_status', [DueDiligenceStatus::PENDING->value, DueDiligenceStatus::IN_PROGRESS->value, DueDiligenceStatus::ENHANCED_REQUIRED->value])
            ->orderBy('created_at')->limit(20)->get();

        $muiAlerts = [];

        foreach (DeedDossier::query()->whereIn('status', [DossierStatus::STIPULATED->value, DossierStatus::REGISTERED_MUI->value])->whereNotNull('stipulation_at')->get() as $dossier) {
            $submission = MuiSubmission::query()->where('dossier_id', $dossier->id)->orderByDesc('created_at')->first();

            if ($submission !== null && in_array($submission->status, [MuiStatus::REGISTERED, MuiStatus::TRANSCRIBED_CLEAN], true)) {
                continue;
            }

            $due = CarbonImmutable::parse($dossier->stipulation_at)->addDays(self::MUI_DEADLINE_DAYS);
            $muiAlerts[] = [
                'dossier_id' => (string) $dossier->id,
                'dossier_code' => $dossier->dossier_code,
                'due_date' => $due->toDateString(),
                'days_left' => (int) $now->startOfDay()->diffInDays($due->startOfDay(), false),
                'status' => $submission?->status->value ?? MuiStatus::PENDING_GENERATION->value,
            ];
        }

        usort($muiAlerts, static fn (array $a, array $b): int => $a['days_left'] <=> $b['days_left']);

        return [
            'kpis' => [
                'active_dossiers' => DeedDossier::query()->where('status', '!=', DossierStatus::ARCHIVED->value)->count(),
                'monthly_repertory_count' => RepertoryEntry::query()->whereBetween('entry_date', [$now->startOfMonth()->toDateString(), $now->endOfMonth()->toDateString()])->count(),
                'dedicated_account_balance' => $this->money($held),
                'pending_mui_filings' => $pendingMui,
                'unreleased_escrows' => $this->ledger->unreleasedEscrowCount(),
            ],
            'upcoming_stipulations' => $upcoming->map(static fn (DeedDossier $dossier): array => [
                'dossier_id' => (string) $dossier->id,
                'dossier_code' => $dossier->dossier_code,
                'category' => $dossier->category->value,
                'status' => $dossier->status->value,
                'stipulation_at' => $dossier->stipulation_at?->toIso8601String(),
            ])->all(),
            'alerts' => [
                'aml' => $amlAlerts->map(static fn (DeedDossier $dossier): array => [
                    'dossier_id' => (string) $dossier->id,
                    'dossier_code' => $dossier->dossier_code,
                    'aml_status' => $dossier->aml_status->value,
                    'aml_risk_level' => $dossier->aml_risk_level->value,
                ])->all(),
                'mui' => $muiAlerts,
            ],
        ];
    }

    private function money(int $cents): string
    {
        return ($cents < 0 ? '-' : '').intdiv(abs($cents), 100).'.'.str_pad((string) (abs($cents) % 100), 2, '0', STR_PAD_LEFT);
    }
}
