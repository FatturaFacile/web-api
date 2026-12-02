<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Enums;

/**
 * Legal proof receipts: the PEC receipts (DPR 68/2005, DM 2 November 2005) and the receipts of the Swiss recognized platforms (ZertES, OEl-LP).
 */
enum ReceiptType: string
{
    case Accettazione = 'accettazione';
    case NonAccettazione = 'non_accettazione';
    case PresaInCarico = 'presa_in_carico';
    case AvvenutaConsegna = 'avvenuta_consegna';
    case MancataConsegna = 'mancata_consegna';
    case RilevazioneVirus = 'rilevazione_virus';
    case PreavvisoErroreConsegna = 'preavviso_errore_consegna';
    case DispatchReceipt = 'dispatch_receipt';
    case DeliveryReceipt = 'delivery_receipt';
    case ReadReceipt = 'read_receipt';
    case DeliveryFailure = 'delivery_failure';

    /**
     * The receipt proves that the message reached the recipient: the legal date of notification.
     */
    public function isDelivery(): bool
    {
        return $this === self::AvvenutaConsegna || $this === self::DeliveryReceipt;
    }

    public function isAcceptance(): bool
    {
        return $this === self::Accettazione || $this === self::DispatchReceipt;
    }

    public function isFailure(): bool
    {
        return in_array($this, [self::NonAccettazione, self::MancataConsegna, self::RilevazioneVirus, self::PreavvisoErroreConsegna, self::DeliveryFailure], true);
    }

    /**
     * Maps the `tipo` attribute of the daticert.xml `postacert` element and the `errore` flag to a receipt type.
     */
    public static function fromDaticert(string $tipo, string $errore = 'nessuno'): ?self
    {
        return match (strtolower(trim($tipo))) {
            'accettazione' => self::Accettazione,
            'non-accettazione' => self::NonAccettazione,
            'presa-in-carico' => self::PresaInCarico,
            'avvenuta-consegna' => self::AvvenutaConsegna,
            'errore-consegna' => self::MancataConsegna,
            'preavviso-errore-consegna' => self::PreavvisoErroreConsegna,
            'rilevazione-virus' => self::RilevazioneVirus,
            default => null,
        };
    }
}
