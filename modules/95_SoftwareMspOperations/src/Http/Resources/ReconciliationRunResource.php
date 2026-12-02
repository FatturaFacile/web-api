<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SoftwareMspOperations\Models\MspReconciliationRun;

/**
 * A reconciliation run with its summary and findings.
 *
 * @mixin MspReconciliationRun
 */
final class ReconciliationRunResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'distributor_invoice_id' => $this->distributor_invoice_id,
            'invoice_number' => $this->invoice?->invoice_number,
            'vendor' => $this->vendor->value,
            'min_margin_percent' => (float) $this->getRawOriginal('min_margin_percent'),
            'ran_at' => $this->ran_at?->toIso8601String(),
            'summary' => collect((array) $this->summary)->map(static fn (mixed $value): int|float => is_numeric($value) ? (str_contains((string) $value, '.') ? (float) $value : (int) $value) : 0)->all(),
            'findings' => $this->whenLoaded('findings', fn (): array => FindingResource::collection($this->findings)->resolve()),
        ];
    }
}
