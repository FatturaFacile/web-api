<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Domain\Enums;

use Modules\PosTerminal\Domain\Enums\Concerns\HasValues;

/**
 * Life cycle of a cashier session: open → closing_control (blind count) → closed → posted_to_gl.
 */
enum SessionStatus: string
{
    use HasValues;

    case OPEN = 'open';
    case CLOSING_CONTROL = 'closing_control';
    case CLOSED = 'closed';
    case POSTED_TO_GL = 'posted_to_gl';

    /** A session that still holds the till: no other session may be opened on the terminal. */
    public function holdsTerminal(): bool
    {
        return $this === self::OPEN || $this === self::CLOSING_CONTROL;
    }

    /** Totals of the drawer (expected cash, difference) stay hidden from the cashier until the session is closed. */
    public function isFinal(): bool
    {
        return $this === self::CLOSED || $this === self::POSTED_TO_GL;
    }
}
