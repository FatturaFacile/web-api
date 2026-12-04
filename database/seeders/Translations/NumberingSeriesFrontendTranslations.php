<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the numbering series page (sezionali): one series per document type and fiscal year with prefix, width and
 * next number, frozen once numbers have been issued so the numbering stays progressive without gaps.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal acronyms (DDT, SDI) stay untranslated.
 */
final class NumberingSeriesFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'NAV.NUMBERING_SERIES' => ['Sezionali e numerazione', 'Numbering series', 'Nummernkreise', 'Séries de numérotation'],
            'PAGE_TITLE.NUMBERING_SERIES' => ['Sezionali e numerazione dei documenti', 'Document numbering series', 'Nummernkreise der Dokumente', 'Séries de numérotation des documents'],
            'BREADCRUMB.NUMBERING_SERIES' => ['Sezionali', 'Numbering series', 'Nummernkreise', 'Séries'],

            'NUMBERING.TITLE' => ['Sezionali e numerazione', 'Numbering series', 'Nummernkreise', 'Séries de numérotation'],
            'NUMBERING.SUBTITLE' => ['Un sezionale per tipo di documento e anno fiscale: prefisso, larghezza del numero e prossimo numero.', 'One series per document type and fiscal year: prefix, width of the number and next number.', 'Ein Nummernkreis pro Dokumenttyp und Geschäftsjahr: Präfix, Breite der Nummer und nächste Nummer.', 'Une série par type de document et exercice : préfixe, largeur du numéro et prochain numéro.'],
            'NUMBERING.RULE_NOTE' => ['La numerazione deve restare progressiva e senza buchi: un sezionale che ha già emesso numeri non può cambiare prefisso né prossimo numero, e la larghezza può solo aumentare.', 'Numbering must stay progressive and gapless: a series that has issued numbers cannot change its prefix or next number, and its width can only grow.', 'Die Nummerierung muss fortlaufend und lückenlos bleiben: Ein Nummernkreis mit vergebenen Nummern kann Präfix und nächste Nummer nicht ändern, und die Breite kann nur wachsen.', 'La numérotation doit rester progressive et sans trou : une série qui a déjà attribué des numéros ne peut changer ni son préfixe ni son prochain numéro, et sa largeur ne peut qu’augmenter.'],
            'NUMBERING.NEW' => ['Nuovo sezionale', 'New series', 'Neuer Nummernkreis', 'Nouvelle série'],
            'NUMBERING.EDIT' => ['Modifica sezionale', 'Edit series', 'Nummernkreis bearbeiten', 'Modifier la série'],
            'NUMBERING.EMPTY' => ['Nessun sezionale. Si apre da solo al primo documento oppure puoi crearlo qui con il prefisso che preferisci.', 'No series yet. One opens by itself with the first document, or you can create it here with the prefix you prefer.', 'Noch keine Nummernkreise. Er wird mit dem ersten Dokument automatisch eröffnet, oder Sie legen ihn hier mit dem gewünschten Präfix an.', 'Aucune série. Elle s’ouvre toute seule avec le premier document, ou vous pouvez la créer ici avec le préfixe de votre choix.'],
            'NUMBERING.LOAD_ERROR' => ['Impossibile caricare i sezionali.', 'Could not load the numbering series.', 'Die Nummernkreise konnten nicht geladen werden.', 'Impossible de charger les séries de numérotation.'],

            'NUMBERING.COL_TYPE' => ['Tipo di documento', 'Document type', 'Dokumenttyp', 'Type de document'],
            'NUMBERING.COL_YEAR' => ['Anno fiscale', 'Fiscal year', 'Geschäftsjahr', 'Exercice'],
            'NUMBERING.COL_PREFIX' => ['Prefisso', 'Prefix', 'Präfix', 'Préfixe'],
            'NUMBERING.COL_PADDING' => ['Cifre', 'Digits', 'Stellen', 'Chiffres'],
            'NUMBERING.COL_LAST' => ['Ultimo emesso', 'Last issued', 'Zuletzt vergeben', 'Dernier attribué'],
            'NUMBERING.COL_NEXT' => ['Prossimo documento', 'Next document', 'Nächstes Dokument', 'Prochain document'],
            'NUMBERING.COL_STATE' => ['Stato', 'State', 'Zustand', 'État'],
            'NUMBERING.COL_ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'NUMBERING.IN_USE' => ['In uso', 'In use', 'In Verwendung', 'Utilisée'],
            'NUMBERING.UNUSED' => ['Non usato', 'Unused', 'Unbenutzt', 'Inutilisée'],
            'NUMBERING.FILTER_TYPE' => ['Filtra per tipo', 'Filter by type', 'Nach Typ filtern', 'Filtrer par type'],
            'NUMBERING.FILTER_YEAR' => ['Anno fiscale', 'Fiscal year', 'Geschäftsjahr', 'Exercice'],

            'NUMBERING.FIELD_TYPE' => ['Tipo di documento', 'Document type', 'Dokumenttyp', 'Type de document'],
            'NUMBERING.FIELD_YEAR' => ['Anno fiscale', 'Fiscal year', 'Geschäftsjahr', 'Exercice'],
            'NUMBERING.FIELD_PREFIX' => ['Prefisso', 'Prefix', 'Präfix', 'Préfixe'],
            'NUMBERING.FIELD_PREFIX_HINT' => ['Lettere, cifre e - / _ . (massimo 20). Il numero finale è prefisso, anno e progressivo, ad esempio FT/A-2027-0001.', 'Letters, digits and - / _ . (up to 20). The final number is prefix, year and sequence, for example FT/A-2027-0001.', 'Buchstaben, Ziffern und - / _ . (höchstens 20). Die Nummer besteht aus Präfix, Jahr und Laufnummer, zum Beispiel FT/A-2027-0001.', 'Lettres, chiffres et - / _ . (20 au maximum). Le numéro final est le préfixe, l’année et le numéro d’ordre, par exemple FT/A-2027-0001.'],
            'NUMBERING.FIELD_PADDING' => ['Cifre del progressivo', 'Digits of the sequence', 'Stellen der Laufnummer', 'Chiffres du numéro d’ordre'],
            'NUMBERING.FIELD_NEXT' => ['Prossimo numero', 'Next number', 'Nächste Nummer', 'Prochain numéro'],
            'NUMBERING.PREVIEW' => ['Anteprima', 'Preview', 'Vorschau', 'Aperçu'],
            'NUMBERING.FROZEN_HINT' => ['Questo sezionale ha già emesso numeri: prefisso e prossimo numero sono bloccati.', 'This series has already issued numbers: prefix and next number are locked.', 'Dieser Nummernkreis hat bereits Nummern vergeben: Präfix und nächste Nummer sind gesperrt.', 'Cette série a déjà attribué des numéros : le préfixe et le prochain numéro sont verrouillés.'],

            'NUMBERING.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'NUMBERING.CREATE' => ['Crea sezionale', 'Create series', 'Nummernkreis erstellen', 'Créer la série'],
            'NUMBERING.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'NUMBERING.EDIT_BTN' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'NUMBERING.CREATED' => ['Sezionale aperto', 'Series opened', 'Nummernkreis eröffnet', 'Série ouverte'],
            'NUMBERING.SAVED' => ['Sezionale aggiornato', 'Series updated', 'Nummernkreis aktualisiert', 'Série mise à jour'],

            'NUMBERING.TYPE.INVOICE' => ['Fattura di vendita', 'Sales invoice', 'Verkaufsrechnung', 'Facture de vente'],
            'NUMBERING.TYPE.CREDIT_NOTE' => ['Nota di credito', 'Credit note', 'Gutschrift', 'Note de crédit'],
            'NUMBERING.TYPE.SELF_INVOICE' => ['Autofattura', 'Self-invoice', 'Eigenrechnung', 'Autofacture'],
            'NUMBERING.TYPE.PROFORMA' => ['Proforma', 'Proforma', 'Proforma', 'Proforma'],
            'NUMBERING.TYPE.QUOTE' => ['Preventivo', 'Quote', 'Offerte', 'Devis'],
            'NUMBERING.TYPE.SALES_ORDER' => ['Ordine cliente', 'Sales order', 'Kundenauftrag', 'Commande client'],
            'NUMBERING.TYPE.DELIVERY_NOTE' => ['DDT di vendita', 'Delivery note', 'Lieferschein', 'Bon de livraison'],
            'NUMBERING.TYPE.SALES_RETURN' => ['Reso cliente', 'Sales return', 'Kundenretoure', 'Retour client'],
            'NUMBERING.TYPE.DDT_TRANSFER' => ['DDT di trasferimento', 'Transfer delivery note', 'Umlagerungslieferschein', 'Bon de transfert'],
            'NUMBERING.TYPE.DDT_SUBCONTRACT' => ['DDT di lavorazione esterna', 'Subcontracting delivery note', 'Lohnfertigungslieferschein', 'Bon de sous-traitance'],
            'NUMBERING.TYPE.DDT_CONSIGNMENT' => ['DDT di conto deposito', 'Consignment delivery note', 'Konsignationslieferschein', 'Bon de dépôt-vente'],
            'NUMBERING.TYPE.DROPSHIP_DDT' => ['DDT di triangolazione', 'Drop-ship delivery note', 'Streckengeschäft-Lieferschein', 'Bon de livraison directe'],
            'NUMBERING.TYPE.STOCK_TRANSFER' => ['Trasferimento di magazzino', 'Stock transfer', 'Lagerumbuchung', 'Transfert de stock'],
            'NUMBERING.TYPE.WORK_ORDER' => ['Ordine di lavoro', 'Work order', 'Arbeitsauftrag', 'Ordre de travail'],
            'NUMBERING.TYPE.WORKSHOP_ESTIMATE' => ['Preventivo officina', 'Workshop estimate', 'Werkstattkostenvoranschlag', 'Devis atelier'],
            'NUMBERING.TYPE.WORKSHOP_WARRANTY_CLAIM' => ['Richiesta di garanzia officina', 'Workshop warranty claim', 'Werkstatt-Garantieanspruch', 'Demande de garantie atelier'],
            'NUMBERING.TYPE.POS_RECEIPT' => ['Scontrino di cassa', 'POS receipt', 'Kassenbeleg', 'Ticket de caisse'],
            'NUMBERING.TYPE.PURCHASE_ORDER' => ['Ordine di acquisto', 'Purchase order', 'Bestellung', 'Commande d’achat'],
            'NUMBERING.TYPE.GOODS_RECEIPT' => ['Entrata merci', 'Goods receipt', 'Wareneingang', 'Réception de marchandises'],
            'NUMBERING.TYPE.PURCHASE_REQUISITION' => ['Richiesta di acquisto', 'Purchase requisition', 'Bestellanforderung', 'Demande d’achat'],
            'NUMBERING.TYPE.PURCHASE_RETURN' => ['Reso a fornitore', 'Purchase return', 'Lieferantenretoure', 'Retour fournisseur'],
            'NUMBERING.TYPE.RFQ' => ['Richiesta di offerta', 'Request for quotation', 'Offertanfrage', 'Demande de devis'],
            'NUMBERING.TYPE.LANDED_COST' => ['Costi accessori d’acquisto', 'Landed cost', 'Bezugskosten', 'Frais d’approche'],
            'NUMBERING.TYPE.SERVICE_REPORT' => ['Rapporto di intervento', 'Service report', 'Servicebericht', 'Rapport d’intervention'],
            'NUMBERING.TYPE.APPOINTMENT' => ['Appuntamento', 'Appointment', 'Termin', 'Rendez-vous'],
            'NUMBERING.TYPE.EXPENSE' => ['Nota spese', 'Expense', 'Spesenabrechnung', 'Note de frais'],
            'NUMBERING.TYPE.INVENTORY_COUNT' => ['Inventario', 'Inventory count', 'Inventur', 'Inventaire'],
            'NUMBERING.TYPE.INVENTORY_ADJUSTMENT' => ['Rettifica di magazzino', 'Inventory adjustment', 'Bestandskorrektur', 'Ajustement de stock'],
            'NUMBERING.TYPE.PICK_LIST' => ['Lista di prelievo', 'Pick list', 'Pickliste', 'Liste de prélèvement'],
            'NUMBERING.TYPE.PICK_WAVE' => ['Ondata di prelievo', 'Pick wave', 'Pickwelle', 'Vague de prélèvement'],
            'NUMBERING.TYPE.TRANSFER_ORDER' => ['Ordine di trasferimento', 'Transfer order', 'Umlagerungsauftrag', 'Ordre de transfert'],
            'NUMBERING.TYPE.DOWN_PAYMENT_CHAIN' => ['Catena di acconti', 'Down payment chain', 'Anzahlungskette', 'Chaîne d’acomptes'],
            'NUMBERING.TYPE.DEPOSIT_RECEIPT' => ['Ricevuta di acconto', 'Deposit receipt', 'Anzahlungsquittung', 'Reçu d’acompte'],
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
