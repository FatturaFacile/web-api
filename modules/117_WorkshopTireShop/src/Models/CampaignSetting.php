<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Campaign settings of a company: enabled flag, windows, season switch dates, channels in order of preference and template codes.
 *
 * @property bool $enabled
 * @property list<int>|null $inspection_windows_json
 * @property list<int>|null $season_windows_json
 * @property array<string, string>|null $season_switch_json
 * @property list<string>|null $channels_json
 * @property array<string, string>|null $template_codes_json
 * @property string|null $booking_base_url
 */
final class CampaignSetting extends BaseEnterpriseModel
{
    protected $table = 'wts_campaign_settings';

    protected function casts(): array
    {
        return [
            'enabled' => 'boolean',
            'inspection_windows_json' => 'array',
            'season_windows_json' => 'array',
            'season_switch_json' => 'array',
            'channels_json' => 'array',
            'template_codes_json' => 'array',
        ];
    }
}
