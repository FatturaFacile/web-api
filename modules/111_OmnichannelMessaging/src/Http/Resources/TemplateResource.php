<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OmnichannelMessaging\Models\ApprovedMessageTemplate;

/**
 * @mixin ApprovedMessageTemplate
 */
final class TemplateResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'account_id' => $this->account_id,
            'channel_type' => $this->whenLoaded('account', fn (): string => $this->account->channel_type->value),
            'template_code' => $this->template_code,
            'external_template_name' => $this->external_template_name,
            'category' => $this->category->value,
            'locale_code' => $this->locale_code,
            'header_media_type' => $this->header_media_type->value,
            'body_text' => $this->body_text,
            'body_placeholders_schema' => $this->body_placeholders_schema ?? [],
            'interactive_buttons' => $this->interactive_buttons ?? [],
            'approval_status' => $this->approval_status->value,
            'is_active' => $this->is_active,
        ];
    }
}
