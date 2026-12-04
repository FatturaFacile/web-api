<?php

declare(strict_types=1);

namespace App\Contracts\Sdi;

/**
 * A module that sends documents to SDI which are not sales invoices (the self-billed documents of the supplier portal)
 * and wants the receipts of the provider for them. Handlers are tagged with {@see self::TAG}; the SDI notification
 * processor asks them when the transmission is neither an invoice nor a standalone envelope.
 */
interface SdiNotificationHandler
{
    public const string TAG = 'sdi.notification_handlers';

    /**
     * The tenant owning the transmission identified by the SDI identifier, or null when it is not one of this handler.
     */
    public function tenantIdFor(string $uuid): ?string;

    /**
     * Applies a receipt (RC, NS, MC, AT, DT, NEC1, NEC2) to the transmission, inside the tenant context of the caller.
     * Returns false when the receipt changed nothing (unsupported, late, or the document is already final).
     */
    public function apply(string $uuid, string $eventType, ?string $message): bool;
}
