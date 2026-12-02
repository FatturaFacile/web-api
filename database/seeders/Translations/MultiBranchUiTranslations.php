<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * Labels of the Angular screens of the multi-branch module (Mod 185, issue 431) in it / en / de / fr: navigation (NAV.MULTI_BRANCH*), page titles
 * (PAGE_TITLE.MULTI_BRANCH_*), interface texts (BRANCH.UI) and enumeration labels (BRANCH.V). Each entry is [it, en, de, fr]. Legal and technical acronyms
 * (SDI, REA, ZEFIX, BUR, REE, UID, QR-IBAN, LIPE, F24, ATECO, DDT, TD27) stay untranslated. Placeholders are written {name}. These keys are served by the
 * frontend dictionary and, being in the BRANCH group, by the API dictionary too.
 */
final class MultiBranchUiTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::selector(),
            self::screens(),
            self::fields(),
            self::columns(),
            self::actions(),
            self::settlement(),
            self::errors(),
            self::values(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.MULTI_BRANCH' => ['Sedi e filiali', 'Branches and locations', 'Standorte und Filialen', 'Sites et succursales'],
            'NAV.MULTI_BRANCH_BRANCHES' => ['Sedi e unità locali', 'Branches and local units', 'Standorte und lokale Einheiten', 'Sites et unités locales'],
            'NAV.MULTI_BRANCH_SEQUENCES' => ['Numeratori sezionali', 'Sectional sequences', 'Sektionale Nummernkreise', 'Séquences sectionnelles'],
            'NAV.MULTI_BRANCH_PRICE_LISTS' => ['Listini geografici', 'Geographic price lists', 'Geografische Preislisten', 'Listes de prix géographiques'],
            'NAV.MULTI_BRANCH_ART36' => ['Attività separate Art. 36', 'Separate activities Art. 36', 'Getrennte Tätigkeiten Art. 36', 'Activités séparées Art. 36'],
            'NAV.MULTI_BRANCH_ART36_SETTLEMENT' => ['Liquidazione IVA Art. 36', 'VAT settlement Art. 36', 'MWST-Abrechnung Art. 36', 'Liquidation TVA Art. 36'],
            'NAV.MULTI_BRANCH_PNL' => ['Conto economico per filiale', 'Profit and loss by branch', 'Erfolgsrechnung pro Filiale', 'Compte de résultat par succursale'],
            'PAGE_TITLE.MULTI_BRANCH_BRANCHES' => ['Sedi, filiali e unità locali', 'Branches, offices and local units', 'Standorte, Filialen und lokale Einheiten', 'Sites, succursales et unités locales'],
            'PAGE_TITLE.MULTI_BRANCH_SEQUENCES' => ['Numeratori sezionali per sede', 'Sectional sequences per branch', 'Sektionale Nummernkreise pro Standort', 'Séquences sectionnelles par site'],
            'PAGE_TITLE.MULTI_BRANCH_PRICE_LISTS' => ['Listini geografici e regionali', 'Geographic and regional price lists', 'Geografische und regionale Preislisten', 'Listes de prix géographiques et régionales'],
            'PAGE_TITLE.MULTI_BRANCH_ART36' => ['Attività IVA separate (art. 36 DPR 633/72)', 'Separate VAT activities (Art. 36 DPR 633/72)', 'Getrennte MWST-Tätigkeiten (Art. 36 DPR 633/72)', 'Activités TVA séparées (art. 36 DPR 633/72)'],
            'PAGE_TITLE.MULTI_BRANCH_ART36_SETTLEMENT' => ['Liquidazione periodica e consolidamento IVA art. 36', 'Periodic settlement and consolidation of the Art. 36 VAT', 'Periodische Abrechnung und Konsolidierung der MWST Art. 36', 'Liquidation périodique et consolidation de la TVA art. 36'],
            'PAGE_TITLE.MULTI_BRANCH_PNL' => ['Conto economico per filiale / unità locale', 'Profit and loss by branch / local unit', 'Erfolgsrechnung pro Filiale / lokale Einheit', 'Compte de résultat par succursale / unité locale'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function selector(): array
    {
        return [
            'BRANCH.UI.active_branch' => ['Sede attiva', 'Active branch', 'Aktiver Standort', 'Site actif'],
            'BRANCH.UI.all_branches' => ['Tutte le sedi (consolidato)', 'All branches (consolidated)', 'Alle Standorte (konsolidiert)', 'Tous les sites (consolidé)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function screens(): array
    {
        return [
            'BRANCH.UI.branches_hint' => ['Sede legale, succursali registrate (ZEFIX / REA), punti vendita e magazzini con dati di registro, intestazione e conti propri.', 'Head office, registered branches (ZEFIX / REA), shops and warehouses with their own registry data, letterhead and accounts.', 'Hauptsitz, eingetragene Zweigniederlassungen (ZEFIX / REA), Verkaufsstellen und Lager mit eigenen Registerdaten, Briefkopf und Konten.', 'Siège, succursales inscrites (ZEFIX / REA), points de vente et entrepôts avec données de registre, en-tête et comptes propres.'],
            'BRANCH.UI.sequences_hint' => ['Una numerazione per sede, tipo di documento e anno fiscale; la data di un documento non può precedere l’ultimo emesso.', 'One numbering per branch, document type and fiscal year; the date of a document cannot precede the last one issued.', 'Eine Nummerierung pro Standort, Dokumenttyp und Geschäftsjahr; das Datum eines Dokuments darf nicht vor dem letzten ausgestellten liegen.', 'Une numérotation par site, type de document et exercice; la date d’un document ne peut précéder celle du dernier émis.'],
            'BRANCH.UI.price_lists_hint' => ['Listini per cantone, regione o sede emittente: ricarico o sconto sul listino base, prezzi specifici per articolo e supplemento trasporto.', 'Price lists per canton, region or emitting branch: markup or discount on the base list, specific item prices and transport surcharge.', 'Preislisten pro Kanton, Region oder ausstellenden Standort: Auf- oder Abschlag auf die Basisliste, spezifische Artikelpreise und Transportzuschlag.', 'Listes de prix par canton, région ou site émetteur: majoration ou remise sur la liste de base, prix spécifiques par article et supplément de transport.'],
            'BRANCH.UI.art36_hint' => ['Attività separate ai fini IVA (art. 36 DPR 633/72) con codice ATECO e pro-rata, e fatture interne di passaggio tra le attività.', 'Separate VAT activities (Art. 36 DPR 633/72) with ATECO code and pro-rata, and internal transfer invoices between the activities.', 'Getrennte MWST-Tätigkeiten (Art. 36 DPR 633/72) mit ATECO-Code und Pro-rata sowie interne Übertragungsrechnungen zwischen den Tätigkeiten.', 'Activités séparées en matière de TVA (art. 36 DPR 633/72) avec code ATECO et pro rata, et factures internes de transfert entre les activités.'],
            'BRANCH.UI.art36_not_applicable' => ['Le attività separate dell’art. 36 DPR 633/72 riguardano solo le società italiane.', 'The separate activities of Art. 36 DPR 633/72 apply to Italian companies only.', 'Die getrennten Tätigkeiten nach Art. 36 DPR 633/72 gelten nur für italienische Gesellschaften.', 'Les activités séparées de l’art. 36 DPR 633/72 ne concernent que les sociétés italiennes.'],
            'BRANCH.UI.settlement_hint' => ['Ogni attività liquida l’IVA sui propri registri; i saldi sono sommati nel quadro VP della LIPE e nel versamento F24.', 'Every activity settles the VAT on its own registers; the balances are summed in the LIPE Quadro VP and the F24 payment.', 'Jede Tätigkeit rechnet die MWST über ihre eigenen Register ab; die Salden werden im LIPE-Quadro VP und in der F24-Zahlung summiert.', 'Chaque activité liquide la TVA sur ses propres registres; les soldes sont additionnés dans le cadre VP de la LIPE et dans le paiement F24.'],
            'BRANCH.UI.pnl_hint' => ['Ricavi, costi diretti e margini di ogni sede a confronto, con il totale consolidato.', 'Revenues, direct costs and margins of every branch side by side, with the consolidated total.', 'Erträge, direkte Kosten und Margen jedes Standorts im Vergleich, mit der konsolidierten Summe.', 'Produits, coûts directs et marges de chaque site côte à côte, avec le total consolidé.'],
            'BRANCH.UI.simulator' => ['Simulatore di prezzo', 'Price simulator', 'Preissimulator', 'Simulateur de prix'],
            'BRANCH.UI.simulator_hint' => ['Indica prodotto, quantità, destinazione e sede emittente per vedere quale listino si applica e il prezzo finale.', 'Enter product, quantity, destination and emitting branch to see which list applies and the final price.', 'Produkt, Menge, Ziel und ausstellenden Standort angeben, um die anwendbare Liste und den Endpreis zu sehen.', 'Indiquez produit, quantité, destination et site émetteur pour voir la liste applicable et le prix final.'],
            'BRANCH.UI.activities' => ['Attività separate', 'Separate activities', 'Getrennte Tätigkeiten', 'Activités séparées'],
            'BRANCH.UI.transfers' => ['Fatture interne di passaggio (art. 36 co. 5)', 'Internal transfer invoices (Art. 36 para. 5)', 'Interne Übertragungsrechnungen (Art. 36 Abs. 5)', 'Factures internes de transfert (art. 36 al. 5)'],
            'BRANCH.UI.activity_ledgers' => ['Registri per attività', 'Ledger of every activity', 'Register pro Tätigkeit', 'Registres par activité'],
            'BRANCH.UI.lipe_vp' => ['LIPE - Quadro VP consolidato', 'LIPE - consolidated Quadro VP', 'LIPE - konsolidiertes Quadro VP', 'LIPE - cadre VP consolidé'],
            'BRANCH.UI.f24_payload' => ['Versamento F24', 'F24 payment', 'F24-Zahlung', 'Paiement F24'],
            'BRANCH.UI.breakdown' => ['Confronto grafico', 'Visual comparison', 'Grafischer Vergleich', 'Comparaison graphique'],
            'BRANCH.UI.consolidated' => ['Totale consolidato', 'Consolidated total', 'Konsolidierte Summe', 'Total consolidé'],
            'BRANCH.UI.unassigned' => ['Senza sede', 'No branch', 'Ohne Standort', 'Sans site'],
            'BRANCH.UI.weight_tiers' => ['Scaglioni di peso', 'Weight tiers', 'Gewichtsstufen', 'Tranches de poids'],
            'BRANCH.UI.letterhead' => ['Intestazione', 'Letterhead', 'Briefkopf', 'En-tête'],
            'BRANCH.UI.preview' => ['Anteprima numeri', 'Number preview', 'Nummernvorschau', 'Aperçu des numéros'],
            'BRANCH.UI.preview_empty' => ['Indica sede e schema per vedere i primi numeri.', 'Enter branch and pattern to see the first numbers.', 'Standort und Muster angeben, um die ersten Nummern zu sehen.', 'Indiquez site et modèle pour voir les premiers numéros.'],
            'BRANCH.UI.markup_example' => ['Esempio su un prezzo base di 100', 'Example on a base price of 100', 'Beispiel bei einem Basispreis von 100', 'Exemple sur un prix de base de 100'],
            'BRANCH.UI.load_error' => ['Impossibile caricare i dati.', 'The data could not be loaded.', 'Die Daten konnten nicht geladen werden.', 'Impossible de charger les données.'],
            'BRANCH.UI.saved' => ['Salvataggio eseguito.', 'Saved.', 'Gespeichert.', 'Enregistré.'],
            'BRANCH.UI.deleted' => ['Elemento eliminato.', 'Item deleted.', 'Element gelöscht.', 'Élément supprimé.'],
            'BRANCH.UI.delete_failed' => ['Eliminazione non riuscita.', 'The deletion failed.', 'Das Löschen ist fehlgeschlagen.', 'La suppression a échoué.'],
            'BRANCH.UI.allocated' => ['Numero assegnato', 'Number allocated', 'Zugewiesene Nummer', 'Numéro attribué'],
            'BRANCH.UI.transfer_issued' => ['Fattura interna emessa', 'Internal invoice issued', 'Interne Rechnung ausgestellt', 'Facture interne émise'],
            'BRANCH.UI.confirm_delete_branch' => ['Eliminare questa sede?', 'Delete this branch?', 'Diesen Standort löschen?', 'Supprimer ce site?'],
            'BRANCH.UI.confirm_delete_sequence' => ['Eliminare questo numeratore?', 'Delete this sequence?', 'Diesen Nummernkreis löschen?', 'Supprimer cette séquence?'],
            'BRANCH.UI.confirm_delete_price_list' => ['Eliminare questo listino?', 'Delete this price list?', 'Diese Preisliste löschen?', 'Supprimer cette liste de prix?'],
            'BRANCH.UI.confirm_delete_activity' => ['Eliminare questa attività?', 'Delete this activity?', 'Diese Tätigkeit löschen?', 'Supprimer cette activité?'],
            'BRANCH.UI.no_branches' => ['Nessuna sede configurata.', 'No branch configured.', 'Kein Standort konfiguriert.', 'Aucun site configuré.'],
            'BRANCH.UI.no_sequences' => ['Nessun numeratore configurato.', 'No sequence configured.', 'Kein Nummernkreis konfiguriert.', 'Aucune séquence configurée.'],
            'BRANCH.UI.no_price_lists' => ['Nessun listino geografico.', 'No geographic price list.', 'Keine geografische Preisliste.', 'Aucune liste de prix géographique.'],
            'BRANCH.UI.no_activities' => ['Nessuna attività separata.', 'No separate activity.', 'Keine getrennte Tätigkeit.', 'Aucune activité séparée.'],
            'BRANCH.UI.no_transfers' => ['Nessuna fattura interna emessa.', 'No internal invoice issued.', 'Keine interne Rechnung ausgestellt.', 'Aucune facture interne émise.'],
            'BRANCH.UI.no_overrides' => ['Nessun prezzo specifico: si applica il listino base con il ricarico.', 'No specific price: the base list with the markup applies.', 'Kein spezifischer Preis: es gilt die Basisliste mit dem Aufschlag.', 'Aucun prix spécifique: la liste de base avec la majoration s’applique.'],
            'BRANCH.UI.headquarters' => ['Sede legale', 'Head office', 'Hauptsitz', 'Siège'],
            'BRANCH.UI.main_activity' => ['Principale', 'Main', 'Haupt', 'Principale'],
            'BRANCH.UI.active' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'BRANCH.UI.inactive' => ['Non attiva', 'Inactive', 'Inaktiv', 'Inactive'],
            'BRANCH.UI.lock_on' => ['Blocco attivo', 'Lock on', 'Sperre aktiv', 'Verrou actif'],
            'BRANCH.UI.lock_off' => ['Senza blocco', 'No lock', 'Ohne Sperre', 'Sans verrou'],
            'BRANCH.UI.section_general' => ['Dati generali', 'General', 'Allgemein', 'Général'],
            'BRANCH.UI.section_ch' => ['Registro svizzero (BUR / REE, ZEFIX)', 'Swiss registry (BUR / REE, ZEFIX)', 'Schweizer Register (BUR / REE, ZEFIX)', 'Registre suisse (BUR / REE, ZEFIX)'],
            'BRANCH.UI.section_it' => ['Registro italiano (REA, art. 36)', 'Italian registry (REA, Art. 36)', 'Italienisches Register (REA, Art. 36)', 'Registre italien (REA, art. 36)'],
            'BRANCH.UI.section_address' => ['Indirizzo', 'Address', 'Adresse', 'Adresse'],
            'BRANCH.UI.section_operations' => ['Operatività', 'Operations', 'Betrieb', 'Exploitation'],
            'BRANCH.UI.section_letterhead' => ['Intestazione dei documenti', 'Document letterhead', 'Briefkopf der Dokumente', 'En-tête des documents'],
            'BRANCH.UI.section_zones' => ['Zone di applicazione', 'Zones of application', 'Geltungsbereiche', 'Zones d’application'],
            'BRANCH.UI.section_pricing' => ['Prezzi e trasporto', 'Pricing and transport', 'Preise und Transport', 'Prix et transport'],
            'BRANCH.UI.section_overrides' => ['Prezzi specifici per articolo', 'Item specific prices', 'Artikelspezifische Preise', 'Prix spécifiques par article'],
            'BRANCH.UI.hint_ch' => ['Per le succursali registrate servono il numero BUR / REE e l’UID ZEFIX della succursale.', 'Registered branches need the BUR / REE number and the ZEFIX UID of the branch.', 'Eingetragene Zweigniederlassungen benötigen die BUR- / REE-Nummer und die ZEFIX-UID.', 'Les succursales inscrites exigent le numéro BUR / REE et l’UID ZEFIX de la succursale.'],
            'BRANCH.UI.hint_it' => ['Per le unità locali registrate servono la provincia dell’ufficio REA e il numero di unità locale.', 'Registered local units need the REA office province and the local unit number.', 'Eingetragene lokale Einheiten benötigen die Provinz des REA-Amts und die Nummer der lokalen Einheit.', 'Les unités locales inscrites exigent la province du bureau REA et le numéro d’unité locale.'],
            'BRANCH.UI.hint_letterhead' => ['Se vuoti, intestazione e piè di pagina sono composti con i dati di registro della sede.', 'When empty, header and footer are composed from the registry data of the branch.', 'Wenn leer, werden Kopf- und Fusszeile aus den Registerdaten des Standorts erzeugt.', 'Si vides, l’en-tête et le pied de page sont composés avec les données de registre du site.'],
            'BRANCH.UI.hint_pattern' => ['Segnaposto: {{Year}}, {{BranchCode}}, {{ActivityCode}}, {{Seq}}. Il numero progressivo è aggiunto in coda.', 'Placeholders: {{Year}}, {{BranchCode}}, {{ActivityCode}}, {{Seq}}. The progressive number is appended.', 'Platzhalter: {{Year}}, {{BranchCode}}, {{ActivityCode}}, {{Seq}}. Die laufende Nummer wird angehängt.', 'Variables: {{Year}}, {{BranchCode}}, {{ActivityCode}}, {{Seq}}. Le numéro progressif est ajouté à la fin.'],
            'BRANCH.UI.hint_strict_lock' => ['Con il blocco attivo un documento non può avere data anteriore all’ultimo emesso nello stesso numeratore.', 'With the lock on, a document cannot be dated before the last one issued in the same sequence.', 'Bei aktiver Sperre darf ein Dokument nicht vor dem letzten Dokument desselben Nummernkreises datiert sein.', 'Avec le verrou actif, un document ne peut être daté avant le dernier émis dans la même séquence.'],
            'BRANCH.UI.hint_zones' => ['Elenchi separati da virgola. Senza zone il listino vale ovunque; a parità di priorità vince la zona più specifica.', 'Comma separated lists. Without zones the list applies everywhere; with equal priority the most specific zone wins.', 'Kommagetrennte Listen. Ohne Zonen gilt die Liste überall; bei gleicher Priorität gewinnt die spezifischste Zone.', 'Listes séparées par des virgules. Sans zones, la liste s’applique partout; à priorité égale, la zone la plus précise l’emporte.'],
            'BRANCH.UI.hint_priority' => ['Un numero più basso ha precedenza.', 'A lower number takes precedence.', 'Eine kleinere Zahl hat Vorrang.', 'Un nombre plus bas a la priorité.'],
            'BRANCH.UI.hint_markup' => ['Percentuale con segno: +5 ricarico, -3,5 sconto sul prezzo del listino base.', 'Signed percentage: +5 markup, -3.5 discount on the price of the base list.', 'Prozentsatz mit Vorzeichen: +5 Aufschlag, -3,5 Rabatt auf den Preis der Basisliste.', 'Pourcentage signé: +5 majoration, -3,5 remise sur le prix de la liste de base.'],
            'BRANCH.UI.hint_weight_tiers' => ['Fino a quanti kg si applica l’importo; l’ultimo scaglione senza limite vale per i pesi maggiori.', 'Up to how many kg the amount applies; a last tier without limit covers the heavier weights.', 'Bis zu welchem Gewicht in kg der Betrag gilt; eine letzte Stufe ohne Grenze deckt höhere Gewichte ab.', 'Jusqu’à combien de kg le montant s’applique; une dernière tranche sans limite couvre les poids supérieurs.'],
            'BRANCH.UI.hint_overrides' => ['Il prezzo specifico vince sul listino base; vale da una quantità minima.', 'The specific price wins over the base list; it applies from a minimum quantity.', 'Der spezifische Preis hat Vorrang vor der Basisliste; er gilt ab einer Mindestmenge.', 'Le prix spécifique l’emporte sur la liste de base; il s’applique à partir d’une quantité minimale.'],
            'BRANCH.UI.hint_pro_rata' => ['Percentuale di detrazione dell’IVA sugli acquisti dell’attività (attività miste esenti / imponibili).', 'Deduction percentage of the VAT on the purchases of the activity (mixed exempt / taxable activities).', 'Abzugsprozentsatz der MWST auf den Einkäufen der Tätigkeit (gemischte befreite / steuerbare Tätigkeiten).', 'Pourcentage de déduction de la TVA sur les achats de l’activité (activités mixtes exonérées / imposables).'],
            'BRANCH.UI.hint_transfer' => ['Il passaggio genera l’IVA a debito sull’attività cedente e l’IVA detraibile, nei limiti del pro-rata, su quella ricevente; non è un ricavo esterno.', 'The transfer books output VAT on the transferring activity and deductible VAT, within the pro-rata, on the receiving one; it is not external revenue.', 'Die Übertragung bucht Umsatzsteuer bei der abgebenden und im Rahmen des Pro-rata abziehbare Vorsteuer bei der empfangenden Tätigkeit; sie ist kein externer Ertrag.', 'Le transfert comptabilise la TVA collectée sur l’activité cédante et la TVA déductible, dans la limite du pro rata, sur l’activité réceptrice; ce n’est pas un produit externe.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'BRANCH.UI.f_search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'BRANCH.UI.f_branch_code' => ['Codice sede', 'Branch code', 'Standortcode', 'Code du site'],
            'BRANCH.UI.f_name' => ['Nome', 'Name', 'Name', 'Nom'],
            'BRANCH.UI.f_branch_type' => ['Tipo di sede', 'Branch type', 'Standorttyp', 'Type de site'],
            'BRANCH.UI.f_default_language' => ['Lingua dei documenti', 'Document language', 'Sprache der Dokumente', 'Langue des documents'],
            'BRANCH.UI.f_is_headquarters' => ['Sede legale', 'Head office', 'Hauptsitz', 'Siège'],
            'BRANCH.UI.f_is_active' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'BRANCH.UI.f_bur_ree' => ['Numero BUR / REE dello stabilimento', 'BUR / REE establishment number', 'BUR- / REE-Betriebsnummer', 'Numéro BUR / REE de l’établissement'],
            'BRANCH.UI.f_zefix_uid' => ['UID ZEFIX della succursale', 'ZEFIX UID of the branch', 'ZEFIX-UID der Zweigniederlassung', 'UID ZEFIX de la succursale'],
            'BRANCH.UI.f_canton' => ['Cantone', 'Canton', 'Kanton', 'Canton'],
            'BRANCH.UI.f_qr_iban' => ['QR-IBAN', 'QR-IBAN', 'QR-IBAN', 'QR-IBAN'],
            'BRANCH.UI.f_qr_bank_account' => ['Conto bancario del QR-IBAN', 'Bank account of the QR-IBAN', 'Bankkonto der QR-IBAN', 'Compte bancaire du QR-IBAN'],
            'BRANCH.UI.f_rea_province' => ['Provincia ufficio REA', 'REA office province', 'Provinz des REA-Amts', 'Province du bureau REA'],
            'BRANCH.UI.f_rea_unit' => ['Numero unità locale REA', 'REA local unit number', 'REA-Nummer der lokalen Einheit', 'Numéro d’unité locale REA'],
            'BRANCH.UI.f_art36_activity' => ['Attività separata art. 36', 'Art. 36 separate activity', 'Getrennte Tätigkeit Art. 36', 'Activité séparée art. 36'],
            'BRANCH.UI.f_address_street' => ['Via e numero', 'Street and number', 'Strasse und Nummer', 'Rue et numéro'],
            'BRANCH.UI.f_address_postal_code' => ['CAP / NPA', 'Postal code', 'Postleitzahl', 'Code postal'],
            'BRANCH.UI.f_address_city' => ['Città', 'City', 'Ort', 'Ville'],
            'BRANCH.UI.f_default_warehouse' => ['Magazzino predefinito', 'Default warehouse', 'Standardlager', 'Entrepôt par défaut'],
            'BRANCH.UI.f_default_bank_account' => ['Conto bancario predefinito', 'Default bank account', 'Standard-Bankkonto', 'Compte bancaire par défaut'],
            'BRANCH.UI.f_letterhead_header' => ['Intestazione (HTML)', 'Header (HTML)', 'Kopfzeile (HTML)', 'En-tête (HTML)'],
            'BRANCH.UI.f_letterhead_footer' => ['Piè di pagina (HTML)', 'Footer (HTML)', 'Fusszeile (HTML)', 'Pied de page (HTML)'],
            'BRANCH.UI.f_branch' => ['Sede', 'Branch', 'Standort', 'Site'],
            'BRANCH.UI.f_branches' => ['Sedi', 'Branches', 'Standorte', 'Sites'],
            'BRANCH.UI.f_document_type' => ['Tipo di documento', 'Document type', 'Dokumenttyp', 'Type de document'],
            'BRANCH.UI.f_fiscal_year' => ['Anno fiscale', 'Fiscal year', 'Geschäftsjahr', 'Exercice'],
            'BRANCH.UI.f_prefix_pattern' => ['Schema del prefisso', 'Prefix pattern', 'Präfixmuster', 'Modèle de préfixe'],
            'BRANCH.UI.f_padding' => ['Cifre del progressivo', 'Digits of the number', 'Stellen der Nummer', 'Chiffres du numéro'],
            'BRANCH.UI.f_sdi_series' => ['Serie SDI', 'SDI series', 'SDI-Serie', 'Série SDI'],
            'BRANCH.UI.f_strict_lock' => ['Blocco cronologico rigoroso', 'Strict chronological lock', 'Strikte chronologische Sperre', 'Verrou chronologique strict'],
            'BRANCH.UI.f_document_date' => ['Data del documento', 'Document date', 'Dokumentdatum', 'Date du document'],
            'BRANCH.UI.f_code' => ['Codice', 'Code', 'Code', 'Code'],
            'BRANCH.UI.f_currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'BRANCH.UI.f_base_price_list' => ['Listino base', 'Base price list', 'Basispreisliste', 'Liste de prix de base'],
            'BRANCH.UI.f_priority' => ['Priorità', 'Priority', 'Priorität', 'Priorité'],
            'BRANCH.UI.f_valid_from' => ['Valido dal', 'Valid from', 'Gültig ab', 'Valide dès'],
            'BRANCH.UI.f_valid_to' => ['Valido fino al', 'Valid until', 'Gültig bis', 'Valide jusqu’au'],
            'BRANCH.UI.f_zone_countries' => ['Paesi (ISO)', 'Countries (ISO)', 'Länder (ISO)', 'Pays (ISO)'],
            'BRANCH.UI.f_zone_cantons' => ['Cantoni', 'Cantons', 'Kantone', 'Cantons'],
            'BRANCH.UI.f_zone_regions' => ['Regioni', 'Regions', 'Regionen', 'Régions'],
            'BRANCH.UI.f_zone_provinces' => ['Province', 'Provinces', 'Provinzen', 'Provinces'],
            'BRANCH.UI.f_zone_branches' => ['Sedi emittenti', 'Emitting branches', 'Ausstellende Standorte', 'Sites émetteurs'],
            'BRANCH.UI.f_markup_pct' => ['Ricarico / sconto regionale %', 'Regional markup / discount %', 'Regionaler Auf- / Abschlag %', 'Majoration / remise régionale %'],
            'BRANCH.UI.f_surcharge_type' => ['Tipo di supplemento trasporto', 'Transport surcharge type', 'Art des Transportzuschlags', 'Type de supplément de transport'],
            'BRANCH.UI.f_surcharge_value' => ['Importo del supplemento', 'Surcharge amount', 'Zuschlagsbetrag', 'Montant du supplément'],
            'BRANCH.UI.f_surcharge_value_pct' => ['Supplemento %', 'Surcharge %', 'Zuschlag %', 'Supplément %'],
            'BRANCH.UI.f_tier_up_to' => ['Fino a kg', 'Up to kg', 'Bis kg', 'Jusqu’à kg'],
            'BRANCH.UI.f_tier_amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'BRANCH.UI.f_quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'BRANCH.UI.f_country' => ['Paese', 'Country', 'Land', 'Pays'],
            'BRANCH.UI.f_region' => ['Regione', 'Region', 'Region', 'Région'],
            'BRANCH.UI.f_province' => ['Provincia', 'Province', 'Provinz', 'Province'],
            'BRANCH.UI.f_weight_kg' => ['Peso (kg)', 'Weight (kg)', 'Gewicht (kg)', 'Poids (kg)'],
            'BRANCH.UI.f_activity_code' => ['Codice attività', 'Activity code', 'Tätigkeitscode', 'Code de l’activité'],
            'BRANCH.UI.f_ateco' => ['Codice ATECO', 'ATECO code', 'ATECO-Code', 'Code ATECO'],
            'BRANCH.UI.f_description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'BRANCH.UI.f_regime' => ['Regime', 'Regime', 'Regime', 'Régime'],
            'BRANCH.UI.f_pro_rata' => ['Pro-rata di detrazione %', 'Deduction pro-rata %', 'Abzugs-Pro-rata %', 'Pro rata de déduction %'],
            'BRANCH.UI.f_main_activity' => ['Attività principale', 'Main activity', 'Haupttätigkeit', 'Activité principale'],
            'BRANCH.UI.f_from_activity' => ['Attività cedente', 'Transferring activity', 'Abgebende Tätigkeit', 'Activité cédante'],
            'BRANCH.UI.f_to_activity' => ['Attività ricevente', 'Receiving activity', 'Empfangende Tätigkeit', 'Activité réceptrice'],
            'BRANCH.UI.f_transfer_date' => ['Data del passaggio', 'Transfer date', 'Übertragungsdatum', 'Date du transfert'],
            'BRANCH.UI.f_taxable_amount' => ['Imponibile', 'Taxable amount', 'Steuerbarer Betrag', 'Montant imposable'],
            'BRANCH.UI.f_vat_rate' => ['Aliquota IVA %', 'VAT rate %', 'MWST-Satz %', 'Taux de TVA %'],
            'BRANCH.UI.f_period_type' => ['Periodicità', 'Periodicity', 'Periodizität', 'Périodicité'],
            'BRANCH.UI.f_period' => ['Mese o trimestre', 'Month or quarter', 'Monat oder Quartal', 'Mois ou trimestre'],
            'BRANCH.UI.f_opening_credit' => ['Credito dell’anno precedente', 'Credit of the previous year', 'Guthaben des Vorjahres', 'Crédit de l’année précédente'],
            'BRANCH.UI.f_from' => ['Dal', 'From', 'Von', 'Du'],
            'BRANCH.UI.f_to' => ['Al', 'To', 'Bis', 'Au'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function columns(): array
    {
        return [
            'BRANCH.UI.c_code' => ['Codice', 'Code', 'Code', 'Code'],
            'BRANCH.UI.c_name' => ['Nome', 'Name', 'Name', 'Nom'],
            'BRANCH.UI.c_type' => ['Tipo', 'Type', 'Typ', 'Type'],
            'BRANCH.UI.c_registry' => ['Registro', 'Registry', 'Register', 'Registre'],
            'BRANCH.UI.c_city' => ['Città', 'City', 'Ort', 'Ville'],
            'BRANCH.UI.c_status' => ['Stato', 'Status', 'Status', 'Statut'],
            'BRANCH.UI.c_branch' => ['Sede', 'Branch', 'Standort', 'Site'],
            'BRANCH.UI.c_document_type' => ['Documento', 'Document', 'Dokument', 'Document'],
            'BRANCH.UI.c_year' => ['Anno', 'Year', 'Jahr', 'Année'],
            'BRANCH.UI.c_pattern' => ['Schema', 'Pattern', 'Muster', 'Modèle'],
            'BRANCH.UI.c_counter' => ['Ultimo numero', 'Last number', 'Letzte Nummer', 'Dernier numéro'],
            'BRANCH.UI.c_next_number' => ['Prossimo numero', 'Next number', 'Nächste Nummer', 'Prochain numéro'],
            'BRANCH.UI.c_last_date' => ['Ultima data', 'Last date', 'Letztes Datum', 'Dernière date'],
            'BRANCH.UI.c_lock' => ['Blocco', 'Lock', 'Sperre', 'Verrou'],
            'BRANCH.UI.c_currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'BRANCH.UI.c_markup' => ['Ricarico / sconto', 'Markup / discount', 'Auf- / Abschlag', 'Majoration / remise'],
            'BRANCH.UI.c_surcharge' => ['Supplemento trasporto', 'Transport surcharge', 'Transportzuschlag', 'Supplément de transport'],
            'BRANCH.UI.c_priority' => ['Priorità', 'Priority', 'Priorität', 'Priorité'],
            'BRANCH.UI.c_validity' => ['Validità', 'Validity', 'Gültigkeit', 'Validité'],
            'BRANCH.UI.c_overrides' => ['Prezzi specifici', 'Specific prices', 'Spezifische Preise', 'Prix spécifiques'],
            'BRANCH.UI.c_product' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'BRANCH.UI.c_override_price' => ['Prezzo specifico', 'Specific price', 'Spezifischer Preis', 'Prix spécifique'],
            'BRANCH.UI.c_min_quantity' => ['Quantità minima', 'Minimum quantity', 'Mindestmenge', 'Quantité minimale'],
            'BRANCH.UI.c_price_preview' => ['Prezzo', 'Price', 'Preis', 'Prix'],
            'BRANCH.UI.c_ateco' => ['ATECO', 'ATECO', 'ATECO', 'ATECO'],
            'BRANCH.UI.c_description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'BRANCH.UI.c_regime' => ['Regime', 'Regime', 'Regime', 'Régime'],
            'BRANCH.UI.c_pro_rata' => ['Pro-rata', 'Pro-rata', 'Pro-rata', 'Pro rata'],
            'BRANCH.UI.c_number' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'BRANCH.UI.c_date' => ['Data', 'Date', 'Datum', 'Date'],
            'BRANCH.UI.c_from' => ['Da attività', 'From activity', 'Von Tätigkeit', 'De l’activité'],
            'BRANCH.UI.c_to' => ['A attività', 'To activity', 'An Tätigkeit', 'Vers l’activité'],
            'BRANCH.UI.c_taxable' => ['Imponibile', 'Taxable', 'Steuerbar', 'Imposable'],
            'BRANCH.UI.c_vat' => ['IVA', 'VAT', 'MWST', 'TVA'],
            'BRANCH.UI.c_deductible_vat' => ['IVA detraibile', 'Deductible VAT', 'Abziehbare MWST', 'TVA déductible'],
            'BRANCH.UI.c_activity' => ['Attività', 'Activity', 'Tätigkeit', 'Activité'],
            'BRANCH.UI.c_sales_taxable' => ['Imponibile vendite', 'Taxable sales', 'Steuerbare Verkäufe', 'Ventes imposables'],
            'BRANCH.UI.c_output_vat' => ['IVA a debito', 'Output VAT', 'Umsatzsteuer', 'TVA collectée'],
            'BRANCH.UI.c_input_vat' => ['IVA sugli acquisti', 'Input VAT', 'Vorsteuer', 'TVA sur achats'],
            'BRANCH.UI.c_input_vat_deducted' => ['IVA detratta', 'VAT deducted', 'Abgezogene MWST', 'TVA déduite'],
            'BRANCH.UI.c_balance' => ['Saldo', 'Balance', 'Saldo', 'Solde'],
            'BRANCH.UI.c_revenue' => ['Ricavi', 'Revenue', 'Erträge', 'Produits'],
            'BRANCH.UI.c_transport' => ['Di cui trasporto', 'of which transport', 'davon Transport', 'dont transport'],
            'BRANCH.UI.c_cogs' => ['Costo del venduto', 'Cost of goods sold', 'Warenaufwand', 'Coût des marchandises vendues'],
            'BRANCH.UI.c_direct_expenses' => ['Costi diretti', 'Direct expenses', 'Direkte Kosten', 'Charges directes'],
            'BRANCH.UI.c_gross_margin' => ['Margine lordo', 'Gross margin', 'Bruttomarge', 'Marge brute'],
            'BRANCH.UI.c_net_margin' => ['Margine netto', 'Net margin', 'Nettomarge', 'Marge nette'],
            'BRANCH.UI.c_net_margin_pct' => ['Margine netto %', 'Net margin %', 'Nettomarge %', 'Marge nette %'],
            'BRANCH.UI.r_price_list' => ['Listino applicato', 'List applied', 'Angewandte Liste', 'Liste appliquée'],
            'BRANCH.UI.r_source' => ['Origine del prezzo', 'Price source', 'Preisquelle', 'Origine du prix'],
            'BRANCH.UI.r_base_price' => ['Prezzo base', 'Base price', 'Basispreis', 'Prix de base'],
            'BRANCH.UI.r_unit_price' => ['Prezzo unitario', 'Unit price', 'Stückpreis', 'Prix unitaire'],
            'BRANCH.UI.r_line_total' => ['Totale riga con trasporto', 'Line total with transport', 'Zeilentotal mit Transport', 'Total de la ligne avec transport'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function actions(): array
    {
        return [
            'BRANCH.UI.new_branch' => ['Nuova sede', 'New branch', 'Neuer Standort', 'Nouveau site'],
            'BRANCH.UI.edit_branch' => ['Modifica sede', 'Edit branch', 'Standort bearbeiten', 'Modifier le site'],
            'BRANCH.UI.new_sequence' => ['Nuovo numeratore', 'New sequence', 'Neuer Nummernkreis', 'Nouvelle séquence'],
            'BRANCH.UI.edit_sequence' => ['Modifica numeratore', 'Edit sequence', 'Nummernkreis bearbeiten', 'Modifier la séquence'],
            'BRANCH.UI.new_price_list' => ['Nuovo listino', 'New price list', 'Neue Preisliste', 'Nouvelle liste de prix'],
            'BRANCH.UI.edit_price_list' => ['Modifica listino', 'Edit price list', 'Preisliste bearbeiten', 'Modifier la liste de prix'],
            'BRANCH.UI.new_activity' => ['Nuova attività', 'New activity', 'Neue Tätigkeit', 'Nouvelle activité'],
            'BRANCH.UI.edit_activity' => ['Modifica attività', 'Edit activity', 'Tätigkeit bearbeiten', 'Modifier l’activité'],
            'BRANCH.UI.new_transfer' => ['Nuova fattura interna', 'New internal invoice', 'Neue interne Rechnung', 'Nouvelle facture interne'],
            'BRANCH.UI.go_settlement' => ['Liquidazione IVA', 'VAT settlement', 'MWST-Abrechnung', 'Liquidation TVA'],
            'BRANCH.UI.allocate_number' => ['Assegna numero', 'Allocate number', 'Nummer zuweisen', 'Attribuer un numéro'],
            'BRANCH.UI.allocate' => ['Assegna', 'Allocate', 'Zuweisen', 'Attribuer'],
            'BRANCH.UI.add_override' => ['Aggiungi prezzo specifico', 'Add specific price', 'Spezifischen Preis hinzufügen', 'Ajouter un prix spécifique'],
            'BRANCH.UI.add_tier' => ['Aggiungi scaglione', 'Add tier', 'Stufe hinzufügen', 'Ajouter une tranche'],
            'BRANCH.UI.simulate' => ['Simula', 'Simulate', 'Simulieren', 'Simuler'],
            'BRANCH.UI.calculate' => ['Calcola', 'Calculate', 'Berechnen', 'Calculer'],
            'BRANCH.UI.apply' => ['Applica', 'Apply', 'Anwenden', 'Appliquer'],
            'BRANCH.UI.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'BRANCH.UI.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'BRANCH.UI.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'BRANCH.UI.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'BRANCH.UI.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'BRANCH.UI.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'BRANCH.UI.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'BRANCH.UI.next' => ['Avanti', 'Next', 'Weiter', 'Suivant'],
            'BRANCH.UI.issue' => ['Emetti e registra', 'Issue and book', 'Ausstellen und buchen', 'Émettre et comptabiliser'],
            'BRANCH.UI.step_activities' => ['Attività', 'Activities', 'Tätigkeiten', 'Activités'],
            'BRANCH.UI.step_amounts' => ['Importi', 'Amounts', 'Beträge', 'Montants'],
            'BRANCH.UI.step_result' => ['Esito', 'Result', 'Ergebnis', 'Résultat'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function settlement(): array
    {
        return [
            'BRANCH.UI.vp_vp2_sales_taxable' => ['VP2 - Totale operazioni attive', 'VP2 - Total active operations', 'VP2 - Total aktive Operationen', 'VP2 - Total des opérations actives'],
            'BRANCH.UI.vp_vp3_purchases_taxable' => ['VP3 - Totale operazioni passive', 'VP3 - Total passive operations', 'VP3 - Total passive Operationen', 'VP3 - Total des opérations passives'],
            'BRANCH.UI.vp_vp4_output_vat' => ['VP4 - IVA esigibile', 'VP4 - VAT due', 'VP4 - Geschuldete MWST', 'VP4 - TVA exigible'],
            'BRANCH.UI.vp_vp5_input_vat_deducted' => ['VP5 - IVA detratta', 'VP5 - VAT deducted', 'VP5 - Abgezogene MWST', 'VP5 - TVA déduite'],
            'BRANCH.UI.vp_vp6_period_balance' => ['VP6 - Saldo del periodo', 'VP6 - Balance of the period', 'VP6 - Saldo der Periode', 'VP6 - Solde de la période'],
            'BRANCH.UI.vp_vp7_debit_carried_forward' => ['VP7 - Debito periodo precedente non versato', 'VP7 - Unpaid debit of the previous period', 'VP7 - Nicht bezahlte Schuld der Vorperiode', 'VP7 - Dette non payée de la période précédente'],
            'BRANCH.UI.vp_vp8_credit_carried_forward' => ['VP8/VP9 - Credito riportato', 'VP8/VP9 - Credit carried forward', 'VP8/VP9 - Vorgetragenes Guthaben', 'VP8/VP9 - Crédit reporté'],
            'BRANCH.UI.vp_vp11_interest' => ['VP11 - Interessi trimestrali 1%', 'VP11 - Quarterly interest 1%', 'VP11 - Quartalszinsen 1%', 'VP11 - Intérêts trimestriels 1%'],
            'BRANCH.UI.vp_vp14_vat_due' => ['VP14 - IVA dovuta', 'VP14 - VAT payable', 'VP14 - Geschuldete MWST', 'VP14 - TVA due'],
            'BRANCH.UI.vp_vp14_vat_credit' => ['VP14 - IVA a credito', 'VP14 - VAT credit', 'VP14 - MWST-Guthaben', 'VP14 - TVA à crédit'],
            'BRANCH.UI.f24_tax_code' => ['Codice tributo', 'Tax code', 'Steuercode', 'Code tribut'],
            'BRANCH.UI.f24_amount_due' => ['Importo da versare', 'Amount to pay', 'Zu zahlender Betrag', 'Montant à payer'],
            'BRANCH.UI.f24_amount_credit' => ['Credito a compensazione', 'Credit to offset', 'Verrechenbares Guthaben', 'Crédit à compenser'],
            'BRANCH.UI.f24_carried_debit' => ['Debito sotto soglia riportato', 'Below-minimum debit carried forward', 'Vorgetragene Schuld unter dem Minimum', 'Dette sous le minimum reportée'],
            'BRANCH.UI.f24_to_pay' => ['Da versare con F24', 'To pay with F24', 'Mit F24 zu bezahlen', 'À payer avec F24'],
            'BRANCH.UI.f24_nothing_to_pay' => ['Nessun versamento', 'Nothing to pay', 'Keine Zahlung', 'Aucun paiement'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'BRANCH.UI.err_canton_invalid' => ['Cantone non valido.', 'Invalid canton.', 'Ungültiger Kanton.', 'Canton invalide.'],
            'BRANCH.UI.err_language_not_cantonal' => ['La lingua non è tra quelle ufficiali del cantone.', 'The language is not an official language of the canton.', 'Die Sprache ist keine Amtssprache des Kantons.', 'La langue n’est pas une langue officielle du canton.'],
            'BRANCH.UI.err_bur_ree_required' => ['Numero BUR / REE obbligatorio per questa sede.', 'BUR / REE number required for this branch.', 'BUR- / REE-Nummer für diesen Standort erforderlich.', 'Numéro BUR / REE requis pour ce site.'],
            'BRANCH.UI.err_bur_ree_invalid' => ['Numero BUR / REE non valido (8 cifre).', 'Invalid BUR / REE number (8 digits).', 'Ungültige BUR- / REE-Nummer (8 Ziffern).', 'Numéro BUR / REE invalide (8 chiffres).'],
            'BRANCH.UI.err_zefix_uid_required' => ['UID ZEFIX obbligatorio per una succursale registrata.', 'ZEFIX UID required for a registered branch.', 'ZEFIX-UID für eine eingetragene Zweigniederlassung erforderlich.', 'UID ZEFIX requis pour une succursale inscrite.'],
            'BRANCH.UI.err_zefix_uid_invalid' => ['UID non valido (formato CHE-123.456.789).', 'Invalid UID (format CHE-123.456.789).', 'Ungültige UID (Format CHE-123.456.789).', 'UID invalide (format CHE-123.456.789).'],
            'BRANCH.UI.err_qr_iban_invalid' => ['QR-IBAN non valido (IID da 30000 a 31999).', 'Invalid QR-IBAN (IID from 30000 to 31999).', 'Ungültige QR-IBAN (IID von 30000 bis 31999).', 'QR-IBAN invalide (IID de 30000 à 31999).'],
            'BRANCH.UI.err_rea_province_required' => ['Provincia REA obbligatoria per questa sede.', 'REA province required for this branch.', 'REA-Provinz für diesen Standort erforderlich.', 'Province REA requise pour ce site.'],
            'BRANCH.UI.err_rea_province_invalid' => ['Provincia non valida.', 'Invalid province.', 'Ungültige Provinz.', 'Province invalide.'],
            'BRANCH.UI.err_rea_unit_required' => ['Numero di unità locale obbligatorio.', 'Local unit number required.', 'Nummer der lokalen Einheit erforderlich.', 'Numéro d’unité locale requis.'],
            'BRANCH.UI.err_rea_unit_invalid' => ['Numero di unità locale non valido (solo cifre).', 'Invalid local unit number (digits only).', 'Ungültige Nummer der lokalen Einheit (nur Ziffern).', 'Numéro d’unité locale invalide (chiffres uniquement).'],
            'BRANCH.UI.err_ateco_invalid' => ['Codice ATECO non valido (ad es. 47.11.10).', 'Invalid ATECO code (e.g. 47.11.10).', 'Ungültiger ATECO-Code (z. B. 47.11.10).', 'Code ATECO invalide (p. ex. 47.11.10).'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'BRANCH.V.BRANCH_TYPE.Headquarters_SedeLegale' => ['Sede legale', 'Head office', 'Hauptsitz', 'Siège'],
            'BRANCH.V.BRANCH_TYPE.RegisteredBranch_SuccursaleZEFIX_UnitaLocaleREA' => ['Succursale registrata / unità locale REA', 'Registered branch / REA local unit', 'Eingetragene Zweigniederlassung / lokale REA-Einheit', 'Succursale inscrite / unité locale REA'],
            'BRANCH.V.BRANCH_TYPE.RetailStore' => ['Punto vendita', 'Retail store', 'Verkaufsstelle', 'Point de vente'],
            'BRANCH.V.BRANCH_TYPE.WarehouseHub' => ['Hub di magazzino', 'Warehouse hub', 'Lager-Hub', 'Hub d’entrepôt'],
            'BRANCH.V.DOCUMENT_TYPE.SalesInvoice' => ['Fattura di vendita', 'Sales invoice', 'Verkaufsrechnung', 'Facture de vente'],
            'BRANCH.V.DOCUMENT_TYPE.CreditNote' => ['Nota di credito', 'Credit note', 'Gutschrift', 'Note de crédit'],
            'BRANCH.V.DOCUMENT_TYPE.DeliveryNote_DDT' => ['DDT', 'Delivery note (DDT)', 'Lieferschein (DDT)', 'Bon de livraison (DDT)'],
            'BRANCH.V.DOCUMENT_TYPE.PosReceipt' => ['Scontrino cassa', 'POS receipt', 'Kassenbon', 'Ticket de caisse'],
            'BRANCH.V.DOCUMENT_TYPE.InternalTransferInvoice_Art36' => ['Fattura interna di passaggio art. 36', 'Internal transfer invoice Art. 36', 'Interne Übertragungsrechnung Art. 36', 'Facture interne de transfert art. 36'],
            'BRANCH.V.REGIME.Mandatory_Art36_Co2_4' => ['Obbligatoria (art. 36 co. 2 e 4)', 'Mandatory (Art. 36 para. 2 and 4)', 'Obligatorisch (Art. 36 Abs. 2 und 4)', 'Obligatoire (art. 36 al. 2 et 4)'],
            'BRANCH.V.REGIME.Optional_Art36_Co3' => ['Opzionale (art. 36 co. 3)', 'Optional (Art. 36 para. 3)', 'Optional (Art. 36 Abs. 3)', 'Optionnelle (art. 36 al. 3)'],
            'BRANCH.V.SURCHARGE.Fixed' => ['Importo fisso', 'Fixed amount', 'Fixbetrag', 'Montant fixe'],
            'BRANCH.V.SURCHARGE.Percentage' => ['Percentuale', 'Percentage', 'Prozentsatz', 'Pourcentage'],
            'BRANCH.V.SURCHARGE.PerWeightTier' => ['Per scaglione di peso', 'Per weight tier', 'Pro Gewichtsstufe', 'Par tranche de poids'],
            'BRANCH.V.PRICE_SOURCE.item_override' => ['Prezzo specifico dell’articolo', 'Item specific price', 'Artikelspezifischer Preis', 'Prix spécifique de l’article'],
            'BRANCH.V.PRICE_SOURCE.base_price_list_markup' => ['Listino base con ricarico regionale', 'Base list with regional markup', 'Basisliste mit regionalem Aufschlag', 'Liste de base avec majoration régionale'],
            'BRANCH.V.PERIOD_TYPE.monthly' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuelle'],
            'BRANCH.V.PERIOD_TYPE.quarterly' => ['Trimestrale', 'Quarterly', 'Quartalsweise', 'Trimestrielle'],
            'BRANCH.V.LANGUAGE.it' => ['Italiano', 'Italian', 'Italienisch', 'Italien'],
            'BRANCH.V.LANGUAGE.de' => ['Tedesco', 'German', 'Deutsch', 'Allemand'],
            'BRANCH.V.LANGUAGE.fr' => ['Francese', 'French', 'Französisch', 'Français'],
            'BRANCH.V.LANGUAGE.en' => ['Inglese', 'English', 'Englisch', 'Anglais'],
        ];
    }
}
