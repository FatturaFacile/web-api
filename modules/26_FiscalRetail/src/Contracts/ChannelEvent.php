<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Contracts;

/**
 * An event the sales channels (tills, web shops) are told about: it is dispatched on the application event bus and
 * kept in the channel feed, which the shops and the tills poll with a cursor.
 */
interface ChannelEvent
{
    public function tenantId(): string;

    /** One of RetailChannelEvent::Types. */
    public function type(): string;

    /** Channel that caused the event: pos, ecommerce, ... */
    public function channel(): string;

    /**
     * @return array<string, mixed>
     */
    public function payload(): array;
}
