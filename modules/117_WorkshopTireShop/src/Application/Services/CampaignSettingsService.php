<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use Modules\WorkshopTireShop\Models\CampaignSetting;

/**
 * Campaign settings of the company: the saved row over the configuration defaults (windows, season switch dates, channels, templates).
 */
final class CampaignSettingsService
{
    /**
     * @return array{enabled: bool, inspection_windows: list<int>, season_windows: list<int>, season_switch: array{summer_from: string, winter_from: string}, channels: list<string>, template_codes: array{inspection: string, season: string}, booking_base_url: string|null}
     */
    public function effective(): array
    {
        $row = CampaignSetting::query()->first();
        $defaults = (array) config('workshop_tire_shop.campaign');

        return [
            'enabled' => (bool) ($row->enabled ?? false),
            'inspection_windows' => $this->windows($row?->inspection_windows_json ?? $defaults['inspection_windows']),
            'season_windows' => $this->windows($row?->season_windows_json ?? $defaults['season_windows']),
            'season_switch' => [
                'summer_from' => (string) ($row?->season_switch_json['summer_from'] ?? $defaults['season_switch']['summer_from']),
                'winter_from' => (string) ($row?->season_switch_json['winter_from'] ?? $defaults['season_switch']['winter_from']),
            ],
            'channels' => array_values(array_map('strval', $row?->channels_json ?? $defaults['channels'])),
            'template_codes' => [
                'inspection' => (string) ($row?->template_codes_json['inspection'] ?? 'default'),
                'season' => (string) ($row?->template_codes_json['season'] ?? 'default'),
            ],
            'booking_base_url' => $row?->booking_base_url,
        ];
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array{enabled: bool, inspection_windows: list<int>, season_windows: list<int>, season_switch: array{summer_from: string, winter_from: string}, channels: list<string>, template_codes: array{inspection: string, season: string}, booking_base_url: string|null}
     */
    public function update(array $data): array
    {
        $row = CampaignSetting::query()->first() ?? new CampaignSetting;

        foreach (['enabled' => 'enabled', 'booking_base_url' => 'booking_base_url'] as $input => $column) {
            if (array_key_exists($input, $data)) {
                $row->{$column} = $data[$input];
            }
        }

        foreach (['inspection_windows' => 'inspection_windows_json', 'season_windows' => 'season_windows_json', 'season_switch' => 'season_switch_json', 'channels' => 'channels_json', 'template_codes' => 'template_codes_json'] as $input => $column) {
            if (array_key_exists($input, $data)) {
                $row->{$column} = $data[$input];
            }
        }

        $row->save();

        return $this->effective();
    }

    /**
     * @param  array<int, mixed>  $windows
     * @return list<int>
     */
    private function windows(array $windows): array
    {
        $values = array_values(array_unique(array_map('intval', $windows)));
        rsort($values);

        return $values;
    }
}
