<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\GroupConsolidation\Models\ConsReportingPackage;
use Modules\GroupConsolidation\Models\ConsReportingPackageLine;

/**
 * @mixin ConsReportingPackage
 */
final class PackageResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'node_id' => (string) $this->node_id,
            'source' => $this->source->value,
            'currency' => $this->currency,
            'file_name' => $this->file_name,
            'imported_at' => $this->imported_at->toIso8601String(),
            'lines_count' => (int) $this->lines_count,
            'total_debit' => (string) $this->total_debit,
            'total_credit' => (string) $this->total_credit,
            'is_balanced' => (bool) $this->is_balanced,
            'lines' => $this->whenLoaded('lines', fn () => $this->lines->map(static fn (ConsReportingPackageLine $line): array => [
                'id' => (string) $line->id,
                'account_code' => $line->account_code,
                'account_name' => $line->account_name,
                'group_account_code' => $line->group_account_code,
                'nature' => $line->nature->value,
                'debit' => (string) $line->debit,
                'credit' => (string) $line->credit,
                'balance' => (string) $line->balance,
                'opening_balance' => $line->opening_balance !== null ? (string) $line->opening_balance : null,
                'counterparty_node_id' => $line->counterparty_node_id !== null ? (string) $line->counterparty_node_id : null,
                'ic_tag' => $line->ic_tag?->value,
            ])->values()->all()),
        ];
    }
}
