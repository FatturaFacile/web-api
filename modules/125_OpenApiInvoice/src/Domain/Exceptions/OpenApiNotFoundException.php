<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Domain\Exceptions;

final class OpenApiNotFoundException extends OpenApiInvoiceException
{
    public function __construct(string $errorCode = 'record_not_found')
    {
        parent::__construct($errorCode, 'Record not found.', 404);
    }
}
