<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\GroupConsolidation\Domain\Support\Dec;
use Modules\GroupConsolidation\Models\ConsEliminationJournal;
use Modules\GroupConsolidation\Models\ConsEliminationJournalLine;

/**
 * @mixin ConsEliminationJournal
 */
final class JournalResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $lines = $this->relationLoaded('lines') ? $this->lines : null;

        $data = [
            'id' => (string) $this->id,
            'number' => $this->number,
            'phase' => $this->phase->value,
            'description' => $this->description,
            'description_key' => $this->description_key,
            'description_params' => $this->description_params,
            'is_automatic' => (bool) $this->is_automatic,
            'rationale' => $this->rationale,
            'total_debit' => Dec::sum($lines?->map(static fn (ConsEliminationJournalLine $line): string => (string) $line->debit)->all() ?? []),
            'total_credit' => Dec::sum($lines?->map(static fn (ConsEliminationJournalLine $line): string => (string) $line->credit)->all() ?? []),
            'lines_count' => $lines?->count() ?? 0,
            'created_at' => $this->created_at?->toIso8601String(),
        ];

        // The detail endpoints (show, store) set this request attribute; the list stays light.
        if ($request->attributes->get('cons_journal_detail') === true) {
            $data['lines'] = $lines?->map(static fn (ConsEliminationJournalLine $line): array => [
                'id' => (string) $line->id,
                'line_no' => (int) $line->line_no,
                'account_code' => $line->account_code,
                'account_name' => $line->account_name,
                'node_id' => $line->node_id !== null ? (string) $line->node_id : null,
                'counterparty_node_id' => $line->counterparty_node_id !== null ? (string) $line->counterparty_node_id : null,
                'debit' => (string) $line->debit,
                'credit' => (string) $line->credit,
                'fx_rate' => $line->fx_rate !== null ? (string) $line->fx_rate : null,
                'formula' => $line->formula,
                'source_ref' => $line->source_ref,
                'is_variance' => (bool) $line->is_variance,
            ])->values()->all() ?? [];
        }

        return $data;
    }
}
