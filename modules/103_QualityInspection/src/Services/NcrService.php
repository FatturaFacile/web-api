<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\QualityInspection\Application\Commands\ExecuteNcrDispositionCommand;
use Modules\QualityInspection\Application\Commands\OpenNonConformanceReportCommand;
use Modules\QualityInspection\Contracts\ErpGateway;
use Modules\QualityInspection\Domain\Enums\EightDStatus;
use Modules\QualityInspection\Domain\Enums\NcrDisposition;
use Modules\QualityInspection\Domain\Enums\NcrSeverity;
use Modules\QualityInspection\Domain\Enums\NcrStatus;
use Modules\QualityInspection\Domain\Exceptions\QualityInspectionException;
use Modules\QualityInspection\Models\QiNcr;

/**
 * Life of a non-conformance report: it is opened (the lot goes into quarantine), a technical disposition is executed with the ERP
 * documents it implies (concession release, rework order, scrap write-off, supplier return) and it is closed. Every euro of the
 * cost of poor quality (scrap, rework labor and material, administration, return) is kept on the report.
 */
final readonly class NcrService
{
    public function __construct(private ErpGateway $erp, private QiNumbers $numbers, private QiLedger $ledger) {}

    /**
     * @param  array<string, mixed>  $filters  status, severity, source_type, disposition, product_id, supplier_id, lot_id, q
     * @return LengthAwarePaginator<int, QiNcr>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return QiNcr::query()
            ->with('investigations')
            ->when(isset($filters['status']), static fn ($query) => $query->where('status', (string) $filters['status']))
            ->when(isset($filters['severity']), static fn ($query) => $query->where('severity', (string) $filters['severity']))
            ->when(isset($filters['source_type']), static fn ($query) => $query->where('source_type', (string) $filters['source_type']))
            ->when(isset($filters['disposition']), static fn ($query) => $query->where('disposition', (string) $filters['disposition']))
            ->when(isset($filters['product_id']), static fn ($query) => $query->where('product_id', (string) $filters['product_id']))
            ->when(isset($filters['supplier_id']), static fn ($query) => $query->where('supplier_id', (string) $filters['supplier_id']))
            ->when(isset($filters['lot_id']), static fn ($query) => $query->where('lot_id', (string) $filters['lot_id']))
            ->when(isset($filters['q']) && $filters['q'] !== '', static function ($query) use ($filters): void {
                $needle = '%'.mb_strtolower((string) $filters['q']).'%';
                $query->where(static fn ($inner) => $inner->whereRaw('LOWER(number) LIKE ?', [$needle])->orWhereRaw('LOWER(title) LIKE ?', [$needle]));
            })
            ->orderByDesc('opened_at')
            ->paginate($perPage);
    }

    public function find(string $id): QiNcr
    {
        return QiNcr::query()->with(['investigations', 'inspection'])->findOrFail($id);
    }

    public function open(OpenNonConformanceReportCommand $command): QiNcr
    {
        return DB::transaction(function () use ($command): QiNcr {
            $tenantId = $this->tenantId();
            $ncr = QiNcr::create([
                'tenant_id' => $tenantId,
                'number' => $this->numbers->next('qi_ncrs', QiNumbers::Ncr, $tenantId),
                'title' => $command->title,
                'description' => $command->description,
                'source_type' => $command->source->value,
                'severity' => $command->severity->value,
                'status' => NcrStatus::OPEN->value,
                'disposition' => NcrDisposition::PENDING->value,
                'inspection_id' => $command->inspectionId,
                'product_id' => $command->productId,
                'lot_id' => $command->lotId,
                'lot_code' => $command->lotCode,
                'serial_number' => $command->serialNumber,
                'supplier_id' => $command->supplierId,
                'customer_id' => $command->customerId,
                'quantity' => $command->quantity,
                'unit' => $command->unit,
                'origin_location_id' => $command->originLocationId,
                'unit_cost' => $command->unitCost,
                'currency' => $command->currency,
                'opened_by' => $command->actorId,
                'opened_at' => now(),
            ]);

            $this->quarantine($ncr, $command->actorId);
            $this->ledger->record('QI_NCR_OPENED', $ncr, ['severity' => $ncr->severity, 'source' => $ncr->source_type, 'quarantined' => $ncr->is_quarantined]);

            return $ncr->refresh();
        });
    }

    /**
     * Costs and details that stay editable while the NCR is open.
     *
     * @param  array<string, mixed>  $data
     */
    public function update(QiNcr $ncr, array $data): QiNcr
    {
        if ($ncr->status === NcrStatus::CLOSED->value || $ncr->status === NcrStatus::CANCELLED->value) {
            throw QualityInspectionException::because('ncr_closed');
        }

        $attributes = array_intersect_key($data, array_flip([
            'title', 'description', 'severity', 'quantity', 'unit', 'unit_cost', 'currency', 'scrap_cost', 'rework_labor_cost', 'rework_material_cost',
            'admin_cost', 'return_cost', 'supplier_id', 'customer_id',
        ]));

        return DB::transaction(function () use ($ncr, $attributes): QiNcr {
            $ncr->fill($attributes);
            $ncr->total_copq = $ncr->computeTotalCopq();
            $ncr->save();
            $this->ledger->record('QI_NCR_UPDATED', $ncr, ['total_copq' => $ncr->total_copq]);

            return $ncr->refresh();
        });
    }

    public function disposition(ExecuteNcrDispositionCommand $command): QiNcr
    {
        return DB::transaction(function () use ($command): QiNcr {
            /** @var QiNcr $ncr */
            $ncr = QiNcr::query()->whereKey($command->ncrId)->lockForUpdate()->firstOrFail();

            if ($ncr->status !== NcrStatus::OPEN->value || $ncr->disposition !== NcrDisposition::PENDING->value) {
                throw QualityInspectionException::because('ncr_already_dispositioned');
            }

            if ($command->disposition === NcrDisposition::PENDING) {
                throw QualityInspectionException::because('disposition_required');
            }

            $documents = (array) ($ncr->linked_documents ?? []);

            switch ($command->disposition) {
                case NcrDisposition::USE_AS_IS:
                    if (trim((string) $command->notes) === '') {
                        throw QualityInspectionException::because('concession_notes_required');
                    }

                    $ncr->concession_granted = true;
                    $this->releaseHold($ncr, 'Concession '.$ncr->number, $command->actorId);

                    break;
                case NcrDisposition::REWORK:
                    $ncr->rework_order_id = $this->erp->createReworkOrder($ncr, $command->actorId);
                    $documents['rework_order_id'] = $ncr->rework_order_id;

                    break;
                case NcrDisposition::SCRAP:
                    $ncr->scrap_writeoff_id = $this->erp->writeOffScrap($ncr, $command->actorId);
                    $documents['inventory_adjustment_id'] = $ncr->scrap_writeoff_id;
                    $ncr->scrap_cost = (string) ($command->scrapCost ?? (float) $ncr->scrap_cost ?: round((float) $ncr->quantity * (float) $ncr->unit_cost, 2));

                    break;
                case NcrDisposition::RETURN_TO_VENDOR:
                    $ncr->supplier_return_id = $this->erp->createSupplierReturn($ncr, $command->actorId);
                    $documents['purchase_return_id'] = $ncr->supplier_return_id;

                    break;
                default:
                    throw QualityInspectionException::because('disposition_required');
            }

            foreach (['rework_labor_cost' => $command->reworkLaborCost, 'rework_material_cost' => $command->reworkMaterialCost, 'admin_cost' => $command->adminCost, 'return_cost' => $command->returnCost] as $column => $value) {
                if ($value !== null) {
                    $ncr->{$column} = (string) $value;
                }
            }

            if ($command->scrapCost !== null && $command->disposition !== NcrDisposition::SCRAP) {
                $ncr->scrap_cost = (string) $command->scrapCost;
            }

            $ncr->disposition = $command->disposition->value;
            $ncr->disposition_notes = $command->notes;
            $ncr->dispositioned_at = now();
            $ncr->dispositioned_by = $command->actorId;
            $ncr->status = NcrStatus::DISPOSITIONED->value;
            $ncr->linked_documents = $documents === [] ? null : $documents;
            $ncr->total_copq = $ncr->computeTotalCopq();
            $ncr->save();

            $this->ledger->record('QI_NCR_DISPOSITIONED', $ncr, ['disposition' => $ncr->disposition, 'total_copq' => $ncr->total_copq]);

            return $ncr->refresh();
        });
    }

    /**
     * Closing needs a disposition; a critical NCR also needs a closed 8D investigation.
     */
    public function close(QiNcr $ncr, ?string $actorId): QiNcr
    {
        if ($ncr->status !== NcrStatus::DISPOSITIONED->value) {
            throw QualityInspectionException::because('ncr_not_dispositioned');
        }

        if ($ncr->severity === NcrSeverity::CRITICAL->value && ! $ncr->investigations()->where('qi_eight_d_investigations.status', EightDStatus::CLOSED->value)->exists()) {
            throw QualityInspectionException::because('critical_ncr_requires_closed_8d');
        }

        $ncr->update(['status' => NcrStatus::CLOSED->value, 'closed_at' => now()]);
        $this->ledger->record('QI_NCR_CLOSED', $ncr, ['closed_by' => $actorId]);

        return $ncr->refresh();
    }

    private function quarantine(QiNcr $ncr, ?string $actorId): void
    {
        if ($ncr->lot_id === null) {
            return;
        }

        $binId = $this->erp->moveToQuarantine($ncr, $actorId);
        $held = $this->erp->holdLot($ncr->lot_id, 'NCR '.$ncr->number, $actorId);

        if ($binId !== null) {
            $ncr->quarantine_location_id = $binId;
        }

        $ncr->is_quarantined = $held;
        $ncr->save();
    }

    private function releaseHold(QiNcr $ncr, string $reason, ?string $actorId): void
    {
        if ($ncr->lot_id !== null && $ncr->is_quarantined) {
            $this->erp->releaseLot($ncr->lot_id, $reason, $actorId);
            $ncr->is_quarantined = false;
        }
    }

    private function tenantId(): ?string
    {
        $tenantId = app(TenantContext::class)->getTenantId();

        return $tenantId === null ? null : (string) $tenantId;
    }
}
