<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Tools;

use App\Models\Invoice;
use App\Models\SalesOrder;
use Modules\AccountsPayable\Models\ApOpenItem;
use Modules\ConversationalPortalAiBot\Application\Dto\ToolResult;
use Modules\ConversationalPortalAiBot\Application\Support\ToolSupport;
use Modules\ConversationalPortalAiBot\Domain\Enums\CardType;
use Modules\ConversationalPortalAiBot\Domain\Enums\FactKind;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\ActorSecurityContext;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\VerifiedFact;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\Supplier;
use Modules\ServiceManagement\DTOs\CreateTicketDTO;
use Modules\ServiceManagement\Services\TicketService;

/**
 * Opens a helpdesk ticket, or an RMA return request, for the authenticated account. The requester is always the account of the security context; a document
 * the model links is attached only when it belongs to that account.
 */
final class CreateSupportOrRmaTicketTool implements BotTool
{
    private const array KINDS = ['inquiry', 'invoice_dispute', 'defective_goods', 'rma_return'];

    public function __construct(private readonly TicketService $tickets) {}

    public function name(): string
    {
        return 'create_support_or_rma_ticket';
    }

    public function description(): string
    {
        return 'Opens a support ticket or an RMA return request for the signed-in account. Needs a subject and a description; optional related order or invoice number.';
    }

    public function parameters(): array
    {
        return [
            'type' => 'object',
            'properties' => [
                'subject' => ['type' => 'string', 'description' => 'Short title of the request'],
                'description' => ['type' => 'string', 'description' => 'What happened'],
                'kind' => ['type' => 'string', 'enum' => self::KINDS],
                'related_reference' => ['type' => 'string', 'description' => 'Order or invoice number the request is about'],
            ],
            'required' => ['subject', 'description'],
        ];
    }

    public function roles(): array
    {
        return [PartyRole::Customer, PartyRole::Supplier];
    }

    public function execute(ActorSecurityContext $actor, array $arguments): ToolResult
    {
        $subject = trim(mb_substr((string) ($arguments['subject'] ?? ''), 0, 190));
        $description = trim(mb_substr((string) ($arguments['description'] ?? ''), 0, 4000));

        if ($subject === '' || $description === '') {
            return ToolResult::empty('portal_chatbot.reply.ticket_missing');
        }

        $kind = in_array($arguments['kind'] ?? null, self::KINDS, true) ? (string) $arguments['kind'] : 'inquiry';
        $contactId = $this->contactId($actor);
        $related = $this->ownedReference($actor, ToolSupport::reference($arguments, 'related_reference'));
        $priority = in_array($kind, ['defective_goods', 'rma_return'], true) ? 'high' : 'medium';

        $ticket = $this->tickets->createTicket(new CreateTicketDTO(
            tenantId: $actor->tenantId,
            companyId: $actor->tenantId,
            title: $subject,
            description: $description,
            customerId: $contactId,
            priority: $priority,
            channel: 'chatbot',
            metadata: ['chatbot_request_kind' => $kind, 'party_role' => $actor->partyRole->value, 'account_id' => $actor->accountId, 'related' => $related],
            tags: array_values(array_filter([$kind, $kind === 'rma_return' ? 'rma' : null, 'chatbot'])),
        ));

        $entry = [
            'ticket_id' => (string) $ticket->id,
            'ticket_number' => (string) $ticket->ticket_number,
            'subject' => $subject,
            'category' => $kind,
            'priority' => $priority,
            'sla_due_at' => ToolSupport::dateTime($ticket->resolution_due_at),
            'related' => $related,
            'portal_path' => '/portal/tickets/'.$ticket->id,
        ];

        return new ToolResult(
            true,
            $entry,
            [new VerifiedFact(FactKind::Reference, $entry['ticket_number'], 'ticket', 'ticket')],
            [['type' => CardType::TicketCreatedCard->value, 'payload' => $entry]],
            [],
            ['key' => 'portal_chatbot.reply.ticket_created', 'params' => ['ticket' => $entry['ticket_number'], 'category' => $kind]],
        );
    }

    /**
     * The contact the ticket belongs to: the customer itself, the contact of the supplier or none.
     */
    private function contactId(ActorSecurityContext $actor): ?string
    {
        if ($actor->partyRole === PartyRole::Customer) {
            return $actor->accountId;
        }

        $contact = Supplier::query()->where('tenant_id', $actor->tenantId)->whereKey($actor->accountId)->value('contact_id');

        return $contact === null ? null : (string) $contact;
    }

    /**
     * @return array{type: string, id: string, number: string}|null
     */
    private function ownedReference(ActorSecurityContext $actor, ?string $reference): ?array
    {
        if ($reference === null) {
            return null;
        }

        if ($actor->partyRole === PartyRole::Supplier) {
            $order = PurchaseOrder::query()->where('tenant_id', $actor->tenantId)->where('supplier_id', $actor->accountId)
                ->where(fn ($query) => $query->where('po_number', $reference)->orWhere('order_number', $reference))->first();

            if ($order !== null) {
                return ['type' => 'purchase_order', 'id' => (string) $order->id, 'number' => $reference];
            }

            $item = ApOpenItem::query()->where('tenant_id', $actor->tenantId)->where('supplier_id', $actor->accountId)->where('document_number', $reference)->first();

            return $item === null ? null : ['type' => 'payable', 'id' => (string) $item->id, 'number' => $reference];
        }

        $order = SalesOrder::query()->where('tenant_id', $actor->tenantId)->where('contact_id', $actor->accountId)->where('order_number', $reference)->first();

        if ($order !== null) {
            return ['type' => 'sales_order', 'id' => (string) $order->id, 'number' => $reference];
        }

        $invoice = Invoice::query()->where('tenant_id', $actor->tenantId)->where('contact_id', $actor->accountId)->where('invoice_number', $reference)->first();

        return $invoice === null ? null : ['type' => 'invoice', 'id' => (string) $invoice->id, 'number' => $reference];
    }
}
