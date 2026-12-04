<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Enums;

/**
 * How a fiscal device (or the fiscal cloud service) is spoken to.
 */
enum DriverProtocol: string
{
    case EpsonFiscalXml = 'EpsonFiscalXml';
    case CustomProtocol = 'CustomProtocol';
    case RchProtocol = 'RchProtocol';
    case AdeCloudDocumentoCommerciale = 'AdeCloudDocumentoCommerciale';
    case SwissEscPos = 'SwissEscPos';

    /**
     * @return list<string>
     */
    public function countries(): array
    {
        return match ($this) {
            self::SwissEscPos => ['CH'],
            default => ['IT'],
        };
    }

    public function supportsCountry(string $countryCode): bool
    {
        return in_array($countryCode, $this->countries(), true);
    }

    /**
     * Serial or LAN printers are reached through the network by the server; the cloud service is an HTTPS API.
     */
    public function isCloud(): bool
    {
        return $this === self::AdeCloudDocumentoCommerciale;
    }

    /**
     * @return 'xml'|'json'|'escpos-base64'
     */
    public function payloadFormat(): string
    {
        return match ($this) {
            self::AdeCloudDocumentoCommerciale => 'json',
            self::SwissEscPos => 'escpos-base64',
            default => 'xml',
        };
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
