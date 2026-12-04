<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Strategies;

use Modules\WorkshopTireShop\Domain\Enums\CountryCode;
use Modules\WorkshopTireShop\Domain\Exceptions\WorkshopTireShopException;
use Modules\WorkshopTireShop\Domain\ValueObjects\InvoiceLine;
use Modules\WorkshopTireShop\Domain\ValueObjects\TypeApproval;

/**
 * Switzerland: MFK (Motorfahrzeugkontrolle) and the Typenschein, and the advance disposal fee (vRG, tassa anticipata di smaltimento) on new tires.
 *
 * Inspection: passenger cars first after 5 years from the first registration, then after 3 more, then every 2 (5-3-2); the commercial and special classes
 * follow the configurable override (indicative: yearly). REFERENCE values, to be checked against the current cantonal practice.
 *
 * Typenschein (position 24 of the registration certificate, the type approval): the validator is deliberately tolerant. Accepted, after upper-casing and
 * removing spaces, dots and dashes: a 4 digit Swiss type approval number (swiss_tg_numeric), an alphanumeric code of 4 to 12 characters with at least one
 * digit (swiss_tg_alphanumeric) and a European whole vehicle type approval number (eu_wvta). The rules are NOT an official specification: the workshop
 * keeps the value of the certificate and the validator only catches typing mistakes. Verify with the cantonal road traffic office before making it strict.
 *
 * vRG: one line per tire category with the CHF fee per unit valid today (table wts_ch_disposal_tariffs, reference values flagged as indicative), at the
 * standard Swiss VAT rate (the fee is part of the price of the tire and follows its VAT). Only new tires are charged.
 */
final class ChMfkTypenscheinStrategy extends AbstractRegulatoryStrategy
{
    public function country(): CountryCode
    {
        return CountryCode::CH;
    }

    public function parseTypeApproval(string $raw): TypeApproval
    {
        $normalized = $this->normalizeCode($raw);

        if ($normalized === '') {
            return new TypeApproval($raw, '', false, null, ['type_approval.empty']);
        }

        $eu = $this->parseEuApproval($raw, $normalized);

        if ($eu !== null) {
            return $eu;
        }

        if (preg_match('/^\d{4}$/', $normalized) === 1) {
            return new TypeApproval($raw, $normalized, true, 'swiss_tg_numeric');
        }

        if (preg_match('/^[A-Z0-9]*$/', $normalized) !== 1) {
            return new TypeApproval($raw, $normalized, false, null, ['type_approval.invalid_characters']);
        }

        if (strlen($normalized) < 4) {
            return new TypeApproval($raw, $normalized, false, null, ['type_approval.too_short']);
        }

        if (strlen($normalized) > 12) {
            return new TypeApproval($raw, $normalized, false, null, ['type_approval.too_long']);
        }

        if (preg_match('/\d/', $normalized) !== 1) {
            return new TypeApproval($raw, $normalized, false, null, ['type_approval.no_digit']);
        }

        return new TypeApproval($raw, $normalized, true, 'swiss_tg_alphanumeric');
    }

    public function invoiceLines(array $tireLines): array
    {
        $quantities = [];

        foreach ($tireLines as $line) {
            if ($line->isNew && $line->quantity > 0) {
                $quantities[$line->category->value] = ($quantities[$line->category->value] ?? 0) + $line->quantity;
            }
        }

        if ($quantities === []) {
            return [];
        }

        $tariffs = [];

        foreach ($this->tariffs->chDisposalTariffs($this->clock->today()) as $tariff) {
            $tariffs[$tariff->category->value] ??= $tariff;
        }

        $lines = [];

        foreach ($quantities as $category => $quantity) {
            $tariff = $tariffs[$category] ?? throw WorkshopTireShopException::because('vrg_tariff_missing', ['category' => $category]);
            $lines[] = new InvoiceLine('VRG', 'invoice.vrg_line', ['category' => $category], $quantity, $tariff->amountPerUnit, $this->vatRate($tariff->vatRegime));
        }

        return $lines;
    }
}
