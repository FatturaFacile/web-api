<?php

declare(strict_types=1);

namespace Modules\Documents\Exceptions;

use Symfony\Component\HttpKernel\Exception\HttpException;

/**
 * The tenant has no room left in its vault: answers 413 Payload Too Large.
 */
final class StorageQuotaExceededException extends HttpException
{
    public function __construct(public readonly int $quotaBytes, public readonly int $usedBytes, public readonly int $requiredBytes)
    {
        parent::__construct(413, __('documents_errors.quota.exceeded', [
            'quota' => $quotaBytes,
            'used' => $usedBytes,
            'required' => $requiredBytes,
        ]));
    }
}
