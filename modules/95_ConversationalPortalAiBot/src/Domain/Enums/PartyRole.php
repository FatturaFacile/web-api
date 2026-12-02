<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\Enums;

/**
 * Who talks to the bot: an authenticated customer, an authenticated supplier or an anonymous visitor of the public widget.
 */
enum PartyRole: string
{
    case Customer = 'customer';
    case Supplier = 'supplier';
    case Guest = 'guest';
}
