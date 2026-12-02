<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Commands;

use Illuminate\Http\Request;
use Modules\SiemAccessLogs\Domain\Enums\AccessEventType;
use Modules\SiemAccessLogs\Domain\Enums\ClientPlatform;

/**
 * An authentication event (password, MFA / TOTP, passkey / WebAuthn, OAuth2 / OIDC, refresh, logout, revocation) to journal in the access audit log.
 */
final readonly class RecordAccessAttemptCommand
{
    /**
     * @param  array<string, mixed>  $metadata  scrubbed of secrets before it is stored (method, guard, reason, ...)
     */
    public function __construct(
        public AccessEventType $eventType,
        public ?string $tenantId = null,
        public ?string $userId = null,
        public ?string $emailAttempted = null,
        public ?string $ipAddress = null,
        public ?string $userAgent = null,
        public ?ClientPlatform $platform = null,
        public ?string $deviceFingerprint = null,
        public bool $isSysadminAction = false,
        public array $metadata = [],
        public ?Request $request = null,
    ) {}
}
