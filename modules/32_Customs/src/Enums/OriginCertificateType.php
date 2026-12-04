<?php

declare(strict_types=1);

namespace Modules\Customs\Enums;

/**
 * Movement certificates that prove preferential origin: EUR.1 (bilateral free trade agreements, such as CH-EU 1972), EUR-MED
 * (Pan-Euro-Mediterranean cumulation) and A.TR (EU-Turkey customs union, industrial goods in free circulation).
 */
enum OriginCertificateType: string
{
    case Eur1 = 'eur1';
    case EurMed = 'eur_med';
    case Atr = 'atr';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    /**
     * The proof type code the free trade agreement catalog uses (`free_trade_agreements.proof_types`).
     */
    public function proofCode(): string
    {
        return match ($this) {
            self::Eur1 => 'EUR1',
            self::EurMed => 'EUR_MED',
            self::Atr => 'ATR',
        };
    }

    /**
     * The prefix of the numbers the company gives to its certificates.
     */
    public function numberPrefix(): string
    {
        return match ($this) {
            self::Eur1 => 'EUR1',
            self::EurMed => 'EURMED',
            self::Atr => 'ATR',
        };
    }

    /**
     * Whether the certificate needs a free trade agreement that lists it, or is covered by a customs union instead.
     */
    public function coveredByCustomsUnion(string $importerCountry): bool
    {
        return $this === self::Atr && $importerCountry === 'TR';
    }
}
