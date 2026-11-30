<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use App\Models\Contact;
use Carbon\CarbonInterface;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\ServiceManagement\DTOs\CreateTicketDTO;
use Modules\ServiceManagement\Enums\TicketStatus;
use Modules\ServiceManagement\Models\Ticket;
use Modules\ServiceManagement\Services\Helpdesk\HelpdeskThreadService;
use Modules\ServiceManagement\Services\TicketService;
use Modules\SoftwareMspOperations\Domain\Enums\CloudStatus;
use Modules\SoftwareMspOperations\Domain\Enums\ContractStatus;
use Modules\SoftwareMspOperations\Domain\Enums\SeatEventStatus;
use Modules\SoftwareMspOperations\Domain\Exceptions\MspException;
use Modules\SoftwareMspOperations\Models\CustomerItAsset;
use Modules\SoftwareMspOperations\Models\MspCloudSubscription;
use Modules\SoftwareMspOperations\Models\MspContract;
use Modules\SoftwareMspOperations\Models\MspReleaseNote;
use Modules\SoftwareMspOperations\Models\SubscriptionSeatEvent;
use Modules\SoftwareMspOperations\Models\TicketTimeDeduction;

/**
 * What a customer sees and does in the self-service portal: the prepaid-hours balance and its consumption ledger, the IT assets, the cloud licenses with the
 * pro-rata cost of a seat change, the release notes and the support requests linked to the assets. Every query is bound to the signed-in customer.
 */
final class PortalService
{
    public function __construct(
        private readonly HourLedgerService $ledger,
        private readonly CloudSubscriptionService $subscriptions,
        private readonly AssetService $assets,
        private readonly ReleaseNoteService $notes,
        private readonly TicketService $tickets,
        private readonly HelpdeskThreadService $thread,
    ) {}

    /**
     * @return array{contracts: Collection<int, MspContract>, subscriptions: Collection<int, MspCloudSubscription>, assets_count: int, open_tickets: int, pending_seat_requests: Collection<int, SubscriptionSeatEvent>}
     */
    public function overview(string $customerId): array
    {
        return [
            'contracts' => MspContract::query()->with('slaMatrix')->where('customer_id', $customerId)->whereIn('status', [ContractStatus::ACTIVE->value, ContractStatus::DEPLETED->value])->orderBy('ends_on')->get(),
            'subscriptions' => $this->subscriptionsOf($customerId),
            'assets_count' => CustomerItAsset::query()->where('customer_id', $customerId)->count(),
            'open_tickets' => Ticket::query()->where('customer_id', $customerId)->whereIn('status', TicketStatus::activeValues())->count(),
            'pending_seat_requests' => $this->seatRequests($customerId),
        ];
    }

    /**
     * @return LengthAwarePaginator<int, TicketTimeDeduction>
     */
    public function ledger(string $customerId, string $contractId, int $perPage): LengthAwarePaginator
    {
        $contract = MspContract::query()->where('customer_id', $customerId)->whereKey($contractId)->first() ?? throw MspException::because('forbidden_resource', [], 403);

        return $this->ledger->ledgerQuery((string) $contract->id)->paginate($perPage);
    }

    /**
     * @return Collection<int, CustomerItAsset>
     */
    public function assetsOf(string $customerId): Collection
    {
        return CustomerItAsset::query()->with('customer')->where('customer_id', $customerId)->orderBy('name')->get();
    }

    /**
     * @return Collection<int, MspCloudSubscription>
     */
    public function subscriptionsOf(string $customerId): Collection
    {
        return MspCloudSubscription::query()->with('customer')->where('customer_id', $customerId)->where('status', CloudStatus::ACTIVE->value)->orderBy('product_name')->get();
    }

    /**
     * @return array<string, mixed>
     */
    public function seatPreview(string $customerId, string $subscriptionId, string $newQuantity, CarbonInterface $effective): array
    {
        return $this->subscriptions->preview($this->ownSubscription($customerId, $subscriptionId), $newQuantity, $effective);
    }

    /**
     * The customer asks for more or fewer seats / GB: the request waits for the staff.
     */
    public function requestSeatChange(string $customerId, string $subscriptionId, string $newQuantity, CarbonInterface $effective, ?string $reason): SubscriptionSeatEvent
    {
        $subscription = $this->ownSubscription($customerId, $subscriptionId);

        return $this->subscriptions->changeSeats((string) $subscription->id, $newQuantity, $effective, $reason, 'portal', true, null, $customerId);
    }

    /**
     * Seat changes the staff proposed that wait for the customer.
     *
     * @return Collection<int, SubscriptionSeatEvent>
     */
    public function seatRequests(string $customerId): Collection
    {
        $ids = MspCloudSubscription::query()->where('customer_id', $customerId)->pluck('id');

        return SubscriptionSeatEvent::query()
            ->with('subscription.customer')
            ->whereIn('cloud_subscription_id', $ids)
            ->where('status', SeatEventStatus::PENDING_APPROVAL->value)
            ->where('source', 'staff')
            ->orderByDesc('created_at')
            ->get();
    }

    public function decideSeatRequest(string $customerId, string $eventId, bool $approve): SubscriptionSeatEvent
    {
        $event = $this->seatRequests($customerId)->firstWhere('id', $eventId) ?? throw MspException::because('forbidden_resource', [], 403);

        return $approve ? $this->subscriptions->approve((string) $event->id, null) : $this->subscriptions->reject((string) $event->id, null);
    }

    /**
     * @return Collection<int, MspReleaseNote>
     */
    public function releaseNotes(string $customerId): Collection
    {
        return $this->notes->publishedFor($customerId);
    }

    public function releaseNote(string $customerId, string $noteId): MspReleaseNote
    {
        return $this->notes->publishedFor($customerId)->firstWhere('id', $noteId) ?? throw MspException::because('release_note_not_found', [], 404);
    }

    /**
     * Opens a support request linked to some of the customer's IT assets; it is a helpdesk ticket like any other, so the SLA clock of the contract starts.
     *
     * @param  array{subject: string, description: string, priority?: string|null, asset_ids?: list<string>|null}  $data
     */
    public function openTicket(Contact $contact, string $tenantId, array $data): Ticket
    {
        return DB::transaction(function () use ($contact, $tenantId, $data): Ticket {
            $ticket = $this->tickets->createTicket(new CreateTicketDTO(
                tenantId: $tenantId,
                companyId: $tenantId,
                title: $data['subject'],
                description: $data['description'],
                customerId: (string) $contact->id,
                contactEmail: $contact->email,
                priority: $data['priority'] ?? 'medium',
                channel: 'portal',
                metadata: ['portal_request_kind' => 'inquiry', 'msp' => true],
            ));

            $this->thread->addCustomerMessage(ticket: $ticket, body: $data['description'], contact: $contact, channel: 'portal');

            if (! empty($data['asset_ids'])) {
                $this->assets->syncTicketAssets((string) $ticket->id, $data['asset_ids'], null);
            }

            return $ticket;
        });
    }

    private function ownSubscription(string $customerId, string $subscriptionId): MspCloudSubscription
    {
        return MspCloudSubscription::query()->where('customer_id', $customerId)->whereKey($subscriptionId)->first() ?? throw MspException::because('forbidden_resource', [], 403);
    }
}
