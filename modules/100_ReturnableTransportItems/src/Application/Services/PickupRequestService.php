<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Application\Services;

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Notification;
use Illuminate\Support\Str;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Domain\Enums\PickupStatus;
use Modules\ReturnableTransportItems\Domain\Exceptions\RtiRuleViolation;
use Modules\ReturnableTransportItems\Models\RtiContainerType;
use Modules\ReturnableTransportItems\Models\RtiCustodyBalance;
use Modules\ReturnableTransportItems\Models\RtiPickupRequest;
use Modules\ReturnableTransportItems\Models\RtiSerializedUnit;
use Modules\ReturnableTransportItems\Notifications\RtiPickupRequestedNotification;
use Throwable;

/**
 * Requests of the counterparty to collect its empty returnable items on the next truck route (from the statement portal or entered by the office) and the queue
 * that logistics works from: pending, scheduled on a route, completed or cancelled.
 */
final class PickupRequestService
{
    private const array ROLES = ['owner', 'admin', 'operations_manager', 'warehouse_manager', 'logistics_manager'];

    public function __construct(private readonly RtiNumbers $numbers, private readonly TenantContext $tenants) {}

    /**
     * @param  array<string, mixed>  $data  requested_pickup_date, preferred_time_window, notes, items [{container_type_id, quantity, serials?}]
     */
    public function create(CounterpartyType $counterpartyType, string $counterpartyId, array $data, string $via = 'internal'): RtiPickupRequest
    {
        $items = $this->normalizeItems($counterpartyType, $counterpartyId, (array) ($data['items'] ?? []));

        $request = DB::transaction(fn (): RtiPickupRequest => RtiPickupRequest::query()->create([
            'request_number' => $this->numbers->next(RtiNumbers::PICKUP, RtiPickupRequest::class, 'request_number'),
            'counterparty_type' => $counterpartyType,
            'counterparty_id' => $counterpartyId,
            'requested_pickup_date' => $data['requested_pickup_date'],
            'preferred_time_window' => $data['preferred_time_window'] ?? null,
            'status' => PickupStatus::Pending,
            'items' => $items,
            'notes' => $data['notes'] ?? null,
            'public_token' => Str::random(48),
            'requested_via' => $via,
        ]));

        $this->notifyLogistics($request);

        return $request;
    }

    /**
     * @param  array<string, mixed>  $filters
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return RtiPickupRequest::query()
            ->when($filters['status'] ?? null, fn ($query, $value) => $query->where('status', $value))
            ->when($filters['open_only'] ?? null, fn ($query) => $query->whereIn('status', [PickupStatus::Pending->value, PickupStatus::ScheduledOnRoute->value]))
            ->when($filters['counterparty_type'] ?? null, fn ($query, $value) => $query->where('counterparty_type', $value))
            ->when($filters['counterparty_id'] ?? null, fn ($query, $value) => $query->where('counterparty_id', $value))
            ->orderBy('requested_pickup_date')
            ->orderBy('request_number')
            ->paginate($perPage);
    }

    public function find(string $id): RtiPickupRequest
    {
        return RtiPickupRequest::query()->findOrFail($id);
    }

    /**
     * Puts the request on a truck route.
     */
    public function schedule(string $id, string $scheduledFor, ?string $routeReference): RtiPickupRequest
    {
        $request = $this->openRequest($id);
        $request->update(['status' => PickupStatus::ScheduledOnRoute, 'scheduled_for' => $scheduledFor, 'route_reference' => $routeReference]);

        return $request;
    }

    public function complete(string $id): RtiPickupRequest
    {
        $request = $this->openRequest($id);
        $request->update(['status' => PickupStatus::Completed, 'completed_at' => now()]);

        return $request;
    }

    public function cancel(string $id): RtiPickupRequest
    {
        $request = $this->openRequest($id);
        $request->update(['status' => PickupStatus::Cancelled]);

        return $request;
    }

