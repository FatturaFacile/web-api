<?php

declare(strict_types=1);

namespace Modules\SolarOm\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\SolarOm\Domain\Services\WashingCertifier;
use Modules\SolarOm\Exceptions\SolarOmException;
use Modules\SolarOm\Models\Campaign;
use Modules\SolarOm\Models\DailyMetric;
use Modules\SolarOm\Models\PlantTwin;

/**
 * Washing and mowing campaigns: scheduling, the execution log with the rinse water conductivity, and the certification of a
 * washing (7 days before against 7 days after, on comparable irradiance).
 */
final class CampaignHandler
{
    public function __construct(private readonly WashingCertifier $certifier) {}

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws SolarOmException plant_not_found
     */
    public function schedule(string $plantId, array $data, ?string $userId): Campaign
    {
        $plant = PlantTwin::query()->find($plantId) ?? throw SolarOmException::because('plant_not_found', [], 404);
        $type = (string) $data['campaign_type'];
        $cost = isset($data['cost']) ? (float) $data['cost'] : ($type === 'panel_washing' ? round((float) $plant->washing_cost_per_kwp * (float) $plant->nominal_power_kwp, 2) : 0.0);

        return Campaign::query()->create([
            'plant_id' => $plant->id,
            'code' => ($type === 'panel_washing' ? 'WSH-' : 'MOW-').now()->format('Ymd').'-'.Str::upper(Str::random(4)),
            'campaign_type' => $type,
            'cleaning_method' => $data['cleaning_method'] ?? ($type === 'panel_washing' ? 'ro_water_rotating_brushes' : null),
            'status' => 'scheduled',
            'proposal_reason' => 'manual',
            'scheduled_date' => $data['scheduled_date'],
            'cost' => $cost,
            'currency' => $plant->currency,
            'notes' => $data['notes'] ?? null,
            'created_by' => $userId,
        ]);
    }

