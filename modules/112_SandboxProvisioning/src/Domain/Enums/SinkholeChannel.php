<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Domain\Enums;

/**
 * Outbound channel neutralised by the sink-hole of a sandbox.
 */
enum SinkholeChannel: string
{
    case Email = 'email';
    case Sms = 'sms';
    case Notification = 'notification';
    case Sdi = 'sdi';
    case Ebill = 'ebill';
    case QrBill = 'qr_bill';
    case Banking = 'banking';
    case Webhook = 'webhook';
    case Http = 'http';

    /**
     * Channel of an outbound HTTP call, guessed from the host and the path: the generic net of the sink-hole for every integration that has no dedicated seam.
     */
    public static function fromUrl(string $url): self
    {
        $url = strtolower($url);

        return match (true) {
            (bool) preg_match('/sdi|fatturapa|acubeapi|invoicetronic|openapi\.it|agenziaentrate/', $url) => self::Sdi,
            (bool) preg_match('/ebill|paynet|postfinance|six-group/', $url) => self::Ebill,
            (bool) preg_match('/qr-?bill|qrbill/', $url) => self::QrBill,
            (bool) preg_match('/psd2|openbanking|open-banking|fabrick|blink|bank|camt|pain\.001|iso20022/', $url) => self::Banking,
            (bool) preg_match('/webhook|hooks\./', $url) => self::Webhook,
            default => self::Http,
        };
    }
}