    /**
     * Status of a request, readable with its own token (the portal shows it after the submission).
     */
    public function findByToken(string $token): RtiPickupRequest
    {
        $request = RtiPickupRequest::query()->where('public_token', $token)->first();

        if ($request === null) {
            throw RtiRuleViolation::because('PICKUP_NOT_FOUND', [], 404);
        }

        return $request;
    }

    private function openRequest(string $id): RtiPickupRequest
    {
        $request = RtiPickupRequest::query()->lockForUpdate()->findOrFail($id);

        if (! $request->status->isOpen()) {
            throw RtiRuleViolation::because('PICKUP_NOT_OPEN', ['status' => $request->status->value]);
        }

        return $request;
    }

    /**
     * Checks every line against what the counterparty really holds (the quantity and the serials) and stores the display data with it.
     *
     * @param  array<int, mixed>  $items
     * @return list<array<string, mixed>>
     */
    private function normalizeItems(CounterpartyType $counterpartyType, string $counterpartyId, array $items): array
    {
        if ($items === []) {
            throw RtiRuleViolation::because('NO_ITEMS');
        }

        $normalized = [];

        foreach ($items as $item) {
            $typeId = (string) ($item['container_type_id'] ?? '');
            $type = RtiContainerType::query()->find($typeId);

            if ($type === null) {
                throw RtiRuleViolation::because('TYPE_NOT_FOUND', [], 404);
            }

            $serials = array_values(array_filter(array_map(static fn ($serial): string => trim((string) $serial), (array) ($item['serials'] ?? []))));
            $held = (float) RtiCustodyBalance::query()->where('counterparty_type', $counterpartyType->value)->where('counterparty_id', $counterpartyId)->where('rti_container_type_id', $typeId)->value('quantity_in_custody');
            $quantity = $serials === [] ? round((float) ($item['quantity'] ?? 0), 3) : (float) count($serials);

            if ($quantity <= 0.0) {
                throw RtiRuleViolation::because('QUANTITY_POSITIVE');
            }

            if ($quantity > $held) {
                throw RtiRuleViolation::because('PICKUP_EXCEEDS_CUSTODY', ['container_type' => $type->code, 'requested' => $quantity, 'in_custody' => $held]);
            }

            if ($serials !== []) {
                $owned = RtiSerializedUnit::query()->whereIn('serial_number', $serials)->where('rti_container_type_id', $typeId)->where('current_holder_type', $counterpartyType->holder()->value)->where('current_holder_id', $counterpartyId)->count();

                if ($owned !== count(array_unique($serials))) {
                    throw RtiRuleViolation::because('PICKUP_SERIAL_NOT_HELD', ['container_type' => $type->code]);
                }
            }

            $normalized[] = ['container_type_id' => $typeId, 'container_type_code' => $type->code, 'container_type_name' => $type->name, 'quantity' => $quantity, 'serials' => array_values(array_unique($serials))];
        }

        return $normalized;
    }

    private function notifyLogistics(RtiPickupRequest $request): void
    {
        try {
            $tenant = $this->tenants->getTenant() ?? Tenant::query()->find($request->tenant_id);
            $recipients = $tenant?->users()->wherePivotIn('role', self::ROLES)->get();

            if ($recipients === null || $recipients->isEmpty()) {
                return;
            }

            $contact = Contact::query()->find($request->counterparty_id);

            Notification::send($recipients, new RtiPickupRequestedNotification(
                requestId: (string) $request->getKey(),
                requestNumber: $request->request_number,
                counterpartyName: (string) ($contact?->company_name ?: trim((string) $contact?->first_name.' '.(string) $contact?->last_name)),
                requestedPickupDate: $request->requested_pickup_date->toDateString(),
                quantity: array_sum(array_column($request->items, 'quantity')),
                via: $request->requested_via,
            ));
        } catch (Throwable $exception) {
            Log::warning('RTI pickup request notification failed.', ['request_id' => (string) $request->getKey(), 'reason' => $exception->getMessage()]);
        }
    }
}
