<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Modules\SoftwareMspOperations\Domain\Enums\BillingLineKind;
use Modules\SoftwareMspOperations\Domain\Enums\CloudStatus;
use Modules\SoftwareMspOperations\Domain\Enums\SeatEventStatus;
use Modules\SoftwareMspOperations\Domain\Enums\SeatEventType;
use Modules\SoftwareMspOperations\Domain\Exceptions\MspException;
use Modules\SoftwareMspOperations\Domain\Services\BillingPeriods;
use Modules\SoftwareMspOperations\Domain\Services\ProRataCalculator;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;
use Modules\SoftwareMspOperations\Domain\ValueObjects\ProRataResult;
use Modules\SoftwareMspOperations\Models\MspCloudSubscription;
use Modules\SoftwareMspOperations\Models\SubscriptionSeatEvent;
use Modules\SoftwareMspOperations\Notifications\MspAlertNotification;

/**
 * Cloud / SaaS subscriptions resold to the customers (Microsoft CSP / NCE, Google Workspace, backup, cybersecurity): the seat or GB count, the mid-period
 * upgrades and downgrades with their daily pro-rata, and the recurring seat fees staged for the customer invoice. The selling price is per unit and per
 * billing cycle of the subscription.
 */
final class CloudSubscriptionService
{
    private const array FIELDS = [
        'customer_id', 'msp_contract_id', 'subscription_id', 'vendor', 'sku', 'product_name', 'distributor_ref', 'unit', 'quantity', 'unit_price', 'unit_cost',
        'billing_cycle', 'billing_anchor', 'started_on', 'currency', 'tax_rate', 'notes',
    ];

    public function __construct(
        private readonly ProRataCalculator $proRata,
        private readonly BillingPeriods $periods,
        private readonly BillingLineWriter $lines,
        private readonly MspNotifier $notifier,
    ) {}

