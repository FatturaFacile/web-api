<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EquineVertical\Models\StableDiaryEntry;

/**
 * @mixin StableDiaryEntry
 */
final class DiaryResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'box_id' => $this->box_id,
            'dossier_id' => $this->dossier_id,
            'entry_date' => $this->entry_date->toDateString(),
            'entry' => $this->entry,
        ];
    }
}
