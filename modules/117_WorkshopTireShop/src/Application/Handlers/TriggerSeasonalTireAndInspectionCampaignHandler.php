<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Handlers;

use App\Models\Contact;
use Carbon\CarbonImmutable;
use Illuminate\Database\UniqueConstraintViolationException;
use Modules\WorkshopTireShop\Application\Commands\TriggerSeasonalTireAndInspectionCampaignCommand;
use Modules\WorkshopTireShop\Application\Services\BookingLinkSigner;
use Modules\WorkshopTireShop\Application\Services\CampaignMessageComposer;
use Modules\WorkshopTireShop\Application\Services\CampaignSettingsService;
use Modules\WorkshopTireShop\Application\Services\CompanyContext;
use Modules\WorkshopTireShop\Application\Services\VehicleService;
use Modules\WorkshopTireShop\Domain\Contracts\Clock;
use Modules\WorkshopTireShop\Domain\Enums\CampaignChannel;
use Modules\WorkshopTireShop\Domain\Enums\CampaignKind;
use Modules\WorkshopTireShop\Domain\Enums\DepositStatus;
use Modules\WorkshopTireShop\Domain\Enums\DispatchStatus;
use Modules\WorkshopTireShop\Domain\Enums\SeasonType;
use Modules\WorkshopTireShop\Domain\Services\CampaignWindowSelector;
use Modules\WorkshopTireShop\Domain\ValueObjects\CampaignMessage;
use Modules\WorkshopTireShop\Infrastructure\Channels\ChannelRegistry;
use Modules\WorkshopTireShop\Models\CampaignDispatch;
use Modules\WorkshopTireShop\Models\CampaignRun;
use Modules\WorkshopTireShop\Models\TireDeposit;
use Modules\WorkshopTireShop\Models\Vehicle;

/**
 * Seasonal tire and inspection campaign of one company for a day. Inspection reminders: vehicles whose next inspection date is exactly a window (60, 30 or 15
 * days by default) away. Season reminders: sets still on the rack for the season that starts in exactly a window of days (summer sets before 15 March, winter
 * sets before 1 October by default). Idempotent per vehicle, kind, window and occurrence (unique key of the dispatch): running it twice on the same day, or
 * again after a failure of the scheduler, never reminds a customer twice. Each reminder goes out through the first channel of the settings that the customer
 * can be reached on, with the booking deep link.
 */
