<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Resources;

use Illuminate\Http\Request;
use Modules\Quality\Models\QmsCapaAction;
use Modules\QualityMaintenance\Models\EightDReport;
use Modules\QualityMaintenance\Services\Views\NcrView;

/**
 * @mixin NcrView
 */
final class NcrResource extends QmcResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $ncr = $this->ncr;
        $detail = $this->detail;
        $open = $ncr->isOpen();

        return [
            'id' => $ncr->id,
            'number' => $ncr->number,
            'title' => $ncr->title,
            'description' => $ncr->description,
            'source' => $ncr->source,
            'severity' => $ncr->severity,
            'status' => $ncr->status,
            'effective_status' => $this->effectiveStatus,
            'extended_status' => $detail?->extended_status,
            'detected_at' => $this->day($ncr->detected_at),
            'detected_by' => $ncr->detected_by,
            'owner_id' => $ncr->owner_id,
            'containment_action' => $ncr->containment_action,
            'root_cause' => $ncr->root_cause,
            'closed_at' => $this->stamp($ncr->closed_at),
            'closure_notes' => $ncr->closure_notes,
            'product_id' => $detail?->product_id,
            'lot_number' => $detail?->lot_number,
            'quantity_affected' => $this->dec($detail->quantity_affected ?? 0),
            'quantity_defective' => $this->dec($detail->quantity_defective ?? 0),
            'defect_code' => $detail?->defect_code,
            'containment_disposition' => $detail?->containment_disposition,
            'containment_applied_at' => $this->stamp($detail?->containment_applied_at),
            'estimated_cost' => $this->dec($detail->estimated_cost ?? 0),
            'actual_cost' => $this->dec($detail->actual_cost ?? 0),
            'due_date' => $this->day($detail?->due_date),
            'is_overdue' => $open && $detail?->due_date !== null && $detail->due_date->endOfDay()->isPast(),
            'inspection_id' => $detail?->inspection_id,
            'inspection_number' => $this->inspectionNumber,
            'capa_actions' => $this->capaActions->map(fn (QmsCapaAction $action): array => [
                'id' => $action->id,
                'number' => $action->number,
                'type' => $action->type,
                'title' => $action->title,
                'status' => $action->status,
                'owner_id' => $action->owner_id,
                'due_date' => $this->day($action->due_date),
            ])->values()->all(),
            'eight_d_reports' => $this->eightDReports->map(static fn (EightDReport $report): array => [
                'id' => $report->id,
                'number' => $report->number,
                'title' => $report->title,
                'status' => $report->status,
                'current_discipline' => $report->current_discipline,
            ])->values()->all(),
        ];
    }
}
