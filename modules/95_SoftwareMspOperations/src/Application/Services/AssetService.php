<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Modules\ServiceManagement\Models\Ticket;
use Modules\SoftwareMspOperations\Domain\Enums\AssetStatus;
use Modules\SoftwareMspOperations\Domain\Enums\WarrantyState;
use Modules\SoftwareMspOperations\Domain\Exceptions\MspException;
use Modules\SoftwareMspOperations\Models\CustomerItAsset;
use Modules\SoftwareMspOperations\Models\CustomerItAssetLink;
use Modules\SoftwareMspOperations\Models\MspContract;
use Modules\SoftwareMspOperations\Notifications\MspAlertNotification;

/**
 * The customer CMDB: hardware and software configuration items with their life cycle, links to helpdesk tickets and maintenance contracts, and the alerts for
 * warranties and software maintenance about to expire.
 */
final class AssetService
{
    public const string TicketLink = 'ticket';

    public const string ContractLink = 'contract';

    private const array FIELDS = [
        'customer_id', 'asset_tag', 'name', 'asset_type', 'criticality', 'manufacturer', 'model', 'serial_number', 'hostname', 'ip_address', 'location',
        'purchased_on', 'warranty_expires_on', 'maintenance_expires_on', 'custom_attributes', 'notes',
    ];

    public function __construct(private readonly MspNotifier $notifier) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, CustomerItAsset>
     */
    public function search(array $filters, int $perPage): LengthAwarePaginator
    {
        return CustomerItAsset::query()
            ->with('customer')
            ->withCount(['links as tickets_count' => static fn (Builder $query) => $query->where('linkable_type', self::TicketLink)])
            ->when(! empty($filters['customer_id']), static fn (Builder $query) => $query->where('customer_id', (string) $filters['customer_id']))
            ->when(! empty($filters['asset_type']), static fn (Builder $query) => $query->where('asset_type', (string) $filters['asset_type']))
            ->when(! empty($filters['status']), static fn (Builder $query) => $query->where('status', (string) $filters['status']))
            ->when(! empty($filters['warranty_state']), fn (Builder $query) => $this->filterCoverage($query, (string) $filters['warranty_state']))
            ->when(! empty($filters['search']), static function (Builder $query) use ($filters): void {
                $term = '%'.strtolower((string) $filters['search']).'%';
                $query->where(static fn (Builder $inner) => $inner
                    ->whereRaw('LOWER(name) LIKE ?', [$term])->orWhereRaw('LOWER(asset_tag) LIKE ?', [$term])
                    ->orWhereRaw('LOWER(serial_number) LIKE ?', [$term])->orWhereRaw('LOWER(hostname) LIKE ?', [$term]));
            })
            ->orderBy('name')
            ->paginate($perPage);
    }

