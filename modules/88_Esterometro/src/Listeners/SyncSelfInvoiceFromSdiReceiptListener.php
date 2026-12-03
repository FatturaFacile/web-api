<?php

declare(strict_types=1);

namespace Modules\Esterometro\Listeners;

use Modules\Esterometro\Models\SelfInvoice;
use Modules\Esterometro\Services\SelfInvoiceSdiDispatcherService;
use Modules\SDI\Events\SdiEnvelopeReceiptApplied;

/**
 * Brings a self-invoice up to date with the receipt SDI sent for its envelope (poll or webhook). Envelopes of sales
 * invoices have no self-invoice and are left alone.
 */
final class SyncSelfInvoiceFromSdiReceiptListener
{
    public function __construct(private readonly SelfInvoiceSdiDispatcherService $dispatcher) {}

    public function handle(SdiEnvelopeReceiptApplied $event): void
    {
        $selfInvoice = SelfInvoice::withoutGlobalScopes()
            ->where('tenant_id', $event->document->tenant_id)
            ->where('linked_fpa_document_id', $event->document->id)
            ->first();

        if ($selfInvoice === null) {
            return;
        }

        /** @var array{code?: string, description?: string}|null $firstError */
        $firstError = ($event->document->validation_errors ?? [])[0] ?? null;

        $this->dispatcher->handleNotification(
            selfInvoice: $selfInvoice,
            notificationType: $event->eventType,
            sdiIdentificativo: $event->document->sdi_identifier,
            errorCode: $firstError['code'] ?? null,
            errorDescription: $firstError['description'] ?? $event->message,
            rawPayload: $event->message,
        );
    }
}
