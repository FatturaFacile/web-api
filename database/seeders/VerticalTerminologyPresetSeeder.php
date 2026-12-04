<?php

declare(strict_types=1);

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

/**
 * The vertical terminology presets of the i18n customizer (Mod 131, issue #377): funeral services (FUNERAL_140), law firms (LEGAL_157),
 * real estate (REAL_ESTATE_132) and construction (CONSTRUCTION_110). A preset renames the labels of the generic ERP (customer, project,
 * work order, quote) into the words of the trade, for the five locales it-CH, it-IT, de-CH, fr-CH and en-US. Statutory texts are never part of
 * a preset. Idempotent: the preset is updated by its code and its version hash follows its content.
 */
final class VerticalTerminologyPresetSeeder extends Seeder
{
    public function run(): void
    {
        foreach (self::presets() as $code => $preset) {
            $dictionaries = self::dictionaries($preset['texts']);
            $json = (string) json_encode($dictionaries, JSON_UNESCAPED_UNICODE | JSON_THROW_ON_ERROR);
            $now = now();
            $values = [
                'name_key' => "I18N_CUSTOMIZER.PRESETS.{$code}.NAME",
                'description_key' => "I18N_CUSTOMIZER.PRESETS.{$code}.DESCRIPTION",
                'locale_dictionaries_json' => $json,
                'auto_apply_on_module_activation' => $preset['auto_apply'],
                'version_hash' => hash('sha256', $json),
                'updated_at' => $now,
            ];

            $exists = DB::table('vertical_terminology_presets')->whereNull('tenant_id')->where('vertical_code', $code)->exists();

            if ($exists) {
                DB::table('vertical_terminology_presets')->whereNull('tenant_id')->where('vertical_code', $code)->update($values);
            } else {
                DB::table('vertical_terminology_presets')->insert($values + ['id' => (string) Str::uuid7(), 'tenant_id' => null, 'vertical_code' => $code, 'created_at' => $now]);
            }
        }
    }

    /**
     * Builds locale code => { key => text } from texts written as [it, en, de, fr]: Italian serves it-CH and it-IT, English en-US.
     *
     * @param  array<string, array{0: string, 1: string, 2: string, 3: string}>  $texts
     * @return array<string, array<string, string>>
     */
    public static function dictionaries(array $texts): array
    {
        $dictionaries = ['it-CH' => [], 'it-IT' => [], 'de-CH' => [], 'fr-CH' => [], 'en-US' => []];

        foreach ($texts as $key => [$it, $en, $de, $fr]) {
            $dictionaries['it-CH'][$key] = $it;
            $dictionaries['it-IT'][$key] = $it;
            $dictionaries['de-CH'][$key] = $de;
            $dictionaries['fr-CH'][$key] = $fr;
            $dictionaries['en-US'][$key] = $en;
        }

        return $dictionaries;
    }

