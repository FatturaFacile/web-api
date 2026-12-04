<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\Exceptions;

use DomainException;

/**
 * A master data rule was violated. `errorKey` is the key under `mdm.errors` in the lang files, so the API answers in the language of the user.
 */
final class MasterDataException extends DomainException
{
    /**
     * @param  array<string, scalar>  $replace
     */
    public function __construct(public readonly string $errorKey, public readonly array $replace = [], public readonly int $status = 422)
    {
        parent::__construct($errorKey);
    }

    public static function notFound(string $errorKey): self
    {
        return new self($errorKey, [], 404);
    }
}
