<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the SRM gap-fill: the VAT scheme of a dropshipment (Mod 046: scheme, flags, invoice annotations, override) and the
 * Non-Conformity Report raised from a goods receipt line (Mod 047). Each entry is [it, en, de, fr]; the Italian text serves it-CH and
 * it-IT, the German text de-CH and the French text fr-CH. Legal references (DL 331/93, DPR 633/72, MWSTG, Directive 2006/112/EC) and
 * Intrastat are kept as they are. Placeholders are written {name}.
 */
final class SrmDropshipVatAndNcrFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(self::dropshipVat(), self::dropshipSchemes(), self::dropshipAnnotations(), self::receivingNcr());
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

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dropshipVat(): array
    {
        return [
            'purchases.dropship.vat.title' => ['Regime IVA', 'VAT scheme', 'Mehrwertsteuerregime', 'Régime de TVA'],
            'purchases.dropship.vat.scheme' => ['Regime', 'Scheme', 'Regime', 'Régime'],
            'purchases.dropship.vat.not_resolved' => ['Non determinato', 'Not determined', 'Nicht bestimmt', 'Non déterminé'],
            'purchases.dropship.vat.manual' => ['Impostato manualmente', 'Set manually', 'Manuell festgelegt', 'Défini manuellement'],
            'purchases.dropship.vat.reverse_charge_purchase' => ['Inversione contabile sull’acquisto', 'Reverse charge on the purchase', 'Reverse Charge auf dem Einkauf', 'Autoliquidation sur l’achat'],
            'purchases.dropship.vat.reverse_charge_sale' => ['Cliente debitore dell’imposta', 'Customer liable for the VAT', 'Kunde schuldet die Steuer', 'Client redevable de la TVA'],
            'purchases.dropship.vat.import_vat' => ['IVA all’importazione', 'Import VAT', 'Einfuhrsteuer', 'TVA à l’importation'],
            'purchases.dropship.vat.zero_rated' => ['Vendita non imponibile', 'Zero-rated sale', 'Steuerfreier Verkauf', 'Vente exonérée'],
            'purchases.dropship.vat.intrastat' => ['Intrastat', 'Intrastat', 'Intrastat', 'Intrastat'],
            'purchases.dropship.vat.flows.arrivals' => ['Acquisti (arrivi)', 'Arrivals', 'Eingänge', 'Arrivées'],
            'purchases.dropship.vat.flows.dispatches' => ['Cessioni (spedizioni)', 'Dispatches', 'Versendungen', 'Expéditions'],
            'purchases.dropship.vat.override' => ['Modifica regime IVA', 'Override VAT scheme', 'MwSt-Regime ändern', 'Modifier le régime de TVA'],
            'purchases.dropship.vat.recompute' => ['Ricalcola regime', 'Recompute scheme', 'Regime neu berechnen', 'Recalculer le régime'],
            'purchases.dropship.vat.override_reason' => ['Motivo della modifica', 'Reason for the override', 'Grund der Änderung', 'Motif de la modification'],
            'purchases.dropship.vat.overridden' => ['Regime IVA aggiornato.', 'The VAT scheme was updated.', 'Das MwSt-Regime wurde aktualisiert.', 'Le régime de TVA a été mis à jour.'],
            'purchases.dropship.vat.recomputed' => ['Regime IVA ricalcolato.', 'The VAT scheme was recomputed.', 'Das MwSt-Regime wurde neu berechnet.', 'Le régime de TVA a été recalculé.'],
            'purchases.dropship.vat.foreign_registration' => [
                'Serve una identificazione IVA nel Paese di consegna o del fornitore.',
                'A VAT registration is needed in the delivery or supplier country.',
                'Im Liefer- oder Lieferantenland ist eine MwSt-Registrierung erforderlich.',
                'Un numéro de TVA est nécessaire dans le pays de livraison ou du fournisseur.',
            ],
            'purchases.dropship.vat.buyer_country' => ['Paese dell’acquirente (noi)', 'Buyer country (us)', 'Land des Käufers (wir)', 'Pays de l’acheteur (nous)'],
            'purchases.dropship.vat.supplier_country' => ['Paese del fornitore', 'Supplier country', 'Land des Lieferanten', 'Pays du fournisseur'],
            'purchases.dropship.vat.customer_country' => ['Paese del cliente', 'Customer country', 'Land des Kunden', 'Pays du client'],
            'purchases.dropship.vat.legal_reference' => ['Riferimento normativo', 'Legal reference', 'Rechtsgrundlage', 'Référence légale'],
            'purchases.dropship.vat.annotations' => ['Diciture in fattura', 'Invoice annotations', 'Vermerke auf der Rechnung', 'Mentions sur la facture'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dropshipSchemes(): array
    {
        return [
            'purchases.dropship.vat.schemes.domestic' => ['Operazione interna', 'Domestic', 'Inlandgeschäft', 'Opération nationale'],
            'purchases.dropship.vat.schemes.national_triangulation' => ['Triangolazione nazionale (art. 58 c.1 DL 331/93)', 'National triangulation (art. 58 c.1 DL 331/93)', 'Nationales Dreiecksgeschäft (Art. 58 Abs. 1 DL 331/93)', 'Opération triangulaire nationale (art. 58 al. 1 DL 331/93)'],
            'purchases.dropship.vat.schemes.eu_triangulation' => ['Triangolazione comunitaria (art. 58 c.2 DL 331/93)', 'EU triangulation (art. 58 c.2 DL 331/93)', 'EU-Dreiecksgeschäft (Art. 58 Abs. 2 DL 331/93)', 'Opération triangulaire UE (art. 58 al. 2 DL 331/93)'],
            'purchases.dropship.vat.schemes.intra_eu_acquisition' => ['Acquisto intracomunitario', 'Intra-EU acquisition', 'Innergemeinschaftlicher Erwerb', 'Acquisition intracommunautaire'],
            'purchases.dropship.vat.schemes.intra_eu_supply' => ['Cessione intracomunitaria', 'Intra-EU supply', 'Innergemeinschaftliche Lieferung', 'Livraison intracommunautaire'],
            'purchases.dropship.vat.schemes.foreign_domestic' => ['Cessione interna all’estero (identificazione IVA)', 'Domestic supply abroad (VAT registration)', 'Inlandslieferung im Ausland (MwSt-Registrierung)', 'Livraison nationale à l’étranger (numéro de TVA)'],
            'purchases.dropship.vat.schemes.import' => ['Importazione', 'Import', 'Einfuhr', 'Importation'],
            'purchases.dropship.vat.schemes.export' => ['Esportazione', 'Export', 'Ausfuhr', 'Exportation'],
            'purchases.dropship.vat.schemes.out_of_scope' => ['Fuori campo IVA', 'Outside the scope of VAT', 'Ausserhalb des Steuergebiets', 'Hors du champ de la TVA'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dropshipAnnotations(): array
    {
        $prefix = 'procurement.dropship.vat.annotation.';

        return [
            $prefix.'art_58_c1_dl_331_93' => ['Cessione non imponibile ai sensi dell’art. 58, comma 1, DL 331/93 (operazione triangolare nazionale).', 'Non-taxable supply under art. 58(1) DL 331/93 (national triangular operation).', 'Nicht steuerbare Lieferung gemäss Art. 58 Abs. 1 DL 331/93 (nationales Dreiecksgeschäft).', 'Livraison non imposable selon l’art. 58, al. 1, DL 331/93 (opération triangulaire nationale).'],
            $prefix.'art_41_dl_331_93' => ['Cessione intracomunitaria non imponibile, art. 41 DL 331/93.', 'Non-taxable intra-EU supply, art. 41 DL 331/93.', 'Nicht steuerbare innergemeinschaftliche Lieferung, Art. 41 DL 331/93.', 'Livraison intracommunautaire non imposable, art. 41 DL 331/93.'],
            $prefix.'triangular_art_58_c2_dl_331_93' => ['Operazione triangolare non imponibile, art. 58, comma 2, DL 331/93.', 'Non-taxable triangular operation, art. 58(2) DL 331/93.', 'Nicht steuerbares Dreiecksgeschäft, Art. 58 Abs. 2 DL 331/93.', 'Opération triangulaire non imposable, art. 58, al. 2, DL 331/93.'],
            $prefix.'triangular_art_141_dir' => ['Operazione triangolare semplificata, art. 141 Direttiva 2006/112/CE.', 'Simplified triangular operation, art. 141 Directive 2006/112/EC.', 'Vereinfachtes Dreiecksgeschäft, Art. 141 Richtlinie 2006/112/EG.', 'Opération triangulaire simplifiée, art. 141 Directive 2006/112/CE.'],
            $prefix.'customer_liable_art_141_dir' => ['Debitore dell’imposta: il cessionario (art. 197 Direttiva 2006/112/CE).', 'VAT payable by the customer (art. 197 Directive 2006/112/EC).', 'Steuerschuldner ist der Abnehmer (Art. 197 Richtlinie 2006/112/EG).', 'TVA due par le client (art. 197 Directive 2006/112/CE).'],
            $prefix.'reverse_charge_art_46_dl_331_93' => ['Acquisto intracomunitario con inversione contabile, art. 46 DL 331/93.', 'Intra-EU acquisition with reverse charge, art. 46 DL 331/93.', 'Innergemeinschaftlicher Erwerb mit Reverse Charge, Art. 46 DL 331/93.', 'Acquisition intracommunautaire avec autoliquidation, art. 46 DL 331/93.'],
            $prefix.'reverse_charge_art_196_dir' => ['Inversione contabile, art. 196 Direttiva 2006/112/CE.', 'Reverse charge, art. 196 Directive 2006/112/EC.', 'Reverse Charge, Art. 196 Richtlinie 2006/112/EG.', 'Autoliquidation, art. 196 Directive 2006/112/CE.'],
            $prefix.'intra_eu_supply_art_41_dl_331_93' => ['Cessione intracomunitaria non imponibile, art. 41 DL 331/93.', 'Non-taxable intra-EU supply, art. 41 DL 331/93.', 'Nicht steuerbare innergemeinschaftliche Lieferung, Art. 41 DL 331/93.', 'Livraison intracommunautaire non imposable, art. 41 DL 331/93.'],
            $prefix.'intra_eu_supply_art_138_dir' => ['Cessione intracomunitaria esente, art. 138 Direttiva 2006/112/CE.', 'Exempt intra-EU supply, art. 138 Directive 2006/112/EC.', 'Steuerfreie innergemeinschaftliche Lieferung, Art. 138 Richtlinie 2006/112/EG.', 'Livraison intracommunautaire exonérée, art. 138 Directive 2006/112/CE.'],
            $prefix.'import_art_67_dpr_633_72' => ['Importazione: IVA assolta in dogana, art. 67 DPR 633/72.', 'Import: VAT paid at customs, art. 67 DPR 633/72.', 'Einfuhr: Mehrwertsteuer beim Zoll entrichtet, Art. 67 DPR 633/72.', 'Importation : TVA acquittée en douane, art. 67 DPR 633/72.'],
            $prefix.'import_art_52_mwstg' => ['Einfuhr: Einfuhrsteuer an der Grenze, Art. 52 MWSTG.', 'Import: import tax at the border, art. 52 MWSTG.', 'Einfuhr: Einfuhrsteuer an der Grenze, Art. 52 MWSTG.', 'Importation : impôt sur l’importation à la frontière, art. 52 LTVA.'],
            $prefix.'import_art_201_dir' => ['Importazione: IVA dovuta in dogana, art. 201 Direttiva 2006/112/CE.', 'Import: VAT due at customs, art. 201 Directive 2006/112/EC.', 'Einfuhr: Mehrwertsteuer beim Zoll geschuldet, Art. 201 Richtlinie 2006/112/EG.', 'Importation : TVA due en douane, art. 201 Directive 2006/112/CE.'],
            $prefix.'export_art_8_dpr_633_72' => ['Cessione all’esportazione non imponibile, art. 8 DPR 633/72.', 'Non-taxable export supply, art. 8 DPR 633/72.', 'Nicht steuerbare Ausfuhrlieferung, Art. 8 DPR 633/72.', 'Livraison à l’exportation non imposable, art. 8 DPR 633/72.'],
            $prefix.'export_art_23_mwstg' => ['Von der Steuer befreite Ausfuhrlieferung, Art. 23 MWSTG.', 'Tax-exempt export supply, art. 23 MWSTG.', 'Von der Steuer befreite Ausfuhrlieferung, Art. 23 MWSTG.', 'Livraison à l’exportation exonérée, art. 23 LTVA.'],
            $prefix.'export_art_146_dir' => ['Esportazione esente, art. 146 Direttiva 2006/112/CE.', 'Exempt export, art. 146 Directive 2006/112/EC.', 'Steuerfreie Ausfuhr, Art. 146 Richtlinie 2006/112/EG.', 'Exportation exonérée, art. 146 Directive 2006/112/CE.'],
            $prefix.'out_of_scope_art_7_bis_dpr_633_72' => ['Operazione fuori campo IVA, art. 7-bis DPR 633/72.', 'Operation outside the scope of VAT, art. 7-bis DPR 633/72.', 'Umsatz ausserhalb des Anwendungsbereichs der MwSt, Art. 7-bis DPR 633/72.', 'Opération hors du champ de la TVA, art. 7-bis DPR 633/72.'],
            $prefix.'out_of_scope_art_1_mwstg' => ['Umsatz ausserhalb des Schweizer Steuergebiets, Art. 1 MWSTG.', 'Operation outside the Swiss tax territory, art. 1 MWSTG.', 'Umsatz ausserhalb des Schweizer Steuergebiets, Art. 1 MWSTG.', 'Opération hors du territoire fiscal suisse, art. 1 LTVA.'],
            $prefix.'out_of_scope_territory' => ['Operazione fuori dal territorio IVA.', 'Operation outside the VAT territory.', 'Umsatz ausserhalb des Mehrwertsteuergebiets.', 'Opération hors du territoire de la TVA.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function receivingNcr(): array
    {
        return [
            'GR.ACTION.RAISE_NCR' => ['Apri non conformità', 'Raise NCR', 'NCR eröffnen', 'Ouvrir une NCR'],
            'GR.NCR_MODAL.TITLE' => ['Rapporto di non conformità fornitore', 'Supplier non-conformity report', 'Nichtkonformitätsbericht zum Lieferanten', 'Rapport de non-conformité fournisseur'],
            'GR.NCR_MODAL.RECEIVED' => ['Ricevuto', 'Received', 'Erhalten', 'Reçu'],
            'GR.NCR_MODAL.SEVERITY' => ['Gravità', 'Severity', 'Schweregrad', 'Gravité'],
            'GR.NCR_MODAL.QUANTITY' => ['Quantità interessata', 'Affected quantity', 'Betroffene Menge', 'Quantité concernée'],
            'GR.NCR_MODAL.DESCRIPTION' => ['Descrizione del difetto', 'Defect description', 'Beschreibung des Mangels', 'Description du défaut'],
            'GR.NCR_MODAL.CONFIRM' => ['Apri NCR', 'Raise NCR', 'NCR eröffnen', 'Ouvrir la NCR'],
            'GR.NCR.SEVERITY.minor' => ['Minore', 'Minor', 'Gering', 'Mineure'],
            'GR.NCR.SEVERITY.major' => ['Maggiore', 'Major', 'Erheblich', 'Majeure'],
            'GR.NCR.SEVERITY.critical' => ['Critica', 'Critical', 'Kritisch', 'Critique'],
            'GR.NCR.RAISED' => ['NCR {number}', 'NCR {number}', 'NCR {number}', 'NCR {number}'],
            'GR.MSG.NCR_RAISED' => ['Il rapporto di non conformità è stato aperto.', 'The non-conformity report was raised.', 'Der Nichtkonformitätsbericht wurde eröffnet.', 'Le rapport de non-conformité a été ouvert.'],
            'GR.ERR.ncr_receipt_status' => ['La non conformità si apre solo su un ricevimento in controllo qualità o registrato.', 'An NCR can only be raised on a receipt in quality inspection or posted.', 'Eine NCR kann nur für einen Wareneingang in Qualitätsprüfung oder gebuchten Wareneingang eröffnet werden.', 'Une NCR ne peut être ouverte que sur une réception en contrôle qualité ou comptabilisée.'],
            'GR.ERR.ncr_already_raised' => ['Per questa riga è già stata aperta una non conformità.', 'An NCR was already raised for this line.', 'Für diese Position wurde bereits eine NCR eröffnet.', 'Une NCR a déjà été ouverte pour cette ligne.'],
            'GR.ERR.ncr_quantity_invalid' => ['La quantità interessata deve essere compresa tra 0 e la quantità ricevuta.', 'The affected quantity must be between 0 and the received quantity.', 'Die betroffene Menge muss zwischen 0 und der erhaltenen Menge liegen.', 'La quantité concernée doit être comprise entre 0 et la quantité reçue.'],
        ];
    }
}
