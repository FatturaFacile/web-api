<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Services;

use App\Models\Invoice;
use Illuminate\Support\Facades\URL;
use Illuminate\Validation\ValidationException;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\ActorSecurityContext;
use Modules\Integrations\Models\PaymentLink;
use Modules\Integrations\Services\PaymentLinkService;

/**
 * Actions behind the interactive cards of the chat: a fresh signed link to an invoice PDF and the start of an online payment (TWINT, PagoPA or card)
 * through the payment-link gateway of the company. Both only work for an invoice of the authenticated customer.
 */
final class CardActionService
{
    public const array METHODS = ['twint', 'pagopa', 'card'];

    public function __construct(private readonly PaymentLinkService $links) {}

    /**
     * @return array{url: string, expires_in_minutes: int}
     */
    public function downloadLink(ActorSecurityContext $actor, string $invoiceId): array
    {
        $invoice = $this->ownedInvoice($actor, $invoiceId);
        $minutes = (int) config('portal_chatbot.signed_url_minutes', 15);

        return [
            'url' => URL::temporarySignedRoute('portal-chatbot.files.invoice', now()->addMinutes($minutes), ['invoice' => $invoice->id, 't' => $actor->tenantId, 'a' => $actor->accountId]),
            'expires_in_minutes' => $minutes,
        ];
    }

    /**
     * Opens (or re-uses) the hosted payment page of the open balance of the invoice.
     *
     * @return array{invoice_id: string, provider: string, payment_method: string|null, amount: string, currency: string, url: string}
     */
    public function startPayment(ActorSecurityContext $actor, string $invoiceId, ?string $method): array
    {
        $invoice = $this->ownedInvoice($actor, $invoiceId);

        if ($invoice->payment_status === 'paid' || (float) $invoice->total_gross - (float) $invoice->total_paid <= 0) {
            throw ValidationException::withMessages(['invoice_id' => __('portal_chatbot.errors.nothing_to_pay')]);
        }

        $link = PaymentLink::query()->where('invoice_id', $invoice->id)->where('status', 'open')->latest()->first();

        if ($link !== null && $method !== null && $link->payment_method !== $method) {
            $this->links->cancel($link);
            $link = null;
        }

        $link ??= $this->links->create($invoice, $method);

        return [
            'invoice_id' => (string) $invoice->id,
            'provider' => (string) $link->provider,
            'payment_method' => $link->payment_method === null ? null : (string) $link->payment_method,
            'amount' => (string) $link->amount,
            'currency' => (string) $link->currency,
            'url' => (string) $link->url,
        ];
    }

    private function ownedInvoice(ActorSecurityContext $actor, string $invoiceId): Invoice
    {
        if ($actor->partyRole !== PartyRole::Customer) {
            abort(403, (string) __('portal_chatbot.errors.customer_only'));
        }

        return Invoice::query()->where('tenant_id', $actor->tenantId)->where('contact_id', $actor->accountId)->findOrFail($invoiceId);
    }
}
