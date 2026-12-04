<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Domain\Enums;

/**
 * Invoice state. NEW..ERROR are the states of the API; QUEUED and FAILED are local: waiting for the transmission job, and the
 * transmission gave up after its retries (a manual retry is possible).
 */
enum InvoiceState: string
{
    case Queued = 'QUEUED';
    case New = 'NEW';
    case Sent = 'SENT';
    case Received = 'RECEIVED';
    case Done = 'DONE';
    case Error = 'ERROR';
    case Failed = 'FAILED';

    public function isFinal(): bool
    {
        return in_array($this, [self::Done, self::Error, self::Failed], true);
    }

    public function isRetryable(): bool
    {
        return in_array($this, [self::Failed, self::Error], true);
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public static function fromApi(?string $value): ?self
    {
        return $value === null ? null : self::tryFrom(strtoupper($value));
    }
}
