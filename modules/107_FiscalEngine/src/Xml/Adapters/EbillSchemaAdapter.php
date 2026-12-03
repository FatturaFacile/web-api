<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Xml\Adapters;

use Modules\FiscalEngine\Contracts\XmlSchemaValidatorInterface;
use Modules\SwissEbill\Domain\Exceptions\EbillValidationException;
use Modules\SwissEbill\Infrastructure\Xml\EbillPayloadValidator;

/**
 * Swiss eBill invoice payload: wraps the payload validator of the eBill module and flattens its violations into messages.
 */
final class EbillSchemaAdapter implements XmlSchemaValidatorInterface
{
    public function __construct(private readonly EbillPayloadValidator $validator) {}

    public function schema(): string
    {
        return 'ebill';
    }

    public function version(): string
    {
        return 'swiss-ebill-invoice v1';
    }

    public function errors(string $xml): array
    {
        try {
            $this->validator->assertValid($xml);
        } catch (EbillValidationException $exception) {
            return array_values(array_map(
                static fn (array $violation): string => trim((string) ($violation['field'] ?? '') !== '' ? (string) $violation['field'] : (string) ($violation['code'] ?? 'xsd_invalid')),
                $exception->violations,
            ));
        }

        return [];
    }
}
