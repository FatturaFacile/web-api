<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Support;

use DomainException;

/**
 * A scan the warehouse rules refuse: wrong bin, wrong item, expired lot, closed count... It carries the feedback the terminal
 * plays, so an online client gets the directive and an offline event becomes a conflict with the same code.
 */
final class ScanRuleViolation extends DomainException
{
    public function __construct(public readonly ScanFeedback $feedback)
    {
        parent::__construct($feedback->message);
    }

    /**
     * @param  array<string, mixed>  $replace
     * @param  array<string, mixed>  $details
     */
    public static function because(string $code, array $replace = [], array $details = [], ?string $next = null): self
    {
        return new self(ScanFeedback::error($code, $next, $replace, $details));
    }
}
