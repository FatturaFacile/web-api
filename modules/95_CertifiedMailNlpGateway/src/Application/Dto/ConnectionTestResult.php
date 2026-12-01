<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Dto;

/**
 * Outcome of a connection test: `messageKey` is a key of `certified_mail.connection` (translated by the controller).
 */
final readonly class ConnectionTestResult
{
    /**
     * @param  array<string, mixed>  $details
     */
    public function __construct(
        public bool $ok,
        public string $messageKey,
        public array $details = [],
    ) {}
}
