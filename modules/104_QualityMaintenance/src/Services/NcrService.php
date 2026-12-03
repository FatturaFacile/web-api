<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\Quality\Models\QmsCapaAction;
use Modules\Quality\Models\QmsNonconformity;
use Modules\Quality\Services\NonconformityService;
use Modules\Quality\Services\QualityLedger;
use Modules\QualityMaintenance\Models\EightDNcrLink;
use Modules\QualityMaintenance\Models\EightDReport;
use Modules\QualityMaintenance\Models\Inspection;
use Modules\QualityMaintenance\Models\NcrDetail;
use Modules\QualityMaintenance\Services\Concerns\ScopedToTenant;
use Modules\QualityMaintenance\Services\Views\NcrView;

/**
 * Non-conformities of the quality-maintenance module. QmsNonconformity of the quality module stays the master record (its /api/v1/quality endpoints keep
 * working unchanged); qmc_ncr_details adds product, lot, quantities, defect code, containment disposition, costs, due date and extended_status.
 *
 * Status model: the base status (open, investigating, capa_in_progress, closed, cancelled) is authoritative for the life cycle and for closing. The extended
 * status only refines the open phases and is reported as effective_status:
 *  - closed and cancelled always come from the base status;
 *  - base capa_in_progress wins over the early extended statuses (draft, open, under_investigation, containment_applied), so a CAPA raised from any module
 *    moves the NCR forward; "verification" is the extended step while CAPA actions are being verified;
 *  - base investigating wins over draft and open (reported as under_investigation);
 *  - an NCR raised through the quality module (no details) maps open -> open, investigating -> under_investigation, capa_in_progress -> capa_in_progress.
 * The extended status is only changed here to draft, open, under_investigation, containment_applied or verification; closing and cancelling use the quality
 * endpoints or the 8D closure.
 */