    // ------------------------------------------------------------------ subscriptions

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, MspCloudSubscription>
     */
    public function search(array $filters, int $perPage): LengthAwarePaginator
    {
        return MspCloudSubscription::query()
            ->with('customer')
            ->withCount(['seatEvents as pending_events' => static fn (Builder $query) => $query->where('status', SeatEventStatus::PENDING_APPROVAL->value)])
            ->when(! empty($filters['customer_id']), static fn (Builder $query) => $query->where('customer_id', (string) $filters['customer_id']))
            ->when(! empty($filters['vendor']), static fn (Builder $query) => $query->where('vendor', (string) $filters['vendor']))
            ->when(! empty($filters['status']), static fn (Builder $query) => $query->where('status', (string) $filters['status']))
            ->when(! empty($filters['search']), static function (Builder $query) use ($filters): void {
                $term = '%'.strtolower((string) $filters['search']).'%';
                $query->where(static fn (Builder $inner) => $inner->whereRaw('LOWER(product_name) LIKE ?', [$term])->orWhereRaw('LOWER(sku) LIKE ?', [$term]));
            })
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    /**
     * @throws MspException subscription_not_found
     */
    public function find(string $id): MspCloudSubscription
    {
        return MspCloudSubscription::query()->with('customer')->withCount(['seatEvents as pending_events' => static fn (Builder $query) => $query->where('status', SeatEventStatus::PENDING_APPROVAL->value)])->find($id) ?? throw MspException::because('subscription_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): MspCloudSubscription
    {
        $data['billing_anchor'] ??= $data['started_on'];

        return DB::transaction(function () use ($data, $userId): MspCloudSubscription {
            $subscription = MspCloudSubscription::query()->create(Arr::only($data, self::FIELDS) + [
                'status' => CloudStatus::ACTIVE,
                'currency' => 'EUR',
                'tax_rate' => $this->defaultTaxRate(),
                'created_by' => $userId,
            ]);

            SubscriptionSeatEvent::query()->create($this->eventAttributes(
                $subscription,
                SeatEventType::INITIAL,
                SeatEventStatus::APPLIED,
                '0',
                (string) $subscription->getRawOriginal('quantity'),
                CarbonImmutable::parse((string) $subscription->getRawOriginal('started_on')),
                $this->proRata->calculate(...$this->periodArgs($subscription, CarbonImmutable::parse((string) $subscription->getRawOriginal('started_on')), '0')),
                'staff',
                $userId,
                null,
            ));

            return $subscription->refresh();
        });
    }

    /**
     * The commercial terms change; the quantity moves only through seat changes.
     *
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): MspCloudSubscription
    {
        $subscription = $this->find($id);
        $subscription->fill(Arr::only($data, array_diff(self::FIELDS, ['quantity', 'billing_anchor', 'started_on'])) + ['updated_by' => $userId])->save();

        return $subscription->refresh();
    }

    /**
     * Ends the subscription: from the effective day it no longer bills, and the unused part of the period already staged is credited pro rata.
     */
    public function cancel(string $id, ?CarbonInterface $effective, ?string $userId): MspCloudSubscription
    {
        $subscription = $this->find($id);

        if ($subscription->status === CloudStatus::CANCELLED) {
            throw MspException::because('subscription_not_active');
        }

        return DB::transaction(function () use ($subscription, $effective, $userId): MspCloudSubscription {
            $day = CarbonImmutable::instance($effective ?? now())->startOfDay();
            $billedThrough = $subscription->billed_through;

            if ($billedThrough !== null && $billedThrough->greaterThan($day)) {
                [$start, $end] = $this->periods->containing($subscription->billing_anchor, $subscription->billing_cycle->months(), $day);

                if ($day->lessThan($end)) {
                    $quantity = (string) $subscription->getRawOriginal('quantity');
                    $price = (string) $subscription->getRawOriginal('unit_price');
                    $credit = $this->proRata->calculate($start, $end, $day->addDay(), '-'.$quantity, $price);
                    $text = (string) __('msp_operations.billing.cancellation', ['product' => $subscription->product_name, 'date' => $day->toDateString()]);
                    $this->lines->stageAmount(BillingLineKind::PRORATA_ADJUSTMENT, 'cancel:'.$subscription->id.':'.$day->toDateString(), $this->lineData($subscription, $quantity, $price, $text, $start, $end), $credit->amount, $userId);
                }
            }

            $subscription->forceFill(['status' => CloudStatus::CANCELLED, 'ended_on' => $day->toDateString(), 'updated_by' => $userId])->save();

            return $subscription->refresh();
        });
    }

    // ------------------------------------------------------------------ seat changes

    /**
     * What a change of quantity would cost, without applying it.
     *
     * @return array<string, mixed>
     *
     * @throws MspException quantity_invalid|quantity_unchanged|effective_date_outside_period|subscription_not_active
     */
    public function preview(MspCloudSubscription $subscription, string $newQuantity, CarbonInterface $effective): array
    {
        [$type, $delta, $result] = $this->plan($subscription, $newQuantity, $effective);
        $tax = Decimal::money(Decimal::div(Decimal::mul($result->amount, (string) $subscription->getRawOriginal('tax_rate'), 8), '100', 8));

        return [
            'event_type' => $type->value,
            'quantity_before' => (float) $subscription->getRawOriginal('quantity'),
            'quantity_after' => (float) $newQuantity,
            'delta_quantity' => (float) $delta,
            ...$result->toArray(),
            'tax_rate' => (float) $subscription->getRawOriginal('tax_rate'),
            'tax_amount' => (float) $tax,
            'gross_amount' => (float) Decimal::add($result->amount, $tax, 2),
            'currency' => (string) $subscription->currency,
            'next_period_amount' => (float) Decimal::money(Decimal::mul($newQuantity, (string) $subscription->getRawOriginal('unit_price'), 8)),
        ];
    }

    /**
     * Records a quantity change. A change made by staff applies at once (unless the customer must approve it); a change asked in the portal waits for staff.
     *
     * @throws MspException
     */
    public function changeSeats(string $subscriptionId, string $newQuantity, CarbonInterface $effective, ?string $reason, string $source, bool $requiresCustomerApproval, ?string $userId, ?string $contactId = null): SubscriptionSeatEvent
    {
        $event = DB::transaction(function () use ($subscriptionId, $newQuantity, $effective, $reason, $source, $requiresCustomerApproval, $userId, $contactId): SubscriptionSeatEvent {
            $subscription = MspCloudSubscription::query()->whereKey($subscriptionId)->lockForUpdate()->firstOrFail();
            [$type, , $result] = $this->plan($subscription, $newQuantity, $effective);
            $pending = $source === 'portal' || $requiresCustomerApproval;
            $event = SubscriptionSeatEvent::query()->create($this->eventAttributes(
                $subscription,
                $type,
                $pending ? SeatEventStatus::PENDING_APPROVAL : SeatEventStatus::APPLIED,
                (string) $subscription->getRawOriginal('quantity'),
                $newQuantity,
                CarbonImmutable::instance($effective),
                $result,
                $source,
                $userId,
                $reason,
                $contactId,
            ));

            if (! $pending) {
                $this->apply($subscription, $event, $userId);
            }

            return $event;
        });

        if ($event->status === SeatEventStatus::PENDING_APPROVAL && $source === 'portal') {
            $subscription = $this->find((string) $event->cloud_subscription_id);
            $this->notifier->notify(MspAlertNotification::SeatRequested, ['product' => $subscription->product_name, 'quantity' => (float) $newQuantity], ['subscription_id' => (string) $subscription->id, 'event_id' => (string) $event->id]);
        }

        return $event->refresh();
    }

    /**
     * Staff approves a seat change asked in the portal, or the customer approves one proposed by staff: the quantity changes and the pro-rata is staged.
     *
     * @throws MspException seat_event_not_pending
     */
    public function approve(string $eventId, ?string $userId): SubscriptionSeatEvent
    {
        return DB::transaction(function () use ($eventId, $userId): SubscriptionSeatEvent {
            $event = SubscriptionSeatEvent::query()->whereKey($eventId)->lockForUpdate()->firstOrFail();

            if ($event->status !== SeatEventStatus::PENDING_APPROVAL) {
                throw MspException::because('seat_event_not_pending');
            }

            $subscription = MspCloudSubscription::query()->whereKey($event->cloud_subscription_id)->lockForUpdate()->firstOrFail();
            // The quantity may have moved since the request: the delta is applied on the current quantity and re-computed at the effective date.
            $target = (string) $event->getRawOriginal('quantity_after');
            [$type, , $result] = $this->plan($subscription, $target, CarbonImmutable::parse((string) $event->getRawOriginal('effective_date')));
            $event->forceFill([
                'event_type' => $type,
                'quantity_before' => (string) $subscription->getRawOriginal('quantity'),
                'delta_quantity' => Decimal::sub($target, (string) $subscription->getRawOriginal('quantity'), 2),
                'prorata_ratio' => $result->ratio,
                'prorata_amount' => $result->amount,
                'active_days' => $result->activeDays,
                'period_days' => $result->periodDays,
                'period_start' => $result->periodStart->toDateString(),
                'period_end' => $result->periodEnd->toDateString(),
            ]);
            $this->apply($subscription, $event, $userId);

            return $event->refresh();
        });
    }

    public function reject(string $eventId, ?string $userId): SubscriptionSeatEvent
    {
        $event = SubscriptionSeatEvent::query()->findOrFail($eventId);

        if ($event->status !== SeatEventStatus::PENDING_APPROVAL) {
            throw MspException::because('seat_event_not_pending');
        }

        $event->forceFill(['status' => SeatEventStatus::REJECTED, 'decided_by' => $userId, 'decided_at' => now()])->save();

        return $event;
    }

    /**
     * @return Collection<int, SubscriptionSeatEvent>
     */
    public function events(string $subscriptionId): Collection
    {
        return SubscriptionSeatEvent::query()->with('subscription.customer')->where('cloud_subscription_id', $subscriptionId)->orderByDesc('effective_date')->orderByDesc('created_at')->get();
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, SubscriptionSeatEvent>
     */
    public function searchEvents(array $filters, int $perPage): LengthAwarePaginator
    {
        return SubscriptionSeatEvent::query()
            ->with('subscription.customer')
            ->when(! empty($filters['status']), static fn (Builder $query) => $query->where('status', (string) $filters['status']))
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    // ------------------------------------------------------------------ recurring fees

    /**
     * Stages the seat fee of the billing period that contains the day for every active subscription (in advance), and of the missed ones before it. The
     * first period of a subscription started mid-period is pro-rated from its start date.
     *
     * @return int lines staged
     */
    public function generateRecurring(?CarbonInterface $asOf, ?string $userId): int
    {
        $day = CarbonImmutable::instance($asOf ?? now())->startOfDay();
        $maxPeriods = (int) config('msp_operations.billing.max_catch_up_periods');
        $staged = 0;

        foreach (MspCloudSubscription::query()->where('status', CloudStatus::ACTIVE->value)->whereDate('started_on', '<=', $day->toDateString())->get() as $subscription) {
            $months = $subscription->billing_cycle->months();
            $cursor = $subscription->billed_through !== null ? CarbonImmutable::instance($subscription->billed_through)->addDay() : CarbonImmutable::instance($subscription->started_on);
            $count = 0;

            while ($cursor->lessThanOrEqualTo($day) && $count++ < $maxPeriods) {
                [$start, $end] = $this->periods->containing($subscription->billing_anchor, $months, $cursor);
                $key = 'seat-fee:'.$subscription->id.':'.$start->toDateString();
                $quantity = (string) $subscription->getRawOriginal('quantity');
                $price = (string) $subscription->getRawOriginal('unit_price');

                if ($subscription->billed_through === null && CarbonImmutable::instance($subscription->started_on)->greaterThan($start)) {
                    $partial = $this->proRata->calculate($start, $end, $subscription->started_on, $quantity, $price);
                    $this->lines->stageAmount(BillingLineKind::SEAT_RECURRING, $key, $this->lineData($subscription, $quantity, $price, $this->feeText($subscription, $start, $end), $start, $end), $partial->amount, $userId);
                } else {
                    $this->lines->stage(BillingLineKind::SEAT_RECURRING, $key, $this->lineData($subscription, $quantity, $price, $this->feeText($subscription, $start, $end), $start, $end), $userId);
                }

                $subscription->forceFill(['billed_through' => $end->toDateString()])->save();
                $staged++;
                $cursor = $end->addDay();
            }
        }

        return $staged;
    }

    /**
     * Current billing period of a subscription as of a day.
     *
     * @return array{start: string, end: string}
     */
    public function currentPeriod(MspCloudSubscription $subscription, ?CarbonInterface $asOf = null): array
    {
        [$start, $end] = $this->periods->containing($subscription->billing_anchor, $subscription->billing_cycle->months(), $asOf ?? now());

        return ['start' => $start->toDateString(), 'end' => $end->toDateString()];
    }

    // ------------------------------------------------------------------ internals

    /**
     * @return array{0: SeatEventType, 1: string, 2: ProRataResult}
     */
    private function plan(MspCloudSubscription $subscription, string $newQuantity, CarbonInterface $effective): array
    {
        if ($subscription->status !== CloudStatus::ACTIVE) {
            throw MspException::because('subscription_not_active');
        }

        if (! is_numeric($newQuantity) || Decimal::isNegative($newQuantity)) {
            throw MspException::because('quantity_invalid');
        }

        $delta = Decimal::sub($newQuantity, (string) $subscription->getRawOriginal('quantity'), 2);

        if (! Decimal::isPositive(Decimal::abs($delta))) {
            throw MspException::because('quantity_unchanged');
        }

        $type = Decimal::isPositive($delta) ? SeatEventType::UPGRADE : SeatEventType::DOWNGRADE;
        [$start, $end] = $this->periods->containing($subscription->billing_anchor, $subscription->billing_cycle->months(), now());
        $day = CarbonImmutable::instance($effective)->startOfDay();

        if ($day->lessThan($start) || $day->greaterThan($end) || $day->lessThan(CarbonImmutable::instance($subscription->started_on))) {
            throw MspException::because('effective_date_outside_period', ['from' => $start->toDateString(), 'to' => $end->toDateString()]);
        }

        return [$type, $delta, $this->proRata->calculate($start, $end, $day, $delta, (string) $subscription->getRawOriginal('unit_price'))];
    }

    /**
     * @return array{0: CarbonImmutable, 1: CarbonImmutable, 2: CarbonImmutable, 3: string, 4: string}
     */
    private function periodArgs(MspCloudSubscription $subscription, CarbonImmutable $day, string $delta): array
    {
        [$start, $end] = $this->periods->containing($subscription->billing_anchor, $subscription->billing_cycle->months(), $day);

        return [$start, $end, $day, $delta, (string) $subscription->getRawOriginal('unit_price')];
    }

    private function apply(MspCloudSubscription $subscription, SubscriptionSeatEvent $event, ?string $userId): void
    {
        $afterQuantity = (string) $event->getRawOriginal('quantity_after');
        $period = CarbonImmutable::parse((string) $event->getRawOriginal('period_start'));
        $periodEnd = CarbonImmutable::parse((string) $event->getRawOriginal('period_end'));
        $amount = (string) $event->getRawOriginal('prorata_amount');
        $deltaQuantity = (string) $event->getRawOriginal('delta_quantity');
        $unitPrice = (string) $subscription->getRawOriginal('unit_price');

        $subscription->forceFill(['quantity' => $afterQuantity, 'updated_by' => $userId])->save();

        // Only what was already billed for the period is adjusted: the fee of a period not yet staged is staged at the new quantity.
        $line = null;
        if ($subscription->billed_through !== null && CarbonImmutable::instance($subscription->billed_through)->greaterThanOrEqualTo($period)) {
            $line = $this->lines->stageAmount(
                BillingLineKind::PRORATA_ADJUSTMENT,
                'seat-event:'.$event->id,
                $this->lineData($subscription, $deltaQuantity, $unitPrice, (string) __('msp_operations.billing.seat_change', [
                    'product' => $subscription->product_name,
                    'delta' => $deltaQuantity,
                    'from' => CarbonImmutable::parse((string) $event->getRawOriginal('effective_date'))->toDateString(),
                    'to' => $periodEnd->toDateString(),
                ]), $period, $periodEnd, (string) $event->id),
                $amount,
                $userId,
            );
        }

        $event->forceFill([
            'status' => SeatEventStatus::APPLIED,
            'billing_line_id' => $line?->id,
            'decided_by' => $userId,
            'decided_at' => now(),
        ])->save();
    }

    /**
     * @return array<string, mixed>
     */
    private function eventAttributes(MspCloudSubscription $subscription, SeatEventType $type, SeatEventStatus $status, string $before, string $after, CarbonImmutable $effective, ProRataResult $result, string $source, ?string $userId, ?string $reason, ?string $contactId = null): array
    {
        return [
            'cloud_subscription_id' => (string) $subscription->id,
            'event_type' => $type,
            'status' => $status,
            'source' => $source,
            'delta_quantity' => Decimal::sub($after, $before, 2),
            'quantity_before' => $before,
            'quantity_after' => $after,
            'effective_date' => $effective->toDateString(),
            'unit_price' => (string) $subscription->getRawOriginal('unit_price'),
            'period_start' => $result->periodStart->toDateString(),
            'period_end' => $result->periodEnd->toDateString(),
            'period_days' => $result->periodDays,
            'active_days' => $result->activeDays,
            'prorata_ratio' => $result->ratio,
            'prorata_amount' => $type === SeatEventType::INITIAL ? '0' : $result->amount,
            'requested_by_contact_id' => $contactId,
            'decided_by' => $status === SeatEventStatus::APPLIED ? $userId : null,
            'decided_at' => $status === SeatEventStatus::APPLIED ? now() : null,
            'reason' => $reason,
            'created_by' => $userId,
        ];
    }

    /**
     * @return array{customer_id: string|null, description: string, quantity: string, unit_price: string, tax_rate: string, currency: string, period_start: string, period_end: string, cloud_subscription_id: string, msp_contract_id: string|null, seat_event_id?: string|null}
     */
    private function lineData(MspCloudSubscription $subscription, string $quantity, string $unitPrice, string $description, CarbonInterface $start, CarbonInterface $end, ?string $eventId = null): array
    {
        return [
            'customer_id' => $subscription->customer_id,
            'description' => $description,
            'quantity' => $quantity,
            'unit_price' => $unitPrice,
            'tax_rate' => (string) $subscription->getRawOriginal('tax_rate'),
            'currency' => (string) $subscription->currency,
            'period_start' => $start->toDateString(),
            'period_end' => $end->toDateString(),
            'cloud_subscription_id' => (string) $subscription->id,
            'msp_contract_id' => $subscription->msp_contract_id,
            'seat_event_id' => $eventId,
        ];
    }

    private function feeText(MspCloudSubscription $subscription, CarbonInterface $start, CarbonInterface $end): string
    {
        return (string) __('msp_operations.billing.seat_fee', ['product' => $subscription->product_name, 'from' => $start->toDateString(), 'to' => $end->toDateString()]);
    }

    private function defaultTaxRate(): string
    {
        $tenant = Tenant::query()->find(app(TenantContext::class)->getTenantId());

        return in_array($tenant?->country, ['CH', 'LI'], true) ? (string) config('msp_operations.billing.swiss_tax_rate') : (string) config('msp_operations.billing.default_tax_rate');
    }
}
