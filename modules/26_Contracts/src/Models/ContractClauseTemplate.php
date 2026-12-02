<?php

declare(strict_types=1);

namespace Modules\Contracts\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\Contracts\Domain\Enums\ClauseCategory;
use Modules\Contracts\Domain\Enums\GoverningLaw;

/**
 * Reusable CLM clause template with quad-lingual translations and Art. 1341-1342 c.c. onerous flag.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $code
 * @property ClauseCategory $category
 * @property string $title
 * @property array<string, string>|null $title_translations
 * @property string $body
 * @property array<string, string>|null $body_translations
 * @property bool $is_onerous_art_1341
 * @property GoverningLaw $governing_law
 * @property int $version
 * @property bool $is_active
 * @property int $sort_order
 */
final class ContractClauseTemplate extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'clm_clause_templates';

    protected function casts(): array
    {
        return [
            'category' => ClauseCategory::class,
            'title_translations' => 'array',
            'body_translations' => 'array',
            'is_onerous_art_1341' => 'boolean',
            'governing_law' => GoverningLaw::class,
            'version' => 'integer',
            'is_active' => 'boolean',
            'sort_order' => 'integer',
        ];
    }

    public function localizedTitle(string $locale): string
    {
        $translations = $this->title_translations ?? [];

        return $translations[$locale] ?? $translations['en'] ?? $this->title;
    }

    public function localizedBody(string $locale): string
    {
        $translations = $this->body_translations ?? [];

        return $translations[$locale] ?? $translations['en'] ?? $this->body;
    }
}
