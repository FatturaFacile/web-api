<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Domain\Enums;

/**
 * The two hosts of the OpenAPI.com Invoice API: the live service and its sandbox.
 */
enum OpenApiEnvironment: string
{
    case Sandbox = 'sandbox';
    case Production = 'production';

    public function baseUrl(): string
    {
        return rtrim((string) config('openapi_invoice.base_urls.'.$this->value), '/');
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
