<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Database\Seeders;

use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Illuminate\Support\Str;

class PrivateSchoolLocalizationSeeder extends Seeder
{
    public function run(): void
    {
        if (! Schema::hasTable('translations')) {
            return;
        }

        $entries = [
            'private_schools.title' => [
                'en' => 'Private Schools & Boarding Colleges',
                'it-IT' => 'Scuole Private e Collegi',
                'it-CH' => 'Scuole Private e Collegi',
                'de-CH' => 'Privatschulen & Internate',
                'fr-CH' => 'Écoles Privées & Internats',
            ],
            'private_schools.nav.academic_setup' => [
                'en' => 'Academic Setup & Enrollments',
                'it-IT' => 'Anni Scolastici e Iscrizioni',
                'it-CH' => 'Anni Scolastici e Iscrizioni',
                'de-CH' => 'Schuljahre & Einschreibungen',
                'fr-CH' => 'Années Scolaires & Inscriptions',
            ],
            'private_schools.nav.tuition_billing' => [
                'en' => 'Tuition Billing & Collections',
                'it-IT' => 'Rette e Fatturazione',
                'it-CH' => 'Rette e Fatturazione',
                'de-CH' => 'Schulgeld & Abrechnung',
                'fr-CH' => 'Écolages & Facturation',
            ],
            'private_schools.nav.class_register' => [
                'en' => 'Electronic Class Register',
                'it-IT' => 'Registro Elettronico',
                'it-CH' => 'Registro Elettronico',
                'de-CH' => 'Elektronisches Klassenbuch',
                'fr-CH' => 'Journal de Classe Électronique',
            ],
            'private_schools.nav.scrutiny_report_cards' => [
                'en' => 'Scrutiny & Report Cards',
                'it-IT' => 'Scrutini e Pagelle',
                'it-CH' => 'Scrutini e Pagelle',
                'de-CH' => 'Zeugniskonferenz & Zeugnisse',
                'fr-CH' => 'Conseils de Classe & Bulletins',
            ],
            'private_schools.nav.compliance_exports' => [
                'en' => 'Ministerial & Tax Compliance',
                'it-IT' => 'Adempimenti MIM / 730 / UST',
                'it-CH' => 'Adempimenti MIM / 730 / UST',
                'de-CH' => 'Behördenexporte MIM / 730 / BFS',
                'fr-CH' => 'Conformité MIM / 730 / OFS',
            ],
            'private_schools.vat.it_art10_n20' => [
                'en' => 'VAT Exempt - Art. 10 n. 20 DPR 633/72 (Education)',
                'it-IT' => 'Esente IVA Art. 10 n. 20 DPR 633/72',
                'it-CH' => 'Esente IVA Art. 10 n. 20 DPR 633/72',
                'de-CH' => 'MWST-befreit Art. 10 Nr. 20 DPR 633/72',
                'fr-CH' => 'Exonéré TVA Art. 10 n° 20 DPR 633/72',
            ],
            'private_schools.vat.ch_art21_liva' => [
                'en' => 'VAT Exempt - Art. 21 Abs. 2 Ziff. 11 MWSTG / LIVA',
                'it-IT' => 'Esente IVA Art. 21 cpv. 2 n. 11 LIVA',
                'it-CH' => 'Esente IVA Art. 21 cpv. 2 n. 11 LIVA',
                'de-CH' => 'MWST-befreit Art. 21 Abs. 2 Ziff. 11 MWSTG',
                'fr-CH' => 'Exonéré TVA Art. 21 al. 2 ch. 11 LTVA',
            ],
            'private_schools.arrears.locked' => [
                'en' => 'Re-enrollment locked due to overdue tuition',
                'it-IT' => 'Reiscrizione bloccata per morosità',
                'it-CH' => 'Reiscrizione bloccata per morosità',
                'de-CH' => 'Wiedereinschreibung wegen Zahlungsrückstand gesperrt',
                'fr-CH' => 'Réinscription bloquée pour arriérés',
            ],
        ];

        $now = now();
        foreach ($entries as $key => $locales) {
            foreach ($locales as $locale => $value) {
                DB::table('translations')->updateOrInsert(
                    ['key' => $key, 'locale' => $locale],
                    ['id' => (string) Str::uuid(), 'value' => $value, 'updated_at' => $now, 'created_at' => $now],
                );
            }
        }
    }
}
