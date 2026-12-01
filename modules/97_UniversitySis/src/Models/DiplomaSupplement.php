<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Bilingual Diploma Supplement (European Commission / Council of Europe / UNESCO) with the Open Badge credential.
 *
 * @property string $thesis_graduation_id
 * @property string $student_career_id
 * @property string $primary_language
 * @property string $secondary_language
 * @property array $structured_sections_1_to_8_json
 * @property array $open_badge_jsonld
 * @property string $verifiable_credential_hash
 * @property CarbonInterface $issued_at
 */
final class DiplomaSupplement extends BaseEnterpriseModel
{
    protected $table = 'uni_diploma_supplements';

    protected function casts(): array
    {
        return [
            'structured_sections_1_to_8_json' => 'array',
            'open_badge_jsonld' => 'array',
            'issued_at' => 'datetime',
        ];
    }
}