    /**
     * @throws MspException asset_not_found
     */
    public function find(string $id): CustomerItAsset
    {
        return CustomerItAsset::query()->with('customer')->withCount(['links as tickets_count' => static fn (Builder $query) => $query->where('linkable_type', self::TicketLink)])->find($id)
            ?? throw MspException::because('asset_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): CustomerItAsset
    {
        $asset = CustomerItAsset::query()->create(Arr::only($data, self::FIELDS) + [
            'asset_tag' => $this->nextTag(),
            'status' => AssetStatus::from((string) ($data['status'] ?? AssetStatus::ACTIVE->value)),
            'created_by' => $userId,
        ]);

        return $this->find((string) $asset->id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): CustomerItAsset
    {
        $asset = $this->find($id);
        $changed = Arr::only($data, self::FIELDS);

        // A new expiry date re-arms the alert.
        if (array_key_exists('warranty_expires_on', $changed) && $changed['warranty_expires_on'] !== $asset->warranty_expires_on?->toDateString()) {
            $changed['warranty_alert_sent_for'] = null;
        }

        if (array_key_exists('maintenance_expires_on', $changed) && $changed['maintenance_expires_on'] !== $asset->maintenance_expires_on?->toDateString()) {
            $changed['maintenance_alert_sent_for'] = null;
        }

        $asset->fill($changed + ['updated_by' => $userId])->save();

        return $this->find($id);
    }

    public function delete(string $id, ?string $userId): void
    {
        $asset = $this->find($id);

        DB::transaction(function () use ($asset, $userId): void {
            $asset->links()->delete();
            $asset->forceFill(['deleted_by' => $userId])->save();
            $asset->delete();
        });
    }

    /**
     * @throws MspException asset_transition_invalid
     */
    public function transition(string $id, string $status, ?string $userId): CustomerItAsset
    {
        $asset = $this->find($id);
        $target = AssetStatus::from($status);

        if (! $asset->status->canTransitionTo($target)) {
            throw MspException::because('asset_transition_invalid', ['from' => $asset->status->value, 'to' => $target->value]);
        }

        $asset->forceFill(['status' => $target, 'updated_by' => $userId])->save();

        return $this->find($id);
    }

    // ------------------------------------------------------------------ links

    /**
     * Links an asset to a ticket or a maintenance contract of the same customer.
     *
     * @throws MspException asset_link_invalid
     */
    public function link(string $assetId, string $type, string $linkedId, ?string $userId): CustomerItAssetLink
    {
        $asset = $this->find($assetId);
        $owner = match ($type) {
            self::TicketLink => Ticket::query()->whereKey($linkedId)->value('customer_id'),
            self::ContractLink => MspContract::query()->whereKey($linkedId)->value('customer_id'),
            default => null,
        };

        if ($owner === null || (string) $owner !== (string) $asset->customer_id) {
            throw MspException::because('asset_link_invalid');
        }

        return CustomerItAssetLink::query()->firstOrCreate(
            ['customer_it_asset_id' => (string) $asset->id, 'linkable_type' => $type, 'linkable_id' => $linkedId],
            ['created_by' => $userId],
        );
    }

    public function unlink(string $assetId, string $type, string $linkedId): void
    {
        CustomerItAssetLink::query()->where('customer_it_asset_id', $assetId)->where('linkable_type', $type)->where('linkable_id', $linkedId)->get()->each->delete();
    }

    /**
     * Replaces the assets linked to a ticket (only assets of the ticket customer).
     *
     * @param  list<string>  $assetIds
     * @return Collection<int, CustomerItAsset>
     */
    public function syncTicketAssets(string $ticketId, array $assetIds, ?string $userId): Collection
    {
        $ticket = Ticket::query()->findOrFail($ticketId);

        return DB::transaction(function () use ($ticket, $assetIds, $userId): Collection {
            $valid = CustomerItAsset::query()->whereIn('id', $assetIds)->where('customer_id', $ticket->customer_id)->pluck('id')->map(static fn (mixed $id): string => (string) $id)->all();

            if (count($valid) !== count(array_unique($assetIds))) {
                throw MspException::because('asset_link_invalid');
            }

            CustomerItAssetLink::query()->where('linkable_type', self::TicketLink)->where('linkable_id', $ticket->id)->whereNotIn('customer_it_asset_id', $valid)->get()->each->delete();

            foreach ($valid as $assetId) {
                CustomerItAssetLink::query()->firstOrCreate(['customer_it_asset_id' => $assetId, 'linkable_type' => self::TicketLink, 'linkable_id' => (string) $ticket->id], ['created_by' => $userId]);
            }

            return $this->forTicket((string) $ticket->id);
        });
    }

    /**
     * @return Collection<int, CustomerItAsset>
     */
    public function forTicket(string $ticketId): Collection
    {
        $ids = CustomerItAssetLink::query()->where('linkable_type', self::TicketLink)->where('linkable_id', $ticketId)->pluck('customer_it_asset_id');

        return CustomerItAsset::query()->with('customer')->whereIn('id', $ids)->orderBy('name')->get();
    }

    /**
     * Tickets and contracts linked to an asset.
     *
     * @return array{tickets: Collection<int, Ticket>, contracts: Collection<int, MspContract>}
     */
    public function linksOf(CustomerItAsset $asset): array
    {
        $links = CustomerItAssetLink::query()->where('customer_it_asset_id', $asset->id)->get();

        return [
            'tickets' => Ticket::query()->whereIn('id', $links->where('linkable_type', self::TicketLink)->pluck('linkable_id'))->orderByDesc('created_at')->get(),
            'contracts' => MspContract::query()->whereIn('id', $links->where('linkable_type', self::ContractLink)->pluck('linkable_id'))->get(),
        ];
    }

    // ------------------------------------------------------------------ expiry

    /**
     * Active assets whose warranty or maintenance ends within the window (or already ended), soonest first.
     *
     * @return Collection<int, CustomerItAsset>
     */
    public function expiring(?int $days = null): Collection
    {
        $window = $days ?? (int) config('msp_operations.cmdb.expiring_window_days');
        $limit = CarbonImmutable::today()->addDays($window)->toDateString();

        return CustomerItAsset::query()
            ->with('customer')
            ->where('status', '!=', AssetStatus::RETIRED->value)
            ->where(static fn (Builder $query) => $query->whereDate('warranty_expires_on', '<=', $limit)->orWhereDate('maintenance_expires_on', '<=', $limit))
            ->orderByRaw('CASE WHEN warranty_expires_on IS NULL THEN 1 ELSE 0 END')
            ->orderBy('warranty_expires_on')
            ->limit(200)
            ->get();
    }

    /**
     * Coverage state of an asset (the worse of warranty and software maintenance).
     *
     * @return array{warranty_state: WarrantyState, maintenance_state: WarrantyState, coverage_state: WarrantyState, days_to_warranty_expiry: int|null}
     */
    public function coverage(CustomerItAsset $asset): array
    {
        $today = CarbonImmutable::today();
        $window = (int) config('msp_operations.cmdb.expiring_window_days');
        $warranty = WarrantyState::of($asset->warranty_expires_on, $today, $window);
        $maintenance = WarrantyState::of($asset->maintenance_expires_on, $today, $window);

        return [
            'warranty_state' => $warranty,
            'maintenance_state' => $maintenance,
            'coverage_state' => $warranty->worst($maintenance),
            'days_to_warranty_expiry' => $asset->warranty_expires_on !== null ? (int) $today->diffInDays($asset->warranty_expires_on, false) : null,
        ];
    }

    /**
     * Daily scan: one alert per asset and expiry date once the date enters the alert window (or has passed).
     *
     * @return int alerts raised
     */
    public function scanExpiries(): int
    {
        $raised = 0;
        $today = CarbonImmutable::today();

        foreach ($this->expiring() as $asset) {
            foreach (['warranty', 'maintenance'] as $kind) {
                $date = $asset->{$kind.'_expires_on'};
                $sent = $asset->{$kind.'_alert_sent_for'};

                if ($date === null || ($sent !== null && $sent->toDateString() === $date->toDateString())) {
                    continue;
                }

                if (CarbonImmutable::instance($date)->greaterThan($today->addDays((int) config('msp_operations.cmdb.expiring_window_days')))) {
                    continue;
                }

                $this->notifier->notify(MspAlertNotification::AssetExpiring, [
                    'asset' => $asset->name,
                    'tag' => $asset->asset_tag,
                    'kind' => (string) __('msp_operations.alerts.asset_expiring.kind_'.$kind),
                    'date' => $date->toDateString(),
                ], ['asset_id' => (string) $asset->id]);
                $asset->forceFill([$kind.'_alert_sent_for' => $date->toDateString()])->save();
                $raised++;
            }
        }

        return $raised;
    }

    // ------------------------------------------------------------------ internals

    /**
     * @param  Builder<CustomerItAsset>  $query
     */
    private function filterCoverage(Builder $query, string $state): void
    {
        $today = CarbonImmutable::today();
        $limit = $today->addDays((int) config('msp_operations.cmdb.expiring_window_days'))->toDateString();
        $todayDate = $today->toDateString();

        $notExpired = static fn (Builder $inner) => $inner
            ->where(static fn (Builder $w) => $w->whereNull('warranty_expires_on')->orWhereDate('warranty_expires_on', '>=', $todayDate))
            ->where(static fn (Builder $m) => $m->whereNull('maintenance_expires_on')->orWhereDate('maintenance_expires_on', '>=', $todayDate));

        match ($state) {
            'expired' => $query->where(static fn (Builder $inner) => $inner->whereDate('warranty_expires_on', '<', $todayDate)->orWhereDate('maintenance_expires_on', '<', $todayDate)),
            'expiring' => $query
                ->where($notExpired)
                ->where(static fn (Builder $inner) => $inner->whereDate('warranty_expires_on', '<=', $limit)->orWhereDate('maintenance_expires_on', '<=', $limit)),
            'valid' => $query
                ->where(static fn (Builder $w) => $w->whereNull('warranty_expires_on')->orWhereDate('warranty_expires_on', '>', $limit))
                ->where(static fn (Builder $m) => $m->whereNull('maintenance_expires_on')->orWhereDate('maintenance_expires_on', '>', $limit))
                ->where(static fn (Builder $any) => $any->whereNotNull('warranty_expires_on')->orWhereNotNull('maintenance_expires_on')),
            'none' => $query->whereNull('warranty_expires_on')->whereNull('maintenance_expires_on'),
            default => null,
        };
    }

    private function nextTag(): string
    {
        $sequence = CustomerItAsset::withTrashed()->count() + 1;

        do {
            $tag = sprintf('AST-%06d', $sequence++);
        } while (CustomerItAsset::withTrashed()->where('asset_tag', $tag)->exists());

        return $tag;
    }
}
