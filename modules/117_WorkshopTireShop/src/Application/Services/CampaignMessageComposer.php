<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\Lang;
use Modules\WorkshopTireShop\Domain\Enums\CampaignKind;
use Modules\WorkshopTireShop\Domain\Enums\SeasonType;

/**
 * The text of a reminder from the API dictionary (lang/<locale>/workshop_tire_shop.php, campaign.<kind>.<template>.subject|body): the template code of the
 * settings selects the template, the "default" one is used when a code has no text.
 */
final class CampaignMessageComposer
{
    /**
     * @param  array<string, string|int>  $params  name, plate, date, days, link, company
     * @return array{subject: string, body: string}
     */
    public function compose(CampaignKind $kind, ?SeasonType $season, string $templateCode, string $locale, array $params): array
    {
        $group = $kind === CampaignKind::INSPECTION ? 'inspection' : 'season_'.($season?->value === SeasonType::SUMMER->value ? 'summer' : 'winter');
        $code = Lang::has("workshop_tire_shop.campaign.{$group}.{$templateCode}.subject", $locale, false) ? $templateCode : 'default';

        return [
            'subject' => (string) __("workshop_tire_shop.campaign.{$group}.{$code}.subject", $params, $locale),
            'body' => (string) __("workshop_tire_shop.campaign.{$group}.{$code}.body", $params, $locale),
        ];
    }

    public function formatDate(CarbonImmutable $date): string
    {
        return $date->format('d.m.Y');
    }
}
