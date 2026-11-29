<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Illuminate\Support\Carbon;
use Modules\StatisticalSurveys\Models\DeclarationRun;
use Modules\StatisticalSurveys\Models\Obligation;

/**
 * An obligation with its deadline alert flags and a digest of its latest run (pass the latest run as `latestRun`).
 *
 * @mixin Obligation
 */
final class ObligationResource extends JsonResource
{
    private ?DeclarationRun $latestRun = null;

    public function withLatestRun(?DeclarationRun $run): self
    {
        $this->latestRun = $run;

        return $this;
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $days = (int) Carbon::today()->diffInDays($this->mandatory_deadline, false);
        $run = $this->latestRun;

        return [
            'id' => $this->id,
            'legal_entity_id' => $this->legal_entity_id,
            'authority' => $this->authority->value,
            'survey_code' => $this->survey_code->value,
            'periodicity' => $this->periodicity->value,
            'reference_year' => $this->reference_year,
            'reference_period' => $this->reference_period,
            'mandatory_deadline' => $this->mandatory_deadline->toDateString(),
            'is_sanctionable' => $this->is_sanctionable,
            'status' => $this->status->value,
            'notes' => $this->notes,
            'days_to_deadline' => $days,
            'is_overdue' => $days < 0 && ! $this->status->isFrozen(),
            'latest_run' => $run === null ? null : [
                'id' => $run->id,
                'run_number' => $run->run_number,
                'plausibility_status' => $run->plausibility_status->value,
                'export_format' => $run->export_format->value,
                'has_file' => $run->generated_file_path !== null,
                'submitted_at' => $run->submitted_at?->toIso8601String(),
                'protocol_receipt_number' => $run->protocol_receipt_number,
            ],
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
