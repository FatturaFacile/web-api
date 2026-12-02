<?php

declare(strict_types=1);

namespace Modules\Invoicing\Events;

use Modules\Invoicing\Models\SalesDeliveryNote;

/**
 * A delivery note is about to be issued (the goods leave). A listener that finds a reason to stop the dispatch throws; the transaction of the dispatch
 * rolls back. Used by the dangerous goods guard (forbidden mixed loading, ADR 7.5.2).
 */
final readonly class DeliveryNoteDispatching
{
    public function __construct(public SalesDeliveryNote $deliveryNote) {}
}
