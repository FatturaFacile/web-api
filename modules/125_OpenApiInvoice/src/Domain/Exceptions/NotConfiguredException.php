<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Domain\Exceptions;

/**
 * The company has no enabled OpenAPI.com connection with a token yet.
 */
final class NotConfiguredException extends OpenApiInvoiceException
{
    public function __construct(string $errorCode = 'not_configured')
    {
        parent::__construct($errorCode, 'The OpenAPI.com Invoice connection is not configured.', 409);
    }
}
