<?php

declare(strict_types=1);

namespace Modules\Associations\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\Associations\Enums\FeeCampaignItemStatus;
use Modules\Associations\Enums\FeeCampaignStatus;
use Modules\Associations\Enums\FeeChannel;
use Modules\Associations\Enums\InstalmentStatus;
use Modules\Associations\Enums\MembershipStatus;
use Modules\Associations\Enums\MemberStatus;
use Modules\Associations\Enums\NonProfitJurisdiction;
use Modules\Associations\Exceptions\AssociationException;
use Modules\Associations\Jobs\RunFeeCampaignJob;
use Modules\Associations\Models\AssociationSetting;
use Modules\Associations\Models\FeeAssignment;
use Modules\Associations\Models\FeeCampaign;
use Modules\Associations\Models\FeeCampaignItem;
use Modules\Associations\Models\FeeInstalment;
use Modules\Associations\Models\Member;
use Modules\Associations\Models\Membership;
use Modules\Associations\Support\JurisdictionResolver;
use Modules\Associations\Support\Money;
use Throwable;

/**
 * The yearly membership fee run. A preview lists what every member would be charged (the price of the plan of the membership type, the family discount of
 * the position in the household, honorary members and types without a plan waived); the run creates one fee assignment per member with the existing fee
 * service and tracks the progress, in one request for a small register and on the queue for a large one. The notices (QR-bill in Switzerland) are rendered
 * from the items by the notice service.
 */
final class FeeCampaignService
{
    public const string HonoraryCode = 'HONORARY';

