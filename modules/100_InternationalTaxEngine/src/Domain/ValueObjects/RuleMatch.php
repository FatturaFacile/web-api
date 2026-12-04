<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\ValueObjects;

/**
 * The rule the matrix selected and the trace of every rule evaluated on the way.
 */
final readonly class RuleMatch
{
    /**
     * @param  list<array<string, mixed>>  $trace
     */
    public function __construct(public RuleSpec $rule, public array $trace) {}
}
