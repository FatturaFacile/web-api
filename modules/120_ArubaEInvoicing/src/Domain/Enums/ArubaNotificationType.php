<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Domain\Enums;

/**
 * SDI notification types (chapters 12 and 13). NE carries the outcome of the buyer (EC01 accepted, EC02 refused).
 */
enum ArubaNotificationType: string
{
    case NS = 'NS';
    case RC = 'RC';
    case MC = 'MC';
    case NE = 'NE';
    case DT = 'DT';
    case AT = 'AT';
    case MT = 'MT';

    /**
     * Tolerant parser: accepts NE_EC01 / NEC1 style codes and lower case.
     *
     * @return array{0: self|null, 1: string|null} the type and the buyer outcome (EC01, EC02) when there is one
     */
    public static function parse(?string $raw): array
    {
        $value = strtoupper(trim((string) $raw));

        if (in_array($value, ['NE_EC01', 'NEC1', 'EC01'], true)) {
            return [self::NE, 'EC01'];
        }

        if (in_array($value, ['NE_EC02', 'NEC2', 'EC02'], true)) {
            return [self::NE, 'EC02'];
        }

        return [self::tryFrom($value), null];
    }

    public function status(?string $outcome = null): ArubaInvoiceStatus
    {
        return match ($this) {
            self::NS => ArubaInvoiceStatus::Rejected,
            self::RC => ArubaInvoiceStatus::Delivered,
            self::MC => ArubaInvoiceStatus::NotDelivered,
            self::AT => ArubaInvoiceStatus::UndeliverableAddress,
            self::DT => ArubaInvoiceStatus::DeadlineExpired,
            self::NE => $outcome === 'EC02' ? ArubaInvoiceStatus::Refused : ArubaInvoiceStatus::Accepted,
            self::MT => ArubaInvoiceStatus::Received,
        };
    }

    /**
     * Event code of the invoice engine (ProcessSdiNotification), null for notifications that change nothing there.
     */
    public function engineEvent(?string $outcome = null): ?string
    {
        return match ($this) {
            self::NS => 'NS',
            self::RC => 'RC',
            self::MC => 'MC',
            self::AT => 'AT',
            self::DT => 'DT',
            self::NE => $outcome === 'EC02' ? 'NEC2' : 'NEC1',
            self::MT => null,
        };
    }

    /**
     * Notification types the SDI simulator can emit (chapter 15).
     *
     * @return list<string>
     */
    public static function simulable(): array
    {
        return ['NS', 'MC', 'AT', 'RC', 'NE_EC01', 'NE_EC02', 'DT'];
    }
}
