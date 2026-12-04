<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\Exceptions;

use DomainException;

/**
 * A business rule of the NSO order handling that was broken. The code names the text in the translation seeders (PA.NSO.ERR.<code>).
 */
final class NsoOrderException extends DomainException
{
    /**
     * @param  array<string, string>  $params
     */
    public function __construct(public readonly string $errorCode, public readonly array $params = [])
    {
        parent::__construct($errorCode);
    }
}
