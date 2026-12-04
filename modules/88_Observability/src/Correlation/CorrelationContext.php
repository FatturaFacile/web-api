<?php

declare(strict_types=1);

namespace Modules\Observability\Correlation;

use Illuminate\Support\Str;

/**
 * The correlation id of the unit of work in progress (HTTP request, queued job, console command). Scoped in the container, so a long-lived worker
 * starts every unit of work clean. The id is the one the caller sent (`X-Correlation-ID`) when it is well formed, otherwise a fresh UUIDv4.
 */
final class CorrelationContext
{
    public const string HEADER = 'X-Correlation-ID';

    private ?string $id = null;

    public static function isValid(?string $candidate): bool
    {
        return is_string($candidate) && preg_match('/^[A-Za-z0-9][A-Za-z0-9._:\-]{7,63}$/', $candidate) === 1;
    }

    /**
     * Adopts a well-formed incoming id or generates one; returns the id now in force.
     */
    public function adopt(?string $incoming): string
    {
        $this->id = self::isValid($incoming) ? (string) $incoming : (string) Str::uuid();

        return $this->id;
    }

    public function set(string $id): void
    {
        $this->id = self::isValid($id) ? $id : (string) Str::uuid();
    }

    public function current(): ?string
    {
        return $this->id;
    }

    /**
     * The id of the unit of work, started on demand when nothing opened one (tinker, tests, a boot-time log).
     */
    public function ensure(): string
    {
        return $this->id ??= (string) Str::uuid();
    }

    public function clear(): void
    {
        $this->id = null;
    }
}
