<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TaxPaymentCompliance\Models\Pain001Export;

/**
 * @mixin Pain001Export
 */
final class Pain001ExportResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'schedule_id' => $this->schedule_id,
            'message_id' => $this->message_id,
            'schema_version' => $this->schema_version,
            'transactions_count' => $this->transactions_count,
            'control_sum' => $this->control_sum,
            'installment_ids' => $this->installment_ids,
            'xml_hash' => $this->xml_hash,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
