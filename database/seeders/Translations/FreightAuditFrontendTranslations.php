<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the freight audit and rating gap-fill of the transportation module (Mod 237): weight columns of the audit lines, the weight finding,
 * typed tariff surcharges, rating zones with postcode prefixes, and the carrier weight settings. Each entry is [it, en, de, fr]; the Italian text serves
 * it-CH and it-IT, the German text de-CH and the French text fr-CH. Legal acronyms (ADR) stay untranslated.
 */
final class FreightAuditFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'NAV.TMS_AUDIT_INVOICE' => ['Righe di audit', 'Audit lines', 'Prüfzeilen', 'Lignes d\'audit'],
            'PAGE_TITLE.TMS_AUDIT_INVOICE' => ['Fattura vettore: righe di audit', 'Carrier invoice: audit lines', 'Frachtrechnung: Prüfzeilen', 'Facture transporteur : lignes d\'audit'],
            'TMS.OPEN_AUDIT_LINES' => ['Righe di audit', 'Audit lines', 'Prüfzeilen', 'Lignes d\'audit'],
            'TMS.AUDIT_LINES' => ['Righe fattura con peso fatturato e peso tassabile', 'Invoice lines with billed and chargeable weight', 'Rechnungszeilen mit berechnetem und frachtpflichtigem Gewicht', 'Lignes de facture avec poids facturé et poids taxable'],
            'TMS.AUDIT_ORDER' => ['Ordine di trasporto', 'Transport order', 'Transportauftrag', 'Ordre de transport'],
            'TMS.TAB_SURCHARGES' => ['Supplementi', 'Surcharges', 'Zuschläge', 'Suppléments'],
            'TMS.TAB_ZONES' => ['Zone', 'Zones', 'Zonen', 'Zones'],
            'TMS.TAB_ZONE_PREFIXES' => ['Prefissi postali', 'Postcode prefixes', 'Postleitzahl-Präfixe', 'Préfixes postaux'],
            'TMS.ACTION_NEW_SURCHARGE' => ['Nuovo supplemento', 'New surcharge', 'Neuer Zuschlag', 'Nouveau supplément'],
            'TMS.ACTION_NEW_ZONE' => ['Nuova zona', 'New zone', 'Neue Zone', 'Nouvelle zone'],
            'TMS.ACTION_NEW_ZONE_PREFIX' => ['Nuovo prefisso', 'New prefix', 'Neues Präfix', 'Nouveau préfixe'],
            'RES.F.volumetric_kg_per_cbm' => ['Peso volumetrico (kg/m³)', 'Volumetric weight (kg/m³)', 'Volumengewicht (kg/m³)', 'Poids volumétrique (kg/m³)'],
            'RES.F.ldm_weight_kg' => ['Peso per metro di carico (kg)', 'Weight per loading meter (kg)', 'Gewicht pro Lademeter (kg)', 'Poids par mètre de plancher (kg)'],
            'RES.F.weight_tolerance_percent' => ['Tolleranza peso %', 'Weight tolerance %', 'Gewichtstoleranz %', 'Tolérance de poids %'],
            'RES.F.surcharge_type' => ['Tipo di supplemento', 'Surcharge type', 'Zuschlagsart', 'Type de supplément'],
            'RES.F.calc_mode' => ['Calcolo', 'Calculation', 'Berechnung', 'Calcul'],
            'RES.F.postcode_prefix' => ['Prefisso CAP', 'Postcode prefix', 'PLZ-Präfix', 'Préfixe postal'],
            'RES.F.zone_id' => ['Zona', 'Zone', 'Zone', 'Zone'],
            'RES.F.is_global' => ['Riferimento globale', 'Global reference', 'Globale Referenz', 'Référence globale'],
            'RES.F.loading_meters' => ['Metri di carico', 'Loading meters', 'Lademeter', 'Mètres de plancher'],
            'RES.F.origin_postcode' => ['CAP di origine', 'Origin postcode', 'Herkunfts-PLZ', 'Code postal d\'origine'],
            'RES.F.destination_postcode' => ['CAP di destinazione', 'Destination postcode', 'Ziel-PLZ', 'Code postal de destination'],
            'RES.F.surcharge_types' => ['Supplementi richiesti', 'Requested surcharges', 'Angeforderte Zuschläge', 'Suppléments demandés'],
            'RES.F.surcharges' => ['Supplementi richiesti', 'Requested surcharges', 'Angeforderte Zuschläge', 'Suppléments demandés'],
            'RES.F.billed_weight_kg' => ['Peso fatturato (kg)', 'Billed weight (kg)', 'Berechnetes Gewicht (kg)', 'Poids facturé (kg)'],
            'RES.F.expected_weight_kg' => ['Peso atteso (kg)', 'Expected weight (kg)', 'Erwartetes Gewicht (kg)', 'Poids attendu (kg)'],
            'RES.F.chargeable_weight_kg' => ['Peso tassabile (kg)', 'Chargeable weight (kg)', 'Frachtpflichtiges Gewicht (kg)', 'Poids taxable (kg)'],
            'RES.F.weight_variance_kg' => ['Scostamento peso (kg)', 'Weight variance (kg)', 'Gewichtsabweichung (kg)', 'Écart de poids (kg)'],
            'RES.F.weight_finding' => ['Esito peso', 'Weight finding', 'Gewichtsbefund', 'Constat de poids'],
            'RES.F.delivery_note_reference' => ['Riferimento DDT', 'Delivery note reference', 'Lieferscheinreferenz', 'Référence du bon de livraison'],
            'RES.V.weight_discrepancy' => ['Peso difforme', 'Weight discrepancy', 'Gewichtsabweichung', 'Écart de poids'],
            'RES.V.overweight' => ['Peso fatturato in eccesso', 'Billed overweight', 'Übergewicht berechnet', 'Surpoids facturé'],
            'RES.V.underweight' => ['Peso fatturato in difetto', 'Billed underweight', 'Untergewicht berechnet', 'Sous-poids facturé'],
            'RES.V.adr' => ['ADR', 'ADR', 'ADR', 'ADR'],
            'RES.V.tail_lift' => ['Sponda idraulica', 'Tail lift', 'Hebebühne', 'Hayon élévateur'],
            'RES.V.island' => ['Isole', 'Island', 'Insel', 'Île'],
            'RES.V.toll' => ['Pedaggio', 'Toll', 'Maut', 'Péage'],
            'RES.V.fuel' => ['Carburante', 'Fuel', 'Treibstoff', 'Carburant'],
            'RES.V.percent' => ['Percentuale', 'Percent', 'Prozent', 'Pourcentage'],
        ];
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'en' => 1,
            'de' => 2,
            'fr' => 3,
            default => throw new InvalidArgumentException("Unsupported locale [{$locale}]."),
        };

        $resolved = [];

        foreach (self::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        return $resolved;
    }
}
