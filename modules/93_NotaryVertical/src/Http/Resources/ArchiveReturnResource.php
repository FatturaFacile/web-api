<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\NotaryVertical\Models\ArchiveReturn;

/**
 * @mixin ArchiveReturn
 */
final class ArchiveReturnResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'notary_code' => $this->notary_code,
            'year' => $this->year,
            'month' => $this->month,
            'entries_count' => $this->entries_count,
            'total_declared_value' => $this->total_declared_value,
            'total_repertory_fees' => $this->total_repertory_fees,
            'total_archive_tax' => $this->total_archive_tax,
            'total_cassa' => $this->total_cassa,
            'series_summary' => $this->series_summary ?? [],
            'generated_at' => $this->generated_at->toIso8601String(),
        ];
    }
}