    /**
     * Confirms a proposal into the calendar.
     *
     * @throws SolarOmException campaign_not_found, campaign_invalid_transition
     */
    public function plan(string $campaignId, string $scheduledDate, ?string $cleaningMethod, ?string $userId): Campaign
    {
        $campaign = Campaign::query()->find($campaignId) ?? throw SolarOmException::because('campaign_not_found', [], 404);

        if (! in_array($campaign->status, ['proposed', 'scheduled'], true)) {
            throw SolarOmException::because('campaign_invalid_transition', ['status' => $campaign->status]);
        }

        $campaign->update(['status' => 'scheduled', 'scheduled_date' => $scheduledDate, 'cleaning_method' => $cleaningMethod ?? $campaign->cleaning_method, 'updated_by' => $userId]);

        return $campaign;
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws SolarOmException campaign_not_found, campaign_invalid_transition
     */
    public function execute(string $campaignId, array $data, ?string $userId): Campaign
    {
        $campaign = Campaign::query()->find($campaignId) ?? throw SolarOmException::because('campaign_not_found', [], 404);

        if (! in_array($campaign->status, ['proposed', 'scheduled'], true)) {
            throw SolarOmException::because('campaign_invalid_transition', ['status' => $campaign->status]);
        }

        $conductivity = isset($data['water_conductivity_us_cm']) ? (float) $data['water_conductivity_us_cm'] : null;
        $campaign->update([
            'status' => 'executed',
            'executed_on' => $data['executed_on'],
            'cleaning_method' => $data['cleaning_method'] ?? $campaign->cleaning_method,
            'water_conductivity_us_cm' => $conductivity,
            'water_quality_ok' => $campaign->campaign_type === 'panel_washing' ? $this->certifier->waterQualityOk($conductivity, (float) config('solar_om.max_water_conductivity_us_cm')) : null,
            'cost' => isset($data['cost']) ? (float) $data['cost'] : $campaign->cost,
            'notes' => $data['notes'] ?? $campaign->notes,
            'updated_by' => $userId,
        ]);

        return $campaign;
    }

    /**
     * Verifies the yield recovery of an executed washing and issues the client-ready certification.
     *
     * @throws SolarOmException campaign_not_found, campaign_not_washing, campaign_not_executed, campaign_insufficient_data
     */
    public function certify(string $campaignId, ?string $userId): Campaign
    {
        return DB::transaction(function () use ($campaignId, $userId): Campaign {
            $campaign = Campaign::query()->whereKey($campaignId)->lockForUpdate()->first() ?? throw SolarOmException::because('campaign_not_found', [], 404);

            if ($campaign->campaign_type !== 'panel_washing') {
                throw SolarOmException::because('campaign_not_washing');
            }

            if (! in_array($campaign->status, ['executed', 'certified'], true) || $campaign->executed_on === null) {
                throw SolarOmException::because('campaign_not_executed');
            }

            $plant = PlantTwin::query()->findOrFail($campaign->plant_id);
            $window = (int) config('solar_om.washing_window_days');
            $executed = CarbonImmutable::parse($campaign->executed_on);
            $pre = $this->comparableDays($plant->id, $executed->subDays(40), $executed->subDay(), $window, true);
            $post = $this->comparableDays($plant->id, $executed->addDay(), $executed->addDays(40), $window, false);
            $verification = $this->certifier->verify(array_column($pre, 'pr'), array_column($post, 'pr'), array_column($post, 'h'), (float) $plant->nominal_power_kwp, (float) $plant->energy_tariff, (float) $campaign->cost, (int) config('solar_om.washing_projection_days'));

            if (! $verification['enough_data']) {
                throw SolarOmException::because('campaign_insufficient_data');
            }

            $campaign->update([
                'status' => 'certified',
                'pr_7d_pre_cleaning' => $verification['pr_pre'],
                'pr_7d_post_cleaning' => $verification['pr_post'],
                'pr_gain_percent' => $verification['gain_percent'],
                'recovered_kwh' => $verification['recovered_kwh'],
                'roi_payback_days' => $verification['payback_days'],
                'certified_at' => now(),
                'updated_by' => $userId,
                'certification' => [
                    'campaign_code' => $campaign->code,
                    'plant' => ['code' => $plant->code, 'name' => $plant->name, 'country' => $plant->country, 'nominal_power_kwp' => (float) $plant->nominal_power_kwp],
                    'executed_on' => $executed->toDateString(),
                    'cleaning_method' => $campaign->cleaning_method,
                    'water' => ['conductivity_us_cm' => $campaign->water_conductivity_us_cm, 'limit_us_cm' => (float) config('solar_om.max_water_conductivity_us_cm'), 'compliant' => $campaign->water_quality_ok],
                    'pr_pre_7d' => $verification['pr_pre'],
                    'pr_post_7d' => $verification['pr_post'],
                    'pr_gain_percent' => $verification['gain_percent'],
                    'days_pre' => count($pre),
                    'days_post' => count($post),
                    'recovered_kwh_per_day' => $verification['recovered_kwh_per_day'],
                    'recovered_kwh_projection' => $verification['recovered_kwh'],
                    'projection_days' => (int) config('solar_om.washing_projection_days'),
                    'payback_days' => $verification['payback_days'],
                    'cost' => (float) $campaign->cost,
                    'currency' => $campaign->currency,
                    'issued_at' => now()->toIso8601String(),
                ],
            ]);

            return $campaign;
        });
    }

    /**
     * The temperature corrected PR and irradiation of the comparable days: the `limit` nearest to the washing.
     *
     * @return list<array{pr: float, h: float}>
     */
    private function comparableDays(string $plantId, CarbonImmutable $from, CarbonImmutable $to, int $limit, bool $nearestLast): array
    {
        $rows = DailyMetric::query()->where('plant_id', $plantId)->whereNull('inverter_id')->whereNotNull('temperature_corrected_pr')
            ->where('h_poa_kwh_m2', '>=', (float) config('solar_om.min_comparable_irradiation'))
            ->whereDate('metric_date', '>=', $from->toDateString())->whereDate('metric_date', '<=', $to->toDateString())
            ->orderBy('metric_date', $nearestLast ? 'desc' : 'asc')->limit($limit)->get();

        return $rows->map(static fn (DailyMetric $row): array => ['pr' => (float) $row->temperature_corrected_pr, 'h' => (float) $row->h_poa_kwh_m2])->values()->all();
    }
}