final readonly class TriggerSeasonalTireAndInspectionCampaignHandler
{
    public function __construct(
        private CampaignSettingsService $settings,
        private CampaignWindowSelector $selector,
        private VehicleService $vehicles,
        private ChannelRegistry $channels,
        private BookingLinkSigner $links,
        private CampaignMessageComposer $composer,
        private CompanyContext $company,
        private Clock $clock,
    ) {
    }

    /**
     * @return array{run: CampaignRun|null, disabled: bool, candidates: list<array<string, mixed>>, counts: array{candidates: int, dispatched: int, skipped: int, failed: int}}
     */
    public function handle(TriggerSeasonalTireAndInspectionCampaignCommand $command): array
    {
        $settings = $this->settings->effective();
        $counts = ['candidates' => 0, 'dispatched' => 0, 'skipped' => 0, 'failed' => 0];

        if ($command->trigger === 'scheduler' && ! $settings['enabled']) {
            return ['run' => null, 'disabled' => true, 'candidates' => [], 'counts' => $counts];
        }

        $today = ($command->today ?? $this->clock->today())->startOfDay();

        if (! $command->dryRun) {
            $this->vehicles->refreshStaleInspectionDates();
        }

        $candidates = $this->candidates($today, $settings);
        $counts['candidates'] = count($candidates);

        $run = $command->dryRun ? null : CampaignRun::query()->create([
            'run_date' => $today->toDateString(), 'trigger' => $command->trigger, 'dry_run' => false, 'candidates_count' => $counts['candidates'],
            'started_at' => $this->clock->now(), 'triggered_by' => $command->userId,
        ]);

        $summary = [];

        foreach ($candidates as $candidate) {
            $row = [
                'kind' => $candidate['kind']->value, 'window_days' => $candidate['window'], 'period' => $candidate['period'], 'vehicle_id' => (string) $candidate['vehicle']->id,
                'license_plate' => $candidate['vehicle']->license_plate, 'customer_id' => $candidate['vehicle']->customer_id, 'deposit_id' => $candidate['deposit']?->id,
            ];

            if ($command->dryRun) {
                $summary[] = $row + ['status' => 'would_send'];

                continue;
            }

            $status = $this->dispatch($candidate, $run, $settings);
            $counts[$status]++;
            $summary[] = $row + ['status' => $status];
        }

        $run?->update(['dispatched_count' => $counts['dispatched'], 'skipped_count' => $counts['skipped'], 'failed_count' => $counts['failed'], 'finished_at' => $this->clock->now()]);

        return ['run' => $run?->refresh(), 'disabled' => false, 'candidates' => $summary, 'counts' => $counts];
    }

    /**
     * @param  array<string, mixed>  $settings
     * @return list<array{kind: CampaignKind, window: int, period: string, date: CarbonImmutable, season: SeasonType|null, vehicle: Vehicle, deposit: TireDeposit|null}>
     */
    private function candidates(CarbonImmutable $today, array $settings): array
    {
        $candidates = [];
        $horizon = $settings['inspection_windows'] === [] ? 0 : max($settings['inspection_windows']);

        $due = Vehicle::query()->with('customer')
            ->whereNotNull('next_inspection_due_date')
            ->whereDate('next_inspection_due_date', '>=', $today->toDateString())
            ->whereDate('next_inspection_due_date', '<=', $today->addDays($horizon)->toDateString())
            ->get();

        foreach ($due as $vehicle) {
            $date = CarbonImmutable::parse($vehicle->next_inspection_due_date->toDateString());
            $window = $this->selector->inspectionWindow($today, $date, $settings['inspection_windows']);

            if ($window !== null) {
                $candidates[] = ['kind' => CampaignKind::INSPECTION, 'window' => $window, 'period' => $date->toDateString(), 'date' => $date, 'season' => null, 'vehicle' => $vehicle, 'deposit' => null];
            }
        }

        foreach ($this->selector->seasonHits($today, $settings['season_windows'], $settings['season_switch']) as $hit) {
            $seen = [];

            $deposits = TireDeposit::query()->with('vehicle.customer')
                ->where('status', DepositStatus::CHECKED_IN->value)
                ->where('season_type', $hit['season']->value)
                ->orderBy('checked_in_at')
                ->get();

            foreach ($deposits as $deposit) {
                if ($deposit->vehicle === null || isset($seen[$deposit->vehicle_id])) {
                    continue;
                }

                $seen[$deposit->vehicle_id] = true;
                $candidates[] = [
                    'kind' => CampaignKind::SEASON, 'window' => $hit['window'], 'period' => $hit['switch_date']->toDateString(), 'date' => $hit['switch_date'],
                    'season' => $hit['season'], 'vehicle' => $deposit->vehicle, 'deposit' => $deposit,
                ];
            }
        }

        return $candidates;
    }

    /**
     * @param  array{kind: CampaignKind, window: int, period: string, date: CarbonImmutable, season: SeasonType|null, vehicle: Vehicle, deposit: TireDeposit|null}  $candidate
     * @param  array<string, mixed>  $settings
     * @return 'dispatched'|'skipped'|'failed'
     */
    private function dispatch(array $candidate, ?CampaignRun $run, array $settings): string
    {
        $vehicle = $candidate['vehicle'];
        $key = ['vehicle_id' => (string) $vehicle->id, 'kind' => $candidate['kind']->value, 'window_days' => $candidate['window'], 'period' => $candidate['period']];
        $existing = CampaignDispatch::query()->where($key)->first();

        if ($existing !== null && in_array($existing->status, [DispatchStatus::SENT, DispatchStatus::SKIPPED], true)) {
            return 'skipped';
        }

        try {
            $dispatch = $existing ?? CampaignDispatch::query()->create($key + [
                'campaign_run_id' => $run?->id, 'deposit_id' => $candidate['deposit']?->id, 'customer_id' => $vehicle->customer_id, 'status' => DispatchStatus::PENDING->value,
            ]);
        } catch (UniqueConstraintViolationException) {
            return 'skipped';
        }

        $customer = $vehicle->customer;

        if (! $customer instanceof Contact) {
            $dispatch->update(['status' => DispatchStatus::SKIPPED->value, 'error' => 'no_customer', 'campaign_run_id' => $run?->id]);

            return 'skipped';
        }

        $locale = $this->company->language((string) ($customer->document_language ?: app()->getLocale()));
        $link = $this->links->link($vehicle->license_plate, $settings['booking_base_url']);
        $template = (string) $settings['template_codes'][$candidate['kind'] === CampaignKind::INSPECTION ? 'inspection' : 'season'];
        $message = $this->composer->compose($candidate['kind'], $candidate['season'], $template, $locale, [
            'name' => $this->company->customerName($customer), 'plate' => $vehicle->license_plate, 'date' => $this->composer->formatDate($candidate['date']),
            'days' => $candidate['window'], 'link' => $link,
        ]);

        $lastError = 'no_recipient';

        foreach ($settings['channels'] as $name) {
            $channel = CampaignChannel::tryFrom((string) $name);
            $recipient = $channel === null ? '' : trim((string) ($channel === CampaignChannel::EMAIL ? $customer->email : $customer->phone));

            if ($channel === null || $recipient === '') {
                continue;
            }

            $error = $this->channels->adapter($channel)->send(new CampaignMessage($recipient, $message['subject'], $message['body'], $locale, (string) $dispatch->id, $this->company->tenantId()));

            if ($error === null) {
                $dispatch->update([
                    'status' => DispatchStatus::SENT->value, 'channel' => $channel->value, 'sent_at' => $this->clock->now(), 'booking_link' => $link, 'error' => null,
                    'campaign_run_id' => $run?->id,
                ]);

                return 'dispatched';
            }

            $lastError = $error;
        }

        $status = $lastError === 'no_recipient' ? DispatchStatus::SKIPPED : DispatchStatus::FAILED;
        $dispatch->update(['status' => $status->value, 'error' => mb_substr($lastError, 0, 480), 'booking_link' => $link, 'campaign_run_id' => $run?->id]);

        return $status === DispatchStatus::FAILED ? 'failed' : 'skipped';
    }
}
