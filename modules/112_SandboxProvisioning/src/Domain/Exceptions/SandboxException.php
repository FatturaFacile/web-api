<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Domain\Exceptions;

use RuntimeException;

/**
 * A refusal of the sandbox domain. The message is a translated text of lang/*\/sandbox_provisioning.php; the status is the HTTP status of the answer.
 */
final class SandboxException extends RuntimeException
{
    private function __construct(string $message, public readonly int $status = 422, public readonly string $reason = 'invalid')
    {
        parent::__construct($message);
    }

    public static function productionTenant(): self
    {
        return new self(__('sandbox_provisioning.errors.production_tenant'), 403, 'production_tenant');
    }

    public static function notASandbox(): self
    {
        return new self(__('sandbox_provisioning.errors.not_a_sandbox'), 403, 'not_a_sandbox');
    }

    public static function unknownBlueprint(string $code): self
    {
        return new self(__('sandbox_provisioning.errors.unknown_blueprint', ['code' => $code]), 404, 'unknown_blueprint');
    }

    public static function cannotReset(): self
    {
        return new self(__('sandbox_provisioning.errors.cannot_reset'), 409, 'cannot_reset');
    }

    public static function notReady(): self
    {
        return new self(__('sandbox_provisioning.errors.not_ready'), 409, 'not_ready');
    }

    public static function invalidAccessToken(): self
    {
        return new self(__('sandbox_provisioning.errors.invalid_access_token'), 403, 'invalid_access_token');
    }

    public static function unknownPersona(string $persona): self
    {
        return new self(__('sandbox_provisioning.errors.unknown_persona', ['persona' => $persona]), 422, 'unknown_persona');
    }

    public static function notAMember(): self
    {
        return new self(__('sandbox_provisioning.errors.not_a_member'), 403, 'not_a_member');
    }

    public static function sourceNotCloneable(): self
    {
        return new self(__('sandbox_provisioning.errors.source_not_cloneable'), 422, 'source_not_cloneable');
    }

    public static function snapshotMissing(string $code): self
    {
        return new self(__('sandbox_provisioning.errors.snapshot_missing', ['code' => $code]), 409, 'snapshot_missing');
    }
}
