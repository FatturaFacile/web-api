<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\NotaryVertical\Models\RepertoryEntry;

/**
 * @mixin RepertoryEntry
 */
final class RepertoryResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'dossier_id' => $this->dossier_id,
            'notary_code' => $this->notary_code,
            'series' => $this->series->value,
            'year' => $this->year,
            'repertory_number' => $this->repertory_number,
            'collection_number' => $this->collection_number,
            'entry_date' => $this->entry_date->toDateString(),
            'jurisdiction' => $this->jurisdiction->value,
            'legal_nature' => $this->legal_nature,
            'parties_summary' => $this->parties_summary,
            'declared_value' => $this->declared_value,
            'repertory_fee' => $this->repertory_fee,
            'archive_tax' => $this->archive_tax,
            'cassa_contribution' => $this->cassa_contribution,
            'cantonal_duties' => $this->cantonal_duties,
        ];
    }
}