final readonly class NcrService
{
    use ScopedToTenant;

    public function __construct(
        private NonconformityService $nonconformities,
        private QualityLedger $ledger,
        private EightDService $eightD,
        private QmcDictionary $dictionary,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = QmsNonconformity::query();

        foreach (['status', 'severity', 'source', 'owner_id'] as $column) {
            if (! empty($filters[$column])) {
                $query->where($column, $filters[$column]);
            }
        }

        if (! empty($filters['from'])) {
            $query->whereDate('detected_at', '>=', $filters['from']);
        }

        if (! empty($filters['to'])) {
            $query->whereDate('detected_at', '<=', $filters['to']);
        }

        if (! empty($filters['q'])) {
            $term = '%'.mb_strtolower((string) $filters['q']).'%';
            $query->where(static fn ($inner) => $inner->whereRaw('LOWER(number) LIKE ?', [$term])->orWhereRaw('LOWER(title) LIKE ?', [$term]));
        }

        $detailFilters = array_filter(['extended_status' => $filters['extended_status'] ?? null, 'product_id' => $filters['product_id'] ?? null, 'lot_number' => $filters['lot_number'] ?? null]);

        if ($detailFilters !== [] || ! empty($filters['overdue'])) {
            $details = NcrDetail::query()->select('ncr_id');

            foreach ($detailFilters as $column => $value) {
                $details->where($column, $value);
            }

            if (! empty($filters['overdue'])) {
                $details->whereDate('due_date', '<', now()->toDateString());
                $query->whereIn('status', QmsNonconformity::OpenStatuses);
            }

            $query->whereIn('id', $details);
        }

        $page = $query->orderByDesc('detected_at')->orderByDesc('number')->paginate($perPage);
        $details = NcrDetail::query()->whereIn('ncr_id', $page->getCollection()->pluck('id'))->get()->keyBy('ncr_id');

        return $page->setCollection($page->getCollection()->map(
            fn (QmsNonconformity $ncr): NcrView => new NcrView($ncr, $details->get($ncr->id), $this->effectiveStatus($ncr, $details->get($ncr->id)), new Collection, new Collection),
        ));
    }

    public function show(string $id): NcrView
    {
        return $this->view(QmsNonconformity::query()->findOrFail($id));
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $actorId): NcrView
    {
        return DB::transaction(function () use ($data, $actorId): NcrView {
            $ncr = $this->nonconformities->create($this->tenantId(), $data + ['source' => 'internal'], $actorId);
            NcrDetail::create(['tenant_id' => $this->tenantId(), 'ncr_id' => $ncr->id, 'extended_status' => $data['extended_status'] ?? 'open'] + $this->detailAttributes($data));
            $this->ledger->record('QMC_NCR_DETAILS_CREATED', $ncr, ['source' => $ncr->source]);

            return $this->view($ncr);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateDetails(string $id, array $data): NcrView
    {
        return DB::transaction(function () use ($id, $data): NcrView {
            $ncr = QmsNonconformity::query()->whereKey($id)->lockForUpdate()->firstOrFail();
            $this->assertOpen($ncr);

            $base = array_intersect_key($data, array_flip(['title', 'description', 'severity', 'owner_id', 'root_cause', 'containment_action']));

            if ($base !== []) {
                $ncr = $this->nonconformities->update($ncr, $base);
            }

            $detail = $this->detailOf($ncr);
            $detail->fill($this->detailAttributes($data));

            if (isset($data['extended_status'])) {
                $ncr = $this->applyExtendedStatus($ncr, $detail, (string) $data['extended_status']);
            }

            $detail->save();

            return $this->view($ncr);
        });
    }

    /**
     * Records the containment of the problem (what is done with the affected goods) and moves the NCR to under investigation when it is still open.
     *
     * @param  array<string, mixed>  $data
     */
    public function containment(string $id, array $data): NcrView
    {
        return DB::transaction(function () use ($id, $data): NcrView {
            $ncr = QmsNonconformity::query()->whereKey($id)->lockForUpdate()->firstOrFail();
            $this->assertOpen($ncr);

            $ncr = $this->nonconformities->update($ncr, ['containment_action' => $data['action']]);

            if ($ncr->status === 'open') {
                $ncr = $this->nonconformities->startInvestigation($ncr, null);
            }

            $detail = $this->detailOf($ncr);
            $detail->fill($this->detailAttributes($data));
            $detail->containment_disposition = $data['disposition'];
            $detail->containment_applied_at = now();

            if (in_array($detail->extended_status, ['draft', 'open', 'under_investigation'], true)) {
                $detail->extended_status = 'containment_applied';
            }

            $detail->save();
            $this->ledger->record('QMC_NCR_CONTAINMENT_APPLIED', $ncr, ['disposition' => $detail->containment_disposition]);

            return $this->view($ncr);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function escalateToEightD(string $id, array $data, ?string $actorId): EightDReport
    {
        $ncr = QmsNonconformity::query()->findOrFail($id);
        $this->assertOpen($ncr);

        return $this->eightD->createFromNcr($ncr, $data, $actorId);
    }

    public function effectiveStatus(QmsNonconformity $ncr, ?NcrDetail $detail): string
    {
        if (in_array($ncr->status, ['closed', 'cancelled'], true)) {
            return $ncr->status;
        }

        $extended = $detail?->extended_status;

        return match (true) {
            $extended === null => $ncr->status === 'investigating' ? 'under_investigation' : $ncr->status,
            $ncr->status === 'capa_in_progress' && in_array($extended, ['draft', 'open', 'under_investigation', 'containment_applied'], true) => 'capa_in_progress',
            $ncr->status === 'investigating' && in_array($extended, ['draft', 'open'], true) => 'under_investigation',
            default => $extended,
        };
    }

    private function view(QmsNonconformity $ncr): NcrView
    {
        $detail = NcrDetail::query()->where('ncr_id', $ncr->id)->first();
        $reportIds = EightDNcrLink::query()->where('ncr_id', $ncr->id)->pluck('eight_d_id');

        return new NcrView(
            $ncr,
            $detail,
            $this->effectiveStatus($ncr, $detail),
            QmsCapaAction::query()->where('nonconformity_id', $ncr->id)->orderBy('number')->get(),
            EightDReport::query()->whereIn('id', $reportIds)->orderBy('number')->get(),
            $detail?->inspection_id !== null ? Inspection::query()->whereKey($detail->inspection_id)->value('number') : null,
        );
    }

    private function detailOf(QmsNonconformity $ncr): NcrDetail
    {
        return NcrDetail::query()->where('ncr_id', $ncr->id)->first()
            ?? new NcrDetail(['tenant_id' => $this->tenantId(), 'ncr_id' => $ncr->id, 'extended_status' => $this->effectiveStatus($ncr, null)]);
    }

    private function applyExtendedStatus(QmsNonconformity $ncr, NcrDetail $detail, string $status): QmsNonconformity
    {
        if (! in_array($status, ['draft', 'open', 'under_investigation', 'containment_applied', 'verification'], true)) {
            throw $this->dictionary->invalid('extended_status', 'ncr_status_not_settable', ['status' => $status]);
        }

        if ($status === 'draft' && $ncr->status !== 'open') {
            throw $this->dictionary->invalid('extended_status', 'ncr_draft_only_open');
        }

        if ($status === 'verification' && $ncr->status !== 'capa_in_progress') {
            throw $this->dictionary->invalid('extended_status', 'ncr_verification_needs_capa');
        }

        if (in_array($status, ['under_investigation', 'containment_applied'], true) && $ncr->status === 'open') {
            $ncr = $this->nonconformities->startInvestigation($ncr, null);
        }

        $detail->extended_status = $status;

        return $ncr;
    }

    private function assertOpen(QmsNonconformity $ncr): void
    {
        if (! $ncr->isOpen()) {
            throw $this->dictionary->invalid('status', 'ncr_locked', ['status' => $ncr->status]);
        }
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function detailAttributes(array $data): array
    {
        return array_intersect_key($data, array_flip(['product_id', 'lot_number', 'quantity_affected', 'quantity_defective', 'defect_code', 'containment_disposition', 'estimated_cost', 'actual_cost', 'due_date']));
    }
}
