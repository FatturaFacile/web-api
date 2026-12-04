<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Infrastructure\Transport;

/**
 * One round trip with a device: the payload that was (or has to be) sent and the raw answer. A `bridge` exchange has no answer yet: the payload waits
 * for the local bridge, which confirms what the printer did.
 */
final readonly class DeviceExchange
{
    public const string Simulated = 'simulated';

    public const string Network = 'network';

    public const string Bridge = 'bridge';

    public function __construct(
        public string $mode,
        public string $payload,
        public ?string $response,
        public int $latencyMs = 0,
    ) {}

    public function isAnswered(): bool
    {
        return $this->response !== null;
    }
}
