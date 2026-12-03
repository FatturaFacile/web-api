<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Exceptions;

use RuntimeException;

/**
 * A plugin tried something its manifest does not allow (an outbound request to an undeclared host, a missing scope, a spent time budget). It is caught by the
 * sandbox executor, written to the execution audit and counted by the circuit breaker; it never reaches the core transaction.
 */
final class PluginSandboxViolation extends RuntimeException
{
    private function __construct(private readonly string $violation, string $message)
    {
        parent::__construct($message);
    }

    public static function because(string $violation, string $message): self
    {
        return new self($violation, $message);
    }

    public function violation(): string
    {
        return $this->violation;
    }
}
