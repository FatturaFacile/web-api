<?php

declare(strict_types=1);

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Illuminate\Support\Str;

class ScrapMetalTradingLocalizationSeeder extends Seeder
{
    public function run(): void
    {
        if (! Schema::hasTable('translations')) {
            return;
        }

        $entries = [
            'scrap_metal.menu.title' => [
                'en' => 'Scrap Metal & Weighbridge',
                'it-IT' => 'Commercio Metalli & Pesa a Ponte',
                'it-CH' => 'Commercio Metalli & Pesa a Ponte',
                'de-CH' => 'Metallhandel & Brückenwaage',
                'fr-CH' => 'Négoce de Métaux & Pont-Bascule',
            ],
            'scrap_metal.dashboard.title' => [
                'en' => 'Yard & Weighbridge Dashboard',
                'it-IT' => 'Cruscotto Piazzale & Pesa a Ponte',
                'it-CH' => 'Cruscotto Piazzale & Pesa a Ponte',
                'de-CH' => 'Platz- & Brückenwaagen-Dashboard',
                'fr-CH' => 'Tableau de Bord Cour & Pont-Bascule',
            ],
            'scrap_metal.dashboard.active_trucks' => [
                'en' => 'Active Trucks on Yard',
                'it-IT' => 'Mezzi Attivi in Piazzale',
                'it-CH' => 'Mezzi Attivi in Piazzale',
                'de-CH' => 'Aktive LKW auf dem Platz',
                'fr-CH' => 'Camions Actifs sur le Parc',
            ],
            'scrap_metal.dashboard.lme_ticker' => [
                'en' => 'Live LME & FX Ticker',
                'it-IT' => 'Quotazioni LME & Cambi Live',
                'it-CH' => 'Quotazioni LME & Cambi Live',
                'de-CH' => 'Live LME- & Devisenkurse',
                'fr-CH' => 'Cotations LME & Changes en Direct',
            ],
            'scrap_metal.tickets.title' => [
                'en' => 'Weighbridge Tickets',
                'it-IT' => 'Cartellini Pesa a Ponte',
                'it-CH' => 'Cartellini Pesa a Ponte',
                'de-CH' => 'Wiegescheine',
                'fr-CH' => 'Tickets de Pesée',
            ],
            'scrap_metal.tickets.new' => [
                'en' => 'New Weighbridge Ticket',
                'it-IT' => 'Nuovo Cartellino Pesa',
                'it-CH' => 'Nuovo Cartellino Pesa',
                'de-CH' => 'Neuer Wiegeschein',
                'fr-CH' => 'Nouveau Ticket de Pesée',
            ],
            'scrap_metal.tickets.plate_lookup' => [
                'en' => 'Lookup Vehicle Tare',
                'it-IT' => 'Cerca Tara Targa',
                'it-CH' => 'Cerca Tara Targa',
                'de-CH' => 'Fahrzeugtara suchen',
                'fr-CH' => 'Rechercher Tare Véhicule',
            ],
            'scrap_metal.tickets.sterro' => [
                'en' => 'Impurity / Sterro (%)',
                'it-IT' => 'Sterro / Impurità (%)',
                'it-CH' => 'Sterro / Impurità (%)',
                'de-CH' => 'Abzug / Verunreinigung (%)',
                'fr-CH' => 'Réfaction / Impuretés (%)',
            ],
            'scrap_metal.tickets.yield' => [
                'en' => 'Recovery Yield (%)',
                'it-IT' => 'Resa Recupero (%)',
                'it-CH' => 'Resa Recupero (%)',
                'de-CH' => 'Ausbeute (%)',
                'fr-CH' => 'Rendement (%)',
            ],
            'scrap_metal.tickets.acceptance_pdf' => [
                'en' => 'Acceptance Report (PDF)',
                'it-IT' => 'Verbale Fotografico (PDF)',
                'it-CH' => 'Verbale Fotografico (PDF)',
                'de-CH' => 'Abnahmebericht (PDF)',
                'fr-CH' => 'Procès-Verbal Photo (PDF)',
            ],
            'scrap_metal.tickets.reverse_charge' => [
                'en' => 'Emit Reverse Charge Art. 74 (N6.1)',
                'it-IT' => 'Emetti Reverse Charge Art. 74 (N6.1)',
                'it-CH' => 'Emetti Reverse Charge Art. 74 (N6.1)',
                'de-CH' => 'Reverse Charge Art. 74 (N6.1) ausstellen',
                'fr-CH' => 'Émettre Autoliquidation Art. 74 (N6.1)',
            ],
            'scrap_metal.lme.title' => [
                'en' => 'LME Quotes & Fixing Contracts',
                'it-IT' => 'Quotazioni LME & Contratti Fixing',
                'it-CH' => 'Quotazioni LME & Contratti Fixing',
                'de-CH' => 'LME-Kurse & Fixing-Verträge',
                'fr-CH' => 'Cotations LME & Contrats Fixing',
            ],
            'scrap_metal.receipts.title' => [
                'en' => 'Private Seller Receipts & AML',
                'it-IT' => 'Ricevute Privati & Antiriciclaggio',
                'it-CH' => 'Ricevute Privati & Antiriciclaggio',
                'de-CH' => 'Privatankauf-Quittungen & GwG',
                'fr-CH' => 'Reçus Particuliers & LBA',
            ],
            'scrap_metal.receipts.aml_blocked' => [
                'en' => 'Cash payment exceeds statutory AML threshold.',
                'it-IT' => 'Pagamento in contanti oltre la soglia antiriciclaggio.',
                'it-CH' => 'Pagamento in contanti oltre la soglia antiriciclaggio.',
                'de-CH' => 'Barzahlung überschreitet den gesetzlichen GwG-Schwellenwert.',
                'fr-CH' => 'Paiement en espèces supérieur au seuil LBA.',
            ],
            'scrap_metal.metals.CU' => [
                'en' => 'Copper (CU)',
                'it-IT' => 'Rame (CU)',
                'it-CH' => 'Rame (CU)',
                'de-CH' => 'Kupfer (CU)',
                'fr-CH' => 'Cuivre (CU)',
            ],
            'scrap_metal.metals.AL' => [
                'en' => 'Aluminum (AL)',
                'it-IT' => 'Alluminio (AL)',
                'it-CH' => 'Alluminio (AL)',
                'de-CH' => 'Aluminium (AL)',
                'fr-CH' => 'Aluminium (AL)',
            ],
            'scrap_metal.metals.FE' => [
                'en' => 'Ferrous Scrap (FE)',
                'it-IT' => 'Rottame Ferroso (FE)',
                'it-CH' => 'Rottame Ferroso (FE)',
                'de-CH' => 'Eisenschrott (FE)',
                'fr-CH' => 'Ferraille (FE)',
            ],
        ];

        $now = now();
        foreach ($entries as $key => $locales) {
            foreach ($locales as $locale => $value) {
                DB::table('translations')->updateOrInsert(
                    ['key' => $key, 'locale' => $locale],
                    [
                        'id' => (string) Str::uuid(),
                        'value' => $value,
                        'group' => 'scrap_metal',
                        'updated_at' => $now,
                        'created_at' => $now,
                    ]
                );
            }
        }
    }
}
