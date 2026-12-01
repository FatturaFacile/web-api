<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\UniversitySis\Models\DiplomaSupplement;

/**
 * The bilingual Diploma Supplement with its Open Badge credential.
 *
 * @mixin DiplomaSupplement
 */
final class DiplomaSupplementResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'thesis_graduation_id' => $this->thesis_graduation_id,
            'student_career_id' => $this->student_career_id,
            'primary_language' => $this->primary_language,
            'secondary_language' => $this->secondary_language,
            'sections' => $this->structured_sections_1_to_8_json,
            'open_badge' => $this->open_badge_jsonld,
            'verifiable_credential_hash' => $this->verifiable_credential_hash,
            'issued_at' => $this->issued_at->toIso8601String(),
        ];
    }
}
