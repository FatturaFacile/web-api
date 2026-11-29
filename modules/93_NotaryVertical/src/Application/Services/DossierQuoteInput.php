<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Application\Services;

use Modules\NotaryVertical\Models\DeedDossier;
use Modules\NotaryVertical\Models\DossierAsset;

/**
 * Builds the input of the tax calculator from a dossier and its assets, and reads the repertory amounts back from a quote.
 */
final class DossierQuoteInput
{
    /**
     * @return array<string, mixed>
     */
    public function fromDossier(DeedDossier $dossier): array
    {
        $dossier->loadMissing('assets');
        $main = $dossier->assets->where('asset_type.value', 'real_estate')->where('is_appurtenance', false);
        $first = $main->first();

        return [
            'jurisdiction' => $dossier->jurisdiction->value,
            'category' => $dossier->category->value,
            'canton' => $dossier->canton,
            'scenario' => $dossier->property_scenario?->value,
            'price' => (float) $dossier->declared_value,
            'prezzo_valore' => $dossier->prezzo_valore,
            'cadastral_income' => $main->sum(static fn (DossierAsset $asset): float => (float) $asset->cadastral_income),
            'cadastral_category' => $first->cadastral_category ?? 'A/2',
            'appurtenances' => $dossier->assets->where('is_appurtenance', true)->map(static fn (DossierAsset $asset): array => [
                'category' => (string) $asset->cadastral_category,
                'income' => (float) $asset->cadastral_income,
            ])->values()->all(),
            'mortgage_amount' => (float) $dossier->mortgage_amount,
            'previous_home_tax_paid' => (float) $dossier->previous_home_tax_paid,
            'acquisition_price' => (float) ($dossier->acquisition_price ?? 0),
            'investments' => (float) ($dossier->investments ?? 0),
            'holding_years' => (int) ($dossier->holding_years ?? 0),
            'client_is_withholding_agent' => $dossier->client_is_withholding_agent,
        ];
    }

    /**
     * Repertory fee, Tassa di Archivio, Cassa and cantonal duties of a quote, in cents.
     *
     * @param  array<string, mixed>  $quote
     * @return array{fee_cents: int, archive_tax_cents: int, cassa_cents: int, cantonal_duties_cents: int}
     */
    public function repertoryAmounts(array $quote): array
    {
        $cents = $quote['cents'];
        $byCode = [];

        foreach ($cents['anticipated'] as $line) {
            $byCode[$line['code']] = $line['cents'];
        }

        return [
            'fee_cents' => (int) $cents['fee'],
            'archive_tax_cents' => (int) ($byCode['archive_tax'] ?? 0),
            'cassa_cents' => (int) $cents['cassa'],
            'cantonal_duties_cents' => (int) (($byCode['land_registry_fee'] ?? 0) + ($byCode['transfer_duty'] ?? 0) + ($byCode['stamp_emolument'] ?? 0)),
        ];
    }
}
