<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PosTerminal\Models\PosZReport;

/**
 * @mixin PosZReport
 */
final class PosZReportResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'report_number' => $this->report_number,
            'pos_session_id' => (string) $this->pos_session_id,
            'pos_terminal_id' => (string) $this->pos_terminal_id,
            'generated_at' => $this->generated_at->toIso8601String(),
            'payload' => $this->payload,
            'journal_entry_id' => $this->journal_entry_id,
        ];
    }
}
