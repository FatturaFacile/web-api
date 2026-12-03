<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CertifiedMailNlpGateway\Models\CertifiedReplyTemplate;

/**
 * @mixin CertifiedReplyTemplate
 */
final class TemplateResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->getKey(),
            'code' => $this->code,
            'jurisdiction' => $this->jurisdiction,
            'locale' => $this->locale,
            'name' => $this->name,
            'subject_template' => $this->subject_template,
            'body_template' => $this->body_template,
            'applicable_categories' => $this->applicable_categories ?? [],
            'variables' => $this->variables ?? [],
            'is_active' => $this->is_active,
            'is_system' => $this->is_system,
        ];
    }
}
