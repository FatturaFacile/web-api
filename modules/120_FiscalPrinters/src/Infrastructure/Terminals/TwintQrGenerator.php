<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Infrastructure\Terminals;

/**
 * The payload of the TWINT QR code of one payment: the merchant, the exact amount, the currency and the reference of the transaction, signed so
 * that the payment cannot be altered between the till and the customer's phone. The till renders the payload as a QR code.
 */
final class TwintQrGenerator
{
    public function generate(string $merchantId, string $amount, string $currency, string $reference): string
    {
        $query = http_build_query(['merchant' => $merchantId, 'amount' => bcadd($amount, '0', 2), 'currency' => strtoupper($currency), 'ref' => $reference]);

        return 'twint://pay?'.$query.'&sig='.hash_hmac('sha256', $query, (string) config('app.key'));
    }

    public function isValid(string $payload): bool
    {
        if (preg_match('#^twint://pay\?(?<query>.+)&sig=(?<sig>[0-9a-f]{64})$#', $payload, $parts) !== 1) {
            return false;
        }

        return hash_equals(hash_hmac('sha256', $parts['query'], (string) config('app.key')), $parts['sig']);
    }
}
