<?php

declare(strict_types=1);

namespace App\Services\Auth\Security;

/**
 * The verdict of the conditional access check for one request.
 */
final readonly class ConditionalAccessDecision
{
    public const REASON_IP = 'ip_not_allowed';

    public const REASON_COUNTRY = 'country_not_allowed';

    public function __construct(
        public bool $allowed,
        public ?string $reason = null,
        public ?string $ip = null,
        public ?string $country = null,
    ) {}

    public static function allow(?string $ip = null, ?string $country = null): self
    {
        return new self(true, null, $ip, $country);
    }

    public static function deny(string $reason, ?string $ip, ?string $country): self
    {
        return new self(false, $reason, $ip, $country);
    }
}
