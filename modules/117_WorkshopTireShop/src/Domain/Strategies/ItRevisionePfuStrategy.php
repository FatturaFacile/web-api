<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Strategies;

use Modules\WorkshopTireShop\Domain\Enums\CountryCode;
use Modules\WorkshopTireShop\Domain\Exceptions\WorkshopTireShopException;
use Modules\WorkshopTireShop\Domain\ValueObjects\InvoiceLine;
use Modules\WorkshopTireShop\Domain\ValueObjects\TypeApproval;

/**
 * Italy: revisione MCTC and the PFU environmental contribution (contributo ambientale, D.M. 82/2011) on new tires.
 *
 * Revisione: passenger cars first after 4 years from the first registration, then every 2 (4-2); commercial and special classes follow the configurable
 * override (indicative: yearly).
 *
 * PFU: the contribution is mapped from the weight of each new tire to a bracket (min, max] of the table wts_pfu_brackets, as an amount per unit excluding
 * VAT, and shown on the invoice as a separate line per bracket with the quantity of tires. ASSUMPTION: the contribution is shown separately but taxed
 * with VAT like the tire (the regime comes from the bracket row, standard by default). The seeded amounts are INDICATIVE reference values: verify them
 * with the current Ecopneus / CONAI tariff before billing. Only new tires are charged (a retreaded or used tire is not).
 *
 * Type approval: the Italian homologation number: a European whole vehicle type approval number (eu_wvta) or a national code of 4 to 30 characters
 * (letters, digits, "/", "*"), tolerant like the Swiss validator.
 */
final class ItRevisionePfuStrategy extends AbstractRegulatoryStrategy
{
    public function country(): CountryCode
    {
        return CountryCode::IT;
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

        if (preg_match('/^[A-Z0-9\/*]*$/', $normalized) !== 1) {
            return new TypeApproval($raw, $normalized, false, null, ['type_approval.invalid_characters']);
        }

        if (strlen($normalized) < 4) {
            return new TypeApproval($raw, $normalized, false, null, ['type_approval.too_short']);
        }

        if (strlen($normalized) > 30) {
            return new TypeApproval($raw, $normalized, false, null, ['type_approval.too_long']);
        }

        return new TypeApproval($raw, $normalized, true, 'it_omologazione');
    }

    public function invoiceLines(array $tireLines): array
    {
        $newTires = array_values(array_filter($tireLines, static fn ($line): bool => $line->isNew && $line->quantity > 0));

        if ($newTires === []) {
            return [];
        }

        $brackets = $this->tariffs->pfuBrackets($this->clock->today());
        $grouped = [];

        foreach ($newTires as $line) {
            $bracket = null;

            foreach ($brackets as $candidate) {
                if ($candidate->contains($line->weightKg)) {
                    $bracket = $candidate;
                    break;
                }
            }

            if ($bracket === null) {
                throw WorkshopTireShopException::because('pfu_bracket_missing', ['weight_kg' => number_format($line->weightKg, 2, '.', '')]);
            }

            $grouped[$bracket->code] ??= ['bracket' => $bracket, 'quantity' => 0];
            $grouped[$bracket->code]['quantity'] += $line->quantity;
        }

        $lines = [];

        foreach ($grouped as $entry) {
            $bracket = $entry['bracket'];
            $range = number_format($bracket->minWeightKg, 2, '.', '').'-'.number_format($bracket->maxWeightKg, 2, '.', '');
            $lines[] = new InvoiceLine('PFU', 'invoice.pfu_line', ['weight_range' => $range], $entry['quantity'], $bracket->contributionAmount, $this->vatRate($bracket->vatRegime));
        }

        return $lines;
    }
}
