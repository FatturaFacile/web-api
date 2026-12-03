<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ConversationalPortalAiBot\Models\ChatbotChannelConfig;

/**
 * @mixin ChatbotChannelConfig
 */
final class WidgetConfigResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'channel' => $this->channel,
            'enabled_locales' => $this->enabled_locales,
            'default_locale' => $this->default_locale,
            'persona' => array_intersect_key((array) $this->persona, array_flip(['name', 'tone'])),
            'widget_appearance' => $this->widget_appearance ?? [],
        ];
    }
}