    /**
     * @return array<string, array{auto_apply: bool, texts: array<string, array{0: string, 1: string, 2: string, 3: string}>}>
     */
    public static function presets(): array
    {
        return [
            'FUNERAL_140' => [
                'auto_apply' => true,
                'texts' => [
                    'SALES.COL_CLIENT' => ['Famiglia', 'Family', 'Angehörige', 'Famille'],
                    'RES.F.customer_name' => ['Famiglia', 'Family', 'Angehörige', 'Famille'],
                    'PAGE_TITLE.PROGETTI' => ['Servizi funebri', 'Funeral services', 'Bestattungen', 'Obsèques'],
                    'PRJ.LBL_PROJECT' => ['Servizio funebre', 'Funeral service', 'Bestattung', 'Obsèques'],
                    'RES.F.project_id' => ['Servizio funebre', 'Funeral service', 'Bestattung', 'Obsèques'],
                    'PAGE_TITLE.PREVENTIVI' => ['Preventivi funebri', 'Funeral estimates', 'Bestattungsofferten', 'Devis funéraires'],
                    'BREADCRUMB.PREVENTIVI' => ['Preventivi funebri', 'Funeral estimates', 'Bestattungsofferten', 'Devis funéraires'],
                    'FS_WORK_ORDERS.TITLE' => ['Cerimonie e servizi', 'Ceremonies and services', 'Trauerfeiern und Dienste', 'Cérémonies et services'],
                    'NAV.FS_WORK_ORDERS' => ['Cerimonie e servizi', 'Ceremonies and services', 'Trauerfeiern und Dienste', 'Cérémonies et services'],
                ],
            ],
            'LEGAL_157' => [
                'auto_apply' => false,
                'texts' => [
                    'SALES.COL_CLIENT' => ['Mandante', 'Client', 'Mandant', 'Mandant'],
                    'RES.F.customer_name' => ['Mandante', 'Client', 'Mandant', 'Mandant'],
                    'PAGE_TITLE.PROGETTI' => ['Pratiche', 'Matters', 'Fälle', 'Dossiers'],
                    'PRJ.LBL_PROJECT' => ['Pratica', 'Matter', 'Fall', 'Dossier'],
                    'RES.F.project_id' => ['Pratica', 'Matter', 'Fall', 'Dossier'],
                    'PAGE_TITLE.PREVENTIVI' => ['Preventivi di onorario', 'Fee estimates', 'Honorarofferten', 'Devis d’honoraires'],
                    'BREADCRUMB.PREVENTIVI' => ['Preventivi di onorario', 'Fee estimates', 'Honorarofferten', 'Devis d’honoraires'],
                    'FS_WORK_ORDERS.TITLE' => ['Incarichi', 'Assignments', 'Aufträge', 'Missions'],
                    'NAV.FS_WORK_ORDERS' => ['Incarichi', 'Assignments', 'Aufträge', 'Missions'],
                ],
            ],
            'REAL_ESTATE_132' => [
                'auto_apply' => false,
                'texts' => [
                    'SALES.COL_CLIENT' => ['Cliente', 'Client', 'Auftraggeber', 'Client'],
                    'RES.F.customer_name' => ['Cliente', 'Client', 'Auftraggeber', 'Client'],
                    'PAGE_TITLE.PROGETTI' => ['Immobili', 'Properties', 'Objekte', 'Biens'],
                    'PRJ.LBL_PROJECT' => ['Immobile', 'Property', 'Objekt', 'Bien'],
                    'RES.F.project_id' => ['Immobile', 'Property', 'Objekt', 'Bien'],
                    'PAGE_TITLE.PREVENTIVI' => ['Proposte d’acquisto', 'Purchase offers', 'Kaufangebote', 'Offres d’achat'],
                    'BREADCRUMB.PREVENTIVI' => ['Proposte d’acquisto', 'Purchase offers', 'Kaufangebote', 'Offres d’achat'],
                    'FS_WORK_ORDERS.TITLE' => ['Interventi sugli immobili', 'Property works', 'Arbeiten an Objekten', 'Interventions sur les biens'],
                    'NAV.FS_WORK_ORDERS' => ['Interventi sugli immobili', 'Property works', 'Arbeiten an Objekten', 'Interventions sur les biens'],
                ],
            ],
            'CONSTRUCTION_110' => [
                'auto_apply' => false,
                'texts' => [
                    'SALES.COL_CLIENT' => ['Committente', 'Principal', 'Bauherr', 'Maître d’ouvrage'],
                    'RES.F.customer_name' => ['Committente', 'Principal', 'Bauherr', 'Maître d’ouvrage'],
                    'PAGE_TITLE.PROGETTI' => ['Cantieri', 'Sites', 'Baustellen', 'Chantiers'],
                    'PRJ.LBL_PROJECT' => ['Cantiere', 'Site', 'Baustelle', 'Chantier'],
                    'RES.F.project_id' => ['Cantiere', 'Site', 'Baustelle', 'Chantier'],
                    'PAGE_TITLE.PREVENTIVI' => ['Offerte di lavori', 'Works tenders', 'Werkofferten', 'Offres de travaux'],
                    'BREADCRUMB.PREVENTIVI' => ['Offerte di lavori', 'Works tenders', 'Werkofferten', 'Offres de travaux'],
                    'FS_WORK_ORDERS.TITLE' => ['Ordini di lavoro di cantiere', 'Site work orders', 'Baustellenaufträge', 'Ordres de travail de chantier'],
                    'NAV.FS_WORK_ORDERS' => ['Ordini di lavoro di cantiere', 'Site work orders', 'Baustellenaufträge', 'Ordres de travail de chantier'],
                ],
            ],
        ];
    }
}
