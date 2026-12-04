<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Domain\Enums;

/**
 * Invoice states of Aruba (chapter 8) with the SDI notification that sets them.
 */
enum ArubaInvoiceStatus: string
{
    case Processing = 'processing';
    case ProcessingError = 'processing_error';
    case Sent = 'sent';
    case Rejected = 'rejected';
    case NotDelivered = 'not_delivered';
    case UndeliverableAddress = 'undeliverable_address';
    case Delivered = 'delivered';
    case Accepted = 'accepted';
    case Refused = 'refused';
    case DeadlineExpired = 'deadline_expired';
    case Received = 'received';

    /**
     * Numeric code of Aruba (1 to 10); the receipt of a received invoice has none.
     */
    public function code(): ?int
    {
        return match ($this) {
            self::Processing => 1,
            self::ProcessingError => 2,
            self::Sent => 3,
            self::Rejected => 4,
            self::NotDelivered => 5,
            self::UndeliverableAddress => 6,
            self::Delivered => 7,
            self::Accepted => 8,
            self::Refused => 9,
            self::DeadlineExpired => 10,
            self::Received => null,
        };
    }

    public static function fromCode(?int $code): self
    {
        foreach (self::cases() as $case) {
            if ($code !== null && $case->code() === $code) {
                return $case;
            }
        }

        return self::Processing;
    }

    /**
     * Maps the status text that Aruba returns ("Presa in carico", "Consegnata", ...), or the numeric code when it is known.
     */
    public static function fromAruba(?string $text, ?int $code = null): self
    {
        if ($code !== null && $code >= 1 && $code <= 10) {
            return self::fromCode($code);
        }

        return match (mb_strtolower(trim((string) $text))) {
            'presa in carico' => self::Processing,
            'errore elaborazione' => self::ProcessingError,
            'inviata' => self::Sent,
            'scartata' => self::Rejected,
            'non consegnata' => self::NotDelivered,
            'recapito impossibile' => self::UndeliverableAddress,
            'consegnata' => self::Delivered,
            'accettata' => self::Accepted,
            'rifiutata' => self::Refused,
            'decorrenza termini' => self::DeadlineExpired,
            'ricevuta' => self::Received,
            default => self::Processing,
        };
    }

    /**
     * Event code of the invoice engine (ProcessSdiNotification) that corresponds to this state, null when the engine has no equivalent.
     */
    public function engineEvent(): ?string
    {
        return match ($this) {
            self::Rejected => 'NS',
            self::NotDelivered => 'MC',
            self::UndeliverableAddress => 'AT',
            self::Delivered => 'RC',
            self::Accepted => 'NEC1',
            self::Refused => 'NEC2',
            self::DeadlineExpired => 'DT',
            default => null,
        };
    }

    /**
     * Final states: no further notification is expected.
     */
    public function isFinal(): bool
    {
        return in_array($this, [self::ProcessingError, self::Rejected, self::UndeliverableAddress, self::Accepted, self::Refused, self::DeadlineExpired, self::Received], true);
    }
}
