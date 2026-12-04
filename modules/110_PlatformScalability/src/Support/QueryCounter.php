<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Support;

/**
 * Counts the SQL statements and their total time since the last reset. One listener is registered once per process (see the service provider); the
 * performance budget middleware resets it at the start of a request and reads it at the end.
 */
final class QueryCounter
{
    public int $queries = 0;

    public float $milliseconds = 0.0;

    public function record(float $milliseconds): void
    {
        $this->queries++;
        $this->milliseconds += $milliseconds;
    }

    public function reset(): void
    {
        $this->queries = 0;
        $this->milliseconds = 0.0;
    }
}
