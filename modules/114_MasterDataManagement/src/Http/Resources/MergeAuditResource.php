<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MasterDataManagement\Models\PartnerMergeAuditRecord;

/**
 * Audit record of one partner merge.
 *
 * @property PartnerMergeAuditRecord $resource
 */
final class MergeAuditResource extends JsonResource
{
    /**
     * @var array<string, array<string, mixed>>
     */
    private array $partners = [];

    /**
     * @param  array<string, array<string, mixed>>  $partners  partner summaries by id
     */
    public function withPartners(array $partners): self
    {
        $this->partners = $partners;

        return $this;
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $record = $this->resource;

        return [
            'id' => $record->id,
            'survivor_partner_id' => $record->survivor_partner_id,
            'absorbed_partner_id' => $record->absorbed_partner_id,
            'survivor_partner' => $this->partners[$record->survivor_partner_id] ?? null,
            'absorbed_partner' => $this->partners[$record->absorbed_partner_id] ?? null,
            'absorbed_partner_snapshot' => $record->absorbed_partner_snapshot,
            'field_resolution_map' => $record->field_resolution_map,
            'reassigned_invoices_count' => $record->reassigned_invoices_count,
            'reassigned_orders_count' => $record->reassigned_orders_count,
            'reassigned_ledger_entries_count' => $record->reassigned_ledger_entries_count,
            'reassigned_relations_summary' => $record->reassigned_relations_summary,
            'executed_by_user_id' => $record->executed_by_user_id,
            'created_at' => $record->created_at?->toIso8601String(),
        ];
    }
}
