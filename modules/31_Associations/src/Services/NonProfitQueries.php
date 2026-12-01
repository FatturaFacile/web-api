<?php

declare(strict_types=1);

namespace Modules\Associations\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\Associations\Enums\FeeCampaignItemStatus;
use Modules\Associations\Enums\MembershipStatus;
use Modules\Associations\Enums\MemberStatus;
use Modules\Associations\Models\Donation;
use Modules\Associations\Models\FeeCampaign;
use Modules\Associations\Models\FeeCampaignItem;
use Modules\Associations\Models\Member;
use Modules\Associations\Models\Membership;
use Modules\Associations\Support\JurisdictionResolver;
use Modules\Associations\Support\Money;

/**
 * The read side of the non-profit area: the dashboard of the year, the member directory with the state of the dues and the summary of the statutory books. Nothing
 * here writes.
 */
final class NonProfitQueries
{
    public function __construct(
        private readonly FundAccountingService $funds,
        private readonly FeeStandingService $standing,
        private readonly JurisdictionResolver $jurisdiction,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function dashboard(int $year): array
    {
        $campaigns = FeeCampaign::query()->where('fiscal_year', $year)->get(['total_billed_amount', 'total_collected_amount']);
        $sum = static fn (iterable $rows, string $column): string => collect($rows)->reduce(static fn (string $total, $row): string => Money::add($total, Money::normalize((string) $row->{$column})), '0.00');
        $donations = Donation::query()->where('status', 'recorded')->whereYear('received_on', $year)->get(['kind', 'amount', 'is_tax_deductible']);
        $balances = $this->funds->balances($year);

        return [
            'year' => $year,
            'jurisdiction' => $this->jurisdiction->current()->value,
            'currency' => (string) ($this->tenantContext->getTenant()?->default_currency ?: ($this->jurisdiction->current()->value === 'CH' ? 'CHF' : 'EUR')),
            'members' => ['active' => $this->activeMembers()->count(), 'voting' => $this->votingMembers()],
            'dues' => [
                'billed' => $sum($campaigns, 'total_billed_amount'),
                'collected' => $sum($campaigns, 'total_collected_amount'),
                'campaigns' => $campaigns->count(),
            ],
            'funds' => ['restricted' => $balances['totals']['restricted'], 'unrestricted' => $balances['totals']['unrestricted'], 'total' => $balances['totals']['total']],
            'donations' => [
                'deductible' => $sum($donations->where('is_tax_deductible', true)->where('kind', Donation::Money), 'amount'),
                'non_deductible' => $sum($donations->where('is_tax_deductible', false), 'amount'),
                'count' => $donations->count(),
            ],
        ];
    }

    /**
     * The register of the members with category, household, voting right and state of the dues.
     *
     * @param  array{search?: ?string, status?: ?string, membership_type_id?: ?string, voting_rights?: ?bool, family_id?: ?string, dues?: ?string}  $filters
     */
    public function memberDirectory(array $filters, int $perPage): LengthAwarePaginator
    {
        $page = Member::query()
            ->with(['contact', 'family', 'memberships' => static fn ($query) => $query->with('membershipType')->orderByDesc('valid_to')])
            ->when(isset($filters['status']), static fn (Builder $query) => $query->where('status', $filters['status']))
            ->when(isset($filters['family_id']), static fn (Builder $query) => $query->where('family_id', $filters['family_id']))
            ->when(isset($filters['membership_type_id']), static fn (Builder $query) => $query->whereHas('memberships', static fn ($inner) => $inner->where('membership_type_id', $filters['membership_type_id'])->where('status', MembershipStatus::Active->value)))
            ->when(isset($filters['search']) && $filters['search'] !== '', static function (Builder $query) use ($filters): void {
                $term = '%'.mb_strtolower((string) $filters['search']).'%';
                $query->whereHas('contact', static fn ($inner) => $inner->whereRaw("LOWER(COALESCE(first_name, '') || ' ' || COALESCE(last_name, '') || ' ' || COALESCE(company_name, '')) LIKE ?", [$term]));
            })
            ->orderBy('id')
            ->paginate($perPage);

        $standings = $this->standing->ofMembers($page->getCollection()->modelKeys());
        $rows = $page->getCollection()->map(function (Member $member) use ($standings): array {
            $membership = $member->memberships->firstWhere('status', MembershipStatus::Active) ?? $member->memberships->first();
            $voting = $member->voting_rights ?? (bool) ($membership?->membershipType?->has_voting_rights);
            $contact = $member->contact;

            return [
                'id' => $member->id,
                'member_number' => $membership?->card_number,
                'name' => trim((string) ($contact->company_name ?: trim($contact->first_name.' '.$contact->last_name))),
                'email' => $contact->email,
                'status' => $member->status->value,
                'category' => $membership?->membershipType?->name,
                'membership_type_id' => $membership?->membership_type_id,
                'household' => $member->family === null ? null : ['id' => $member->family->id, 'name' => $member->family->name, 'is_head' => (bool) $member->is_household_head],
                'voting_rights' => $voting,
                'joined_on' => $member->joined_on?->toDateString(),
                'dues' => $standings[$member->id]->value,
            ];
        });

        if (isset($filters['voting_rights'])) {
            $rows = $rows->filter(static fn (array $row): bool => $row['voting_rights'] === $filters['voting_rights']);
        }

        if (isset($filters['dues'])) {
            $rows = $rows->filter(static fn (array $row): bool => $row['dues'] === $filters['dues']);
        }

        return $page->setCollection($rows->values());
    }

    /**
     * Counters of a campaign and the items with their state, for the monitor of the wizard.
     *
     * @return array{items: list<array<string, mixed>>, totals: array<string, mixed>}
     */
    public function campaignItems(FeeCampaign $campaign): array
    {
        $items = FeeCampaignItem::query()->with('member.contact')->where('campaign_id', $campaign->id)->orderBy('created_at')->orderBy('id')->get();

        return [
            'items' => $items->map(static function (FeeCampaignItem $item): array {
                $contact = $item->member->contact;

                return [
                    'id' => $item->id,
                    'member_id' => $item->member_id,
                    'member_name' => trim((string) ($contact->company_name ?: trim($contact->first_name.' '.$contact->last_name))),
                    'base_amount' => (string) $item->base_amount,
                    'discount_amount' => (string) $item->discount_amount,
                    'final_amount' => (string) $item->final_amount,
                    'payment_channel' => $item->payment_channel->value,
                    'status' => $item->status->value,
                    'waive_reason' => $item->waive_reason,
                    'failure_reason' => $item->failure_reason,
                ];
            })->all(),
            'totals' => [
                'billed' => (string) $campaign->total_billed_amount,
                'collected' => (string) $campaign->total_collected_amount,
                'waived' => $items->where('status', FeeCampaignItemStatus::Waived)->count(),
                'failed' => $items->where('status', FeeCampaignItemStatus::Failed)->count(),
            ],
        ];
    }

    /**
     * @return Builder<Member>
     */
    private function activeMembers(): Builder
    {
        return Member::query()->where('status', MemberStatus::Active->value);
    }

    /**
     * Members that vote: the right set on the person, otherwise the one of the membership type.
     */
    private function votingMembers(): int
    {
        return Membership::query()
            ->where('status', MembershipStatus::Active->value)
            ->whereHas('member', static fn ($query) => $query->where('status', MemberStatus::Active->value))
            ->where(static function (Builder $query): void {
                $query->whereHas('member', static fn ($inner) => $inner->where('voting_rights', true))
                    ->orWhere(static function (Builder $inherit): void {
                        $inherit->whereHas('member', static fn ($inner) => $inner->whereNull('voting_rights'))
                            ->whereHas('membershipType', static fn ($inner) => $inner->where('has_voting_rights', true));
                    });
            })
            ->distinct()
            ->count('member_id');
    }
}
