<?php

declare(strict_types=1);

namespace Modules\Contracts\Http\Resources\Clm;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Contracts\Models\ContractClauseTemplate;

/**
 * @mixin ContractClauseTemplate
 */
final class ClmClauseTemplateResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $locale = app()->getLocale();

        return [
            'id' => $this->id,
            'tenant_id' => $this->tenant_id,
            'is_global' => $this->tenant_id === null,
            'code' => $this->code,
            'category' => $this->category->value,
            'title' => $this->localizedTitle($locale),
            'title_translations' => $this->title_translations,
            'body' => $this->localizedBody($locale),
            'body_translations' => $this->body_translations,
            'is_onerous_art_1341' => (bool) $this->is_onerous_art_1341,
            'governing_law' => $this->governing_law->value,
            'version' => $this->version,
            'is_active' => (bool) $this->is_active,
            'sort_order' => $this->sort_order,
        ];
    }
}