    public function __construct(
        private readonly FeeService $fees,
        private readonly PaymentLinkService $paymentLinks,
        private readonly JurisdictionResolver $jurisdiction,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @param  array{fiscal_year: int, due_date: string, membership_type_ids?: ?list<string>}  $criteria
     * @return list<array<string, mixed>>
     */
    public function preview(array $criteria): array
    {
        $dueOn = CarbonImmutable::parse($criteria['due_date']);
        $endsOn = $dueOn->addYear()->subDay();
        $rows = [];
        $chargedInFamily = [];

        foreach ($this->eligible((int) $criteria['fiscal_year'], $criteria['membership_type_ids'] ?? null) as $membership) {
            $member = $membership->member;
            $type = $membership->membershipType;
            $plan = $type->feePlan;
            $waive = $this->waiveReason($type->code, $plan?->amount);
            $row = [
                'member_id' => $member->id,
                'membership_id' => $membership->id,
                'member_name' => $this->name($member),
                'membership_type_id' => $type->id,
                'membership_type' => $type->name,
                'fee_plan_id' => $plan?->id,
                'family_id' => $member->family_id,
                'position' => null,
                'base_amount' => '0.00',
                'discount_percentage' => '0.00',
                'discount_amount' => '0.00',
                'final_amount' => '0.00',
                'status' => $waive === null ? FeeCampaignItemStatus::Pending->value : FeeCampaignItemStatus::Waived->value,
                'waive_reason' => $waive,
            ];

            if ($waive === null && $plan !== null) {
                $extra = $member->family_id === null ? 0 : ($chargedInFamily[$member->family_id] ?? 0);
                $quote = $this->fees->quote($member, $plan, $dueOn, $endsOn, $extra);

                if ($member->family_id !== null) {
                    $chargedInFamily[$member->family_id] = $extra + 1;
                }

                $row = [...$row, 'position' => $quote['position'], 'base_amount' => $quote['gross'], 'discount_percentage' => $quote['percentage'], 'discount_amount' => $quote['discount'], 'final_amount' => $quote['net']];
            }

            $rows[] = $row;
        }

        return $rows;
    }

    /**
     * @param  array{fiscal_year: int, campaign_name: string, billing_date: string, due_date: string, payment_channel?: ?string, include_open_amount_donation_slip?: bool, membership_type_ids?: ?list<string>}  $data
     */
    public function create(array $data): FeeCampaign
    {
        $jurisdiction = $this->jurisdiction->current();
        $channel = $this->channel($jurisdiction, $data['payment_channel'] ?? null);
        $open = (bool) ($data['include_open_amount_donation_slip'] ?? false);

        if ($open && $jurisdiction !== NonProfitJurisdiction::Switzerland) {
            throw new AssociationException(__('association_nonprofit.open_amount_only_ch'));
        }

        return FeeCampaign::create([
            'fiscal_year' => $data['fiscal_year'],
            'campaign_name' => $data['campaign_name'],
            'billing_date' => $data['billing_date'],
            'due_date' => $data['due_date'],
            'jurisdiction' => $jurisdiction->value,
            'payment_channel' => $channel,
            'include_open_amount_donation_slip' => $open,
            'membership_type_ids' => $data['membership_type_ids'] ?? null,
            'status' => FeeCampaignStatus::Draft,
        ]);
    }

    /**
     * Starts the run: the items are created from the preview, then processed here for a small register and on the queue for a large one.
     */
    public function start(FeeCampaign $campaign): FeeCampaign
    {
        if ($campaign->status !== FeeCampaignStatus::Draft) {
            throw AssociationException::conflict(__('association_nonprofit.campaign_not_draft'));
        }

        $rows = $this->preview(['fiscal_year' => $campaign->fiscal_year, 'due_date' => $campaign->due_date->toDateString(), 'membership_type_ids' => $campaign->membership_type_ids]);

        if ($rows === []) {
            throw new AssociationException(__('association_nonprofit.campaign_no_members'));
        }

        DB::transaction(function () use ($campaign, $rows): void {
            foreach ($rows as $row) {
                FeeCampaignItem::create([
                    'campaign_id' => $campaign->id,
                    'member_id' => $row['member_id'],
                    'base_amount' => $row['base_amount'],
                    'discount_amount' => $row['discount_amount'],
                    'final_amount' => $row['final_amount'],
                    'payment_channel' => $campaign->payment_channel,
                    'status' => $row['status'],
                    'waive_reason' => $row['waive_reason'],
                ]);
            }

            $campaign->update(['status' => FeeCampaignStatus::Processing, 'members_count' => count($rows), 'started_at' => now()]);
        });

        if (count($rows) > AssociationSetting::current()->fee_campaign_queue_threshold) {
            RunFeeCampaignJob::dispatch((string) $this->tenantContext->getTenantId(), $campaign->id);

            return $campaign->refresh();
        }

        return $this->process($campaign);
    }

    /**
     * Charges every pending (or failed, on a retry) item of the campaign and closes it.
     */
    public function process(FeeCampaign $campaign): FeeCampaign
    {
        $campaign->update(['status' => FeeCampaignStatus::Processing]);
        $memberships = $this->memberships($campaign);

        FeeCampaignItem::query()->where('campaign_id', $campaign->id)
            ->whereIn('status', [FeeCampaignItemStatus::Pending->value, FeeCampaignItemStatus::Failed->value])
            ->orderBy('created_at')->orderBy('id')
            ->get()
            ->each(function (FeeCampaignItem $item) use ($campaign, $memberships): void {
                $this->charge($campaign, $item, $memberships[$item->member_id] ?? null);
                $campaign->increment('processed_count');
            });

        return $this->refreshTotals($campaign);
    }

    /**
     * Totals and status from the items and from what the members paid on the instalments.
     */
    public function refreshTotals(FeeCampaign $campaign): FeeCampaign
    {
        $items = FeeCampaignItem::query()->where('campaign_id', $campaign->id)->with('assignment.instalments')->get();
        $billed = '0.00';
        $collected = '0.00';

        foreach ($items as $item) {
            if (in_array($item->status, [FeeCampaignItemStatus::Waived, FeeCampaignItemStatus::Failed, FeeCampaignItemStatus::Pending], true)) {
                continue;
            }

            $billed = Money::add($billed, Money::normalize((string) $item->final_amount));
            $paid = $item->assignment === null ? '0.00' : $item->assignment->instalments->reduce(static fn (string $total, FeeInstalment $instalment): string => Money::add($total, Money::normalize((string) $instalment->paid_amount)), '0.00');
            $collected = Money::add($collected, $paid);

            if ($item->status === FeeCampaignItemStatus::Invoiced && $item->assignment !== null && $item->assignment->instalments->every(static fn (FeeInstalment $instalment): bool => $instalment->status === InstalmentStatus::Paid)) {
                $item->update(['status' => FeeCampaignItemStatus::Paid]);
            }
        }

        $failed = $items->where('status', FeeCampaignItemStatus::Failed)->count();
        $open = $items->where('status', FeeCampaignItemStatus::Pending)->count();
        $status = $open > 0 ? FeeCampaignStatus::Processing : ($failed > 0 ? FeeCampaignStatus::PartiallyFailed : FeeCampaignStatus::Completed);
        $draft = $campaign->status === FeeCampaignStatus::Draft;
        $campaign->update([
            'status' => $draft ? FeeCampaignStatus::Draft : $status,
            'generated_invoices_count' => $items->whereIn('status', [FeeCampaignItemStatus::Invoiced, FeeCampaignItemStatus::Paid])->count(),
            'total_billed_amount' => $billed,
            'total_collected_amount' => $collected,
            'finished_at' => $open === 0 && ! $draft ? now() : null,
        ]);

        return $campaign->refresh();
    }

    /**
     * Counters and the percentage done of a campaign, for the progress bar of the wizard.
     *
     * @return array<string, mixed>
     */
    public function summary(FeeCampaign $campaign): array
    {
        $campaign = $campaign->status === FeeCampaignStatus::Draft ? $campaign : $this->refreshTotals($campaign);
        $byStatus = FeeCampaignItem::query()->where('campaign_id', $campaign->id)->selectRaw('status, COUNT(*) as total')->groupBy('status')->pluck('total', 'status');
        $billed = Money::normalize((string) $campaign->total_billed_amount);

        return [
            'campaign' => $campaign->toArray(),
            'items_by_status' => $byStatus->map(static fn (mixed $total): int => (int) $total)->all(),
            'progress_percent' => $campaign->members_count === 0 ? 0 : (int) floor(($campaign->processed_count / $campaign->members_count) * 100),
            'collection_rate' => Money::isPositive($billed) ? (float) bcmul(bcdiv(Money::normalize((string) $campaign->total_collected_amount), $billed, 4), '100', 2) : 0.0,
        ];
    }

    /**
     * @param  ?list<string>  $membershipTypeIds
     * @return Collection<int, Membership>
     */
    private function eligible(int $year, ?array $membershipTypeIds): Collection
    {
        $from = CarbonImmutable::create($year, 1, 1)->toDateString();
        $to = CarbonImmutable::create($year, 12, 31)->toDateString();

        return Membership::query()
            ->with(['member.contact', 'membershipType.feePlan'])
            ->where('status', MembershipStatus::Active->value)
            ->whereDate('valid_from', '<=', $to)->whereDate('valid_to', '>=', $from)
            ->whereHas('member', static fn ($query) => $query->where('status', MemberStatus::Active->value))
            ->when($membershipTypeIds !== null && $membershipTypeIds !== [], static fn ($query) => $query->whereIn('membership_type_id', $membershipTypeIds))
            ->get()
            ->sortBy(static fn (Membership $membership): string => ($membership->member->family_id ?? 'zzz').'|'.($membership->member->joined_on?->toDateString() ?? '').'|'.$membership->member->id)
            ->values();
    }

    /**
     * @return array<string, Membership>
     */
    private function memberships(FeeCampaign $campaign): array
    {
        return $this->eligible($campaign->fiscal_year, $campaign->membership_type_ids)->keyBy('member_id')->all();
    }

    private function charge(FeeCampaign $campaign, FeeCampaignItem $item, ?Membership $membership): void
    {
        if ($item->status === FeeCampaignItemStatus::Waived) {
            return;
        }

        $plan = $membership?->membershipType->feePlan;

        try {
            if ($membership === null || $plan === null) {
                throw new AssociationException(__('association_nonprofit.item_membership_missing'));
            }

            $dueOn = $campaign->due_date;
            $assignment = DB::transaction(fn (): FeeAssignment => $this->fees->assign($membership->member, $plan, [
                'starts_on' => $dueOn->toDateString(),
                'ends_on' => $dueOn->addYear()->subDay()->toDateString(),
                'membership_id' => $membership->id,
                'apply_family_discount' => true,
            ]));

            $item->update([
                'fee_assignment_id' => $assignment->id,
                'base_amount' => $assignment->gross_amount,
                'discount_amount' => $assignment->discount_amount,
                'final_amount' => $assignment->net_amount,
                'payment_reference' => $campaign->payment_channel === FeeChannel::SwissQrBill ? $this->reference($campaign, $item) : null,
                'status' => FeeCampaignItemStatus::Invoiced,
                'failure_reason' => null,
            ]);
        } catch (Throwable $e) {
            $item->update(['status' => FeeCampaignItemStatus::Failed, 'failure_reason' => mb_substr($e->getMessage(), 0, 500)]);

            return;
        }

        // The payment link is an external call: made after the charge is committed, and a failure leaves the fee charged (the link can be asked again).
        if ($campaign->payment_channel === FeeChannel::Stripe) {
            try {
                $instalment = FeeInstalment::query()->where('fee_assignment_id', $item->fee_assignment_id)->orderBy('sequence')->first();

                if ($instalment !== null) {
                    $this->paymentLinks->create($instalment);
                }
            } catch (Throwable $e) {
                $item->update(['failure_reason' => mb_substr($e->getMessage(), 0, 500)]);
            }
        }
    }

    /**
     * Seed of the QR reference of a fee: the year, the position of the item in the campaign and a short digest of the ids, digits only.
     */
    private function reference(FeeCampaign $campaign, FeeCampaignItem $item): string
    {
        $position = FeeCampaignItem::query()->where('campaign_id', $campaign->id)->where('id', '<=', $item->id)->count();
        $digest = substr(sprintf('%u%u', crc32($campaign->id), crc32($item->member_id)), 0, 12);

        return sprintf('%d%05d%s', $campaign->fiscal_year, $position, $digest);
    }

    private function channel(NonProfitJurisdiction $jurisdiction, ?string $requested): string
    {
        $allowed = $jurisdiction === NonProfitJurisdiction::Switzerland
            ? [FeeChannel::SwissQrBill, FeeChannel::Manual]
            : [FeeChannel::SepaSdd, FeeChannel::FatturaPa, FeeChannel::Stripe, FeeChannel::Manual];
        $channel = $requested === null ? $allowed[0] : FeeChannel::tryFrom($requested);

        if ($channel === null || ! in_array($channel, $allowed, true)) {
            throw new AssociationException(__('association_nonprofit.channel_not_allowed', ['jurisdiction' => $jurisdiction->value]));
        }

        return $channel->value;
    }

    private function waiveReason(string $typeCode, mixed $amount): ?string
    {
        if (strtoupper($typeCode) === self::HonoraryCode) {
            return 'honorary';
        }

        return $amount === null || ! Money::isPositive(Money::normalize((string) $amount)) ? 'no_fee' : null;
    }

    private function name(Member $member): string
    {
        $contact = $member->contact;

        return trim((string) ($contact->company_name ?: trim($contact->first_name.' '.$contact->last_name)));
    }
}
