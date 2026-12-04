<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the universal supplier catalogue (Mod 205): navigation and page titles, the enumeration labels (SUPCAT.V.*), the virtual catalogue
 * explorer with its facets and detail drawer, the import wizard and monitor, the discount matrix, the best-buy comparator, the price diff alert centre
 * with the margin protection, the product picker of the quote lines, the field names of the column mapper and the error codes of the importer.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Technical acronyms (BMEcat, METEL, ELDAS, DATANORM, ETIM, EAN, GTIN, MPN, MOQ, XLSX, CSV) stay untranslated. Placeholders are written {name}.
 * The texts of the API (messages, errors) come from lang/<locale>/supplier_catalog.php.
 */
final class SupplierCatalogFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::originAndEtim(),
            self::values(),
            self::general(),
            self::catalog(),
            self::imports(),
            self::wizard(),
            self::discounts(),
            self::comparison(),
            self::diffs(),
            self::picker(),
            self::fields(),
            self::errors(),
        );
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
     * ETIM class mapping, preferential origin, proofs of origin and the landed cost comparison (Mod 205 gap-fill).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function originAndEtim(): array
    {
        return [
            'NAV.SUPCAT_ETIM_MAPPINGS' => ['Mappatura ETIM', 'ETIM mapping', 'ETIM-Zuordnung', 'Mappage ETIM'],
            'NAV.SUPCAT_ORIGIN' => ['Origine preferenziale', 'Preferential origin', 'Präferenzursprung', 'Origine préférentielle'],
            'PAGE_TITLE.SUPCAT_ETIM_MAPPINGS' => ['Mappatura classi ETIM e categorie', 'ETIM class to category mapping', 'Zuordnung der ETIM-Klassen zu Kategorien', 'Mappage des classes ETIM et des catégories'],
            'PAGE_TITLE.SUPCAT_ORIGIN' => ['Origine preferenziale e prove di origine', 'Preferential origin and proofs of origin', 'Präferenzursprung und Ursprungsnachweise', 'Origine préférentielle et preuves d’origine'],
            'SUPCAT.V.lowest_landed_cost' => ['Costo reso minimo (dazi inclusi)', 'Lowest landed cost (duty included)', 'Niedrigste Einstandskosten (inkl. Zoll)', 'Coût rendu minimal (droits inclus)'],
            'SUPCAT.V.none' => ['Nessuna', 'None', 'Keiner', 'Aucun'],
            'SUPCAT.V.claimed' => ['Dichiarata', 'Claimed', 'Erklärt', 'Déclarée'],
            'SUPCAT.V.certified' => ['Certificata', 'Certified', 'Bescheinigt', 'Certifiée'],
            'SUPCAT.V.eur1' => ['Certificato EUR.1', 'EUR.1 certificate', 'EUR.1-Bescheinigung', 'Certificat EUR.1'],
            'SUPCAT.V.rex_declaration' => ['Dichiarazione REX', 'REX declaration', 'REX-Erklärung', 'Déclaration REX'],
            'SUPCAT.V.approved_exporter' => ['Esportatore autorizzato', 'Approved exporter', 'Ermächtigter Ausführer', 'Exportateur agréé'],
            'SUPCAT.V.validity_valid' => ['Valida', 'Valid', 'Gültig', 'Valide'],
            'SUPCAT.V.validity_expiring' => ['In scadenza', 'Expiring', 'Läuft ab', 'Bientôt expirée'],
            'SUPCAT.V.validity_expired' => ['Scaduta', 'Expired', 'Abgelaufen', 'Expirée'],
            'SUPCAT.V.validity_revoked' => ['Revocata', 'Revoked', 'Widerrufen', 'Révoquée'],
            'SUPCAT.UI.comparison.landed_total' => ['Costo reso (dazi inclusi)', 'Landed cost (duty included)', 'Einstandskosten (inkl. Zoll)', 'Coût rendu (droits inclus)'],
            'SUPCAT.UI.comparison.duty' => ['Dazio {rate} %', 'Duty {rate} %', 'Zoll {rate} %', 'Droit {rate} %'],
            'SUPCAT.UI.comparison.duty_free' => ['Esente da dazio (origine preferenziale)', 'Duty free (preferential origin)', 'Zollfrei (Präferenzursprung)', 'Franc de droits (origine préférentielle)'],
            'SUPCAT.UI.comparison.origin_warning' => ['Prova di origine mancante o scaduta: dazio ordinario', 'Proof of origin missing or expired: standard duty', 'Ursprungsnachweis fehlt oder abgelaufen: normaler Zoll', 'Preuve d’origine manquante ou expirée : droit normal'],
            'SUPCAT.UI.comparison.best_landed' => ['Miglior costo reso', 'Best landed cost', 'Beste Einstandskosten', 'Meilleur coût rendu'],
            'SUPCAT.UI.etim.subtitle' => ['Associa le classi ETIM dei listini alle categorie prodotto: gli articoli promossi a prodotto vengono classificati di conseguenza.', 'Link the ETIM classes of the price lists to product categories: promoted articles are filed accordingly.', 'Ordnen Sie die ETIM-Klassen der Preislisten den Produktkategorien zu: übernommene Artikel werden entsprechend eingeordnet.', 'Associez les classes ETIM des tarifs aux catégories de produits : les articles promus sont classés en conséquence.'],
            'SUPCAT.UI.etim.new' => ['Nuova mappatura', 'New mapping', 'Neue Zuordnung', 'Nouveau mappage'],
            'SUPCAT.UI.etim.apply' => ['Applica ai prodotti esistenti', 'Apply to existing products', 'Auf bestehende Produkte anwenden', 'Appliquer aux produits existants'],
            'SUPCAT.UI.etim.apply_confirm' => ['Classificare i prodotti già promossi che non hanno categoria?', 'File the already promoted products that have no category?', 'Bereits übernommene Produkte ohne Kategorie einordnen?', 'Classer les produits déjà promus sans catégorie ?'],
            'SUPCAT.UI.etim.applied' => ['Prodotti classificati: {count}.', 'Products filed: {count}.', 'Eingeordnete Produkte: {count}.', 'Produits classés : {count}.'],
            'SUPCAT.UI.etim.search' => ['Cerca classe ETIM', 'Search ETIM class', 'ETIM-Klasse suchen', 'Rechercher une classe ETIM'],
            'SUPCAT.UI.etim.class_code' => ['Classe ETIM', 'ETIM class', 'ETIM-Klasse', 'Classe ETIM'],
            'SUPCAT.UI.etim.version' => ['Versione', 'Version', 'Version', 'Version'],
            'SUPCAT.UI.etim.category' => ['Categoria prodotto', 'Product category', 'Produktkategorie', 'Catégorie de produit'],
            'SUPCAT.UI.etim.active' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'SUPCAT.UI.etim.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'SUPCAT.UI.etim.no' => ['No', 'No', 'Nein', 'Non'],
            'SUPCAT.UI.etim.delete_confirm' => ['Eliminare la mappatura?', 'Delete the mapping?', 'Zuordnung löschen?', 'Supprimer le mappage ?'],
            'SUPCAT.UI.etim.saved' => ['Mappatura salvata.', 'Mapping saved.', 'Zuordnung gespeichert.', 'Mappage enregistré.'],
            'SUPCAT.UI.etim.deleted' => ['Mappatura eliminata.', 'Mapping deleted.', 'Zuordnung gelöscht.', 'Mappage supprimé.'],
            'SUPCAT.UI.origin.subtitle' => ['Origine, stato preferenziale e dazi degli articoli dei fornitori, con certificati EUR.1 e dichiarazioni REX: alimentano il confronto del costo reso.', 'Origin, preferential status and duties of the supplier articles, with EUR.1 certificates and REX declarations: they feed the landed cost comparison.', 'Ursprung, Präferenzstatus und Zölle der Lieferantenartikel mit EUR.1-Bescheinigungen und REX-Erklärungen: Sie speisen den Vergleich der Einstandskosten.', 'Origine, statut préférentiel et droits des articles des fournisseurs, avec certificats EUR.1 et déclarations REX : ils alimentent la comparaison du coût rendu.'],
            'SUPCAT.UI.origin.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'SUPCAT.UI.origin.choose_supplier' => ['Tutti i fornitori', 'All suppliers', 'Alle Lieferanten', 'Tous les fournisseurs'],
            'SUPCAT.UI.origin.tab_statuses' => ['Origine e dazi', 'Origin and duties', 'Ursprung und Zölle', 'Origine et droits'],
            'SUPCAT.UI.origin.tab_documents' => ['Prove di origine', 'Proofs of origin', 'Ursprungsnachweise', 'Preuves d’origine'],
            'SUPCAT.UI.origin.new_status' => ['Nuova origine', 'New origin record', 'Neuer Ursprungseintrag', 'Nouvelle origine'],
            'SUPCAT.UI.origin.country' => ['Paese di origine', 'Origin country', 'Ursprungsland', 'Pays d’origine'],
            'SUPCAT.UI.origin.status' => ['Stato preferenziale', 'Preferential status', 'Präferenzstatus', 'Statut préférentiel'],
            'SUPCAT.UI.origin.agreement' => ['Accordo', 'Agreement', 'Abkommen', 'Accord'],
            'SUPCAT.UI.origin.hs_code' => ['Codice SA/NC', 'HS/CN code', 'HS-/KN-Code', 'Code SH/NC'],
            'SUPCAT.UI.origin.duty' => ['Dazio ordinario %', 'Standard duty %', 'Normaler Zoll %', 'Droit normal %'],
            'SUPCAT.UI.origin.preferential_duty' => ['Dazio preferenziale %', 'Preferential duty %', 'Präferenzzoll %', 'Droit préférentiel %'],
            'SUPCAT.UI.origin.scope' => ['Ambito', 'Scope', 'Geltungsbereich', 'Portée'],
            'SUPCAT.UI.origin.scope_supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'SUPCAT.UI.origin.scope_item' => ['Articolo', 'Article', 'Artikel', 'Article'],
            'SUPCAT.UI.origin.item_id' => ['ID articolo (facoltativo)', 'Article ID (optional)', 'Artikel-ID (optional)', 'ID de l’article (facultatif)'],
            'SUPCAT.UI.origin.delete_confirm' => ['Eliminare i dati di origine?', 'Delete the origin data?', 'Ursprungsdaten löschen?', 'Supprimer les données d’origine ?'],
            'SUPCAT.UI.origin.saved' => ['Dati di origine salvati.', 'Origin data saved.', 'Ursprungsdaten gespeichert.', 'Données d’origine enregistrées.'],
            'SUPCAT.UI.origin.deleted' => ['Dati di origine eliminati.', 'Origin data deleted.', 'Ursprungsdaten gelöscht.', 'Données d’origine supprimées.'],
            'SUPCAT.UI.origin.new_document' => ['Nuova prova di origine', 'New proof of origin', 'Neuer Ursprungsnachweis', 'Nouvelle preuve d’origine'],
            'SUPCAT.UI.origin.show_expiring' => ['Solo in scadenza (30 giorni)', 'Expiring only (30 days)', 'Nur ablaufende (30 Tage)', 'Seulement celles qui expirent (30 jours)'],
            'SUPCAT.UI.origin.show_all' => ['Mostra tutte', 'Show all', 'Alle anzeigen', 'Tout afficher'],
            'SUPCAT.UI.origin.document_type' => ['Tipo di documento', 'Document type', 'Dokumenttyp', 'Type de document'],
            'SUPCAT.UI.origin.number' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'SUPCAT.UI.origin.issue_date' => ['Data di rilascio', 'Issue date', 'Ausstellungsdatum', 'Date de délivrance'],
            'SUPCAT.UI.origin.valid_until' => ['Valida fino al', 'Valid until', 'Gültig bis', 'Valide jusqu’au'],
            'SUPCAT.UI.origin.issuing_authority' => ['Dogana emittente', 'Issuing customs office', 'Ausstellende Zollstelle', 'Bureau de douane émetteur'],
            'SUPCAT.UI.origin.items' => ['Articoli coperti', 'Covered articles', 'Abgedeckte Artikel', 'Articles couverts'],
            'SUPCAT.UI.origin.items_hint' => ['ID degli articoli; vuoto = tutti gli articoli del fornitore', 'Article IDs; empty = every article of the supplier', 'Artikel-IDs; leer = alle Artikel des Lieferanten', 'ID des articles ; vide = tous les articles du fournisseur'],
            'SUPCAT.UI.origin.attachment' => ['Allegato (PDF o immagine)', 'Attachment (PDF or image)', 'Anhang (PDF oder Bild)', 'Pièce jointe (PDF ou image)'],
            'SUPCAT.UI.origin.validity' => ['Validità', 'Validity', 'Gültigkeit', 'Validité'],
            'SUPCAT.UI.origin.download' => ['Scarica', 'Download', 'Herunterladen', 'Télécharger'],
            'SUPCAT.UI.origin.delete_document_confirm' => ['Eliminare la prova di origine e il suo allegato?', 'Delete the proof of origin and its attachment?', 'Ursprungsnachweis und Anhang löschen?', 'Supprimer la preuve d’origine et sa pièce jointe ?'],
            'SUPCAT.UI.origin.document_saved' => ['Prova di origine salvata.', 'Proof of origin saved.', 'Ursprungsnachweis gespeichert.', 'Preuve d’origine enregistrée.'],
            'SUPCAT.UI.origin.document_deleted' => ['Prova di origine eliminata.', 'Proof of origin deleted.', 'Ursprungsnachweis gelöscht.', 'Preuve d’origine supprimée.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.SUPCAT' => ['Catalogo fornitori', 'Supplier catalogue', 'Lieferantenkatalog', 'Catalogue fournisseurs'],
            'NAV.SUPCAT_CATALOG' => ['Catalogo virtuale', 'Virtual catalogue', 'Virtueller Katalog', 'Catalogue virtuel'],
            'NAV.SUPCAT_IMPORTS' => ['Importazione listini', 'Price list imports', 'Preislisten-Import', 'Import des tarifs'],
            'NAV.SUPCAT_DISCOUNTS' => ['Matrice sconti', 'Discount matrix', 'Rabattmatrix', 'Matrice de remises'],
            'NAV.SUPCAT_COMPARISON' => ['Comparatore prezzi', 'Price comparison', 'Preisvergleich', 'Comparateur de prix'],
            'NAV.SUPCAT_PRICE_DIFFS' => ['Variazioni di prezzo', 'Price changes', 'Preisänderungen', 'Variations de prix'],
            'NAV.SUPCAT_PRICE_DIFF' => ['Dettaglio variazioni', 'Price change detail', 'Details der Preisänderungen', 'Détail des variations'],
            'PAGE_TITLE.SUPCAT_CATALOG' => ['Catalogo virtuale dei fornitori', 'Virtual supplier catalogue', 'Virtueller Lieferantenkatalog', 'Catalogue virtuel des fournisseurs'],
            'PAGE_TITLE.SUPCAT_IMPORTS' => ['Importazione dei listini fornitori', 'Supplier price list imports', 'Import der Lieferantenpreislisten', 'Import des tarifs fournisseurs'],
            'PAGE_TITLE.SUPCAT_DISCOUNTS' => ['Matrice sconti dei fornitori', 'Supplier discount matrix', 'Rabattmatrix der Lieferanten', 'Matrice de remises des fournisseurs'],
            'PAGE_TITLE.SUPCAT_COMPARISON' => ['Comparatore prezzi multi-fornitore', 'Multi-supplier price comparison', 'Preisvergleich über mehrere Lieferanten', 'Comparateur de prix multi-fournisseurs'],
            'PAGE_TITLE.SUPCAT_PRICE_DIFFS' => ['Avvisi di variazione prezzo', 'Price change alerts', 'Preisänderungs-Warnungen', 'Alertes de variation de prix'],
            'PAGE_TITLE.SUPCAT_PRICE_DIFF' => ['Variazioni di prezzo e protezione del margine', 'Price changes and margin protection', 'Preisänderungen und Margenschutz', 'Variations de prix et protection de la marge'],
        ];
    }

    /**
     * Labels of the enumeration values (SUPCAT.V.<value>).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'SUPCAT.V.auto' => ['Rilevamento automatico', 'Auto-detect', 'Automatisch erkennen', 'Détection automatique'],
            'SUPCAT.V.bmecat_12' => ['BMEcat 1.2', 'BMEcat 1.2', 'BMEcat 1.2', 'BMEcat 1.2'],
            'SUPCAT.V.bmecat_2005' => ['BMEcat 2005', 'BMEcat 2005', 'BMEcat 2005', 'BMEcat 2005'],
            'SUPCAT.V.metel' => ['METEL listino', 'METEL price list', 'METEL-Preisliste', 'Tarif METEL'],
            'SUPCAT.V.metel_discount' => ['METEL famiglie di sconto', 'METEL discount families', 'METEL-Rabattfamilien', 'Familles de remises METEL'],
            'SUPCAT.V.eldas' => ['ELDAS CH', 'ELDAS CH', 'ELDAS CH', 'ELDAS CH'],
            'SUPCAT.V.datanorm_4' => ['DATANORM 4.0', 'DATANORM 4.0', 'DATANORM 4.0', 'DATANORM 4.0'],
            'SUPCAT.V.datanorm_5' => ['DATANORM 5.0', 'DATANORM 5.0', 'DATANORM 5.0', 'DATANORM 5.0'],
            'SUPCAT.V.csv_custom' => ['CSV / Excel', 'CSV / Excel', 'CSV / Excel', 'CSV / Excel'],
            'SUPCAT.V.pending' => ['In coda', 'Queued', 'In Warteschlange', 'En file d’attente'],
            'SUPCAT.V.validating' => ['Verifica del file', 'Validating', 'Datei wird geprüft', 'Vérification du fichier'],
            'SUPCAT.V.parsing' => ['Lettura e importazione', 'Parsing and importing', 'Einlesen und Import', 'Lecture et import'],
            'SUPCAT.V.diff_analyzing' => ['Analisi variazioni di prezzo', 'Analysing price changes', 'Analyse der Preisänderungen', 'Analyse des variations de prix'],
            'SUPCAT.V.completed' => ['Completata', 'Completed', 'Abgeschlossen', 'Terminée'],
            'SUPCAT.V.failed' => ['Fallita', 'Failed', 'Fehlgeschlagen', 'Échouée'],
            'SUPCAT.V.family' => ['Famiglia di sconto', 'Discount family', 'Rabattfamilie', 'Famille de remise'],
            'SUPCAT.V.manufacturer' => ['Produttore', 'Manufacturer', 'Hersteller', 'Fabricant'],
            'SUPCAT.V.merchandise_group' => ['Gruppo merceologico', 'Merchandise group', 'Warengruppe', 'Groupe de marchandises'],
            'SUPCAT.V.lowest_cost' => ['Costo minimo (split ottimale)', 'Lowest cost (optimal split)', 'Niedrigste Kosten (optimale Aufteilung)', 'Coût minimal (répartition optimale)'],
            'SUPCAT.V.fastest' => ['Consegna più rapida', 'Fastest delivery', 'Schnellste Lieferung', 'Livraison la plus rapide'],
            'SUPCAT.V.single_supplier' => ['Fornitore unico', 'Single supplier', 'Ein Lieferant', 'Fournisseur unique'],
            'SUPCAT.V.manual' => ['Scelta manuale', 'Manual choice', 'Manuelle Auswahl', 'Choix manuel'],
            'SUPCAT.V.virtual' => ['Virtuale', 'Virtual', 'Virtuell', 'Virtuel'],
            'SUPCAT.V.promoted' => ['Promosso in ERP', 'Promoted to ERP', 'In ERP übernommen', 'Promu dans l’ERP'],
            'SUPCAT.V.recalculated' => ['Prezzo ricalcolato', 'Price recalculated', 'Preis neu berechnet', 'Prix recalculé'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'SUPCAT.UI.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'SUPCAT.UI.next' => ['Avanti', 'Next', 'Weiter', 'Suivant'],
            'SUPCAT.UI.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'SUPCAT.UI.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'SUPCAT.UI.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'SUPCAT.UI.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'SUPCAT.UI.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'SUPCAT.UI.days' => ['{count} gg', '{count} d', '{count} Tg.', '{count} j'],
            'SUPCAT.UI.error.unknown' => ['Operazione non riuscita. Riprova.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Versuchen Sie es erneut.', 'L’opération a échoué. Réessayez.'],
            'SUPCAT.UI.col.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'SUPCAT.UI.col.supplier_sku' => ['Codice fornitore', 'Supplier code', 'Lieferantenartikelnummer', 'Référence fournisseur'],
            'SUPCAT.UI.col.mpn' => ['Codice produttore (MPN)', 'Manufacturer code (MPN)', 'Herstellernummer (MPN)', 'Référence fabricant (MPN)'],
            'SUPCAT.UI.col.manufacturer' => ['Produttore', 'Manufacturer', 'Hersteller', 'Fabricant'],
            'SUPCAT.UI.col.ean' => ['EAN / GTIN', 'EAN / GTIN', 'EAN / GTIN', 'EAN / GTIN'],
            'SUPCAT.UI.col.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'SUPCAT.UI.col.etim' => ['Classe ETIM', 'ETIM class', 'ETIM-Klasse', 'Classe ETIM'],
            'SUPCAT.UI.col.list_price' => ['Prezzo di listino', 'List price', 'Listenpreis', 'Prix catalogue'],
            'SUPCAT.UI.col.discount' => ['Sconti (S1+S2+S3)', 'Discounts (S1+S2+S3)', 'Rabatte (S1+S2+S3)', 'Remises (S1+S2+S3)'],
            'SUPCAT.UI.col.net_price' => ['Prezzo netto', 'Net price', 'Nettopreis', 'Prix net'],
            'SUPCAT.UI.col.moq' => ['Q.tà minima', 'MOQ', 'Mindestmenge', 'Quantité minimale'],
            'SUPCAT.UI.col.order_multiple' => ['Multiplo d’ordine', 'Order multiple', 'Bestellvielfaches', 'Multiple de commande'],
            'SUPCAT.UI.col.lead_time' => ['Consegna', 'Lead time', 'Lieferzeit', 'Délai'],
            'SUPCAT.UI.col.status' => ['Stato', 'Status', 'Status', 'Statut'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function catalog(): array
    {
        return [
            'SUPCAT.UI.catalog.subtitle' => ['Cerca tra gli articoli dei listini fornitori senza caricarli nell’anagrafica prodotti.', 'Search the supplier price list articles without loading them into the product master.', 'Durchsuchen Sie die Artikel der Lieferantenpreislisten, ohne sie in die Artikelstammdaten zu laden.', 'Recherchez les articles des tarifs fournisseurs sans les charger dans la fiche produits.'],
            'SUPCAT.UI.catalog.import' => ['Importa listino', 'Import price list', 'Preisliste importieren', 'Importer un tarif'],
            'SUPCAT.UI.catalog.reset' => ['Azzera i filtri', 'Clear filters', 'Filter zurücksetzen', 'Réinitialiser les filtres'],
            'SUPCAT.UI.catalog.filters' => ['Filtri del catalogo', 'Catalogue filters', 'Katalogfilter', 'Filtres du catalogue'],
            'SUPCAT.UI.catalog.search_placeholder' => ['Cerca per EAN/GTIN, codice produttore o descrizione', 'Search by EAN/GTIN, manufacturer code or description', 'Suche nach EAN/GTIN, Herstellernummer oder Beschreibung', 'Rechercher par EAN/GTIN, référence fabricant ou description'],
            'SUPCAT.UI.catalog.capped' => ['Vengono contati al massimo {count} risultati: restringi la ricerca per vederli tutti.', 'At most {count} results are counted: narrow the search to see them all.', 'Es werden höchstens {count} Ergebnisse gezählt: Schränken Sie die Suche ein, um alle zu sehen.', 'Au maximum {count} résultats sont comptés : affinez la recherche pour tous les voir.'],
            'SUPCAT.UI.facet.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'SUPCAT.UI.facet.supplier_placeholder' => ['Tutti i fornitori', 'All suppliers', 'Alle Lieferanten', 'Tous les fournisseurs'],
            'SUPCAT.UI.facet.etim' => ['Classe ETIM', 'ETIM class', 'ETIM-Klasse', 'Classe ETIM'],
            'SUPCAT.UI.facet.group' => ['Gruppo merceologico', 'Merchandise group', 'Warengruppe', 'Groupe de marchandises'],
            'SUPCAT.UI.facet.price' => ['Prezzo netto', 'Net price', 'Nettopreis', 'Prix net'],
            'SUPCAT.UI.facet.price_min' => ['Da', 'From', 'Von', 'De'],
            'SUPCAT.UI.facet.price_max' => ['A', 'To', 'Bis', 'À'],
            'SUPCAT.UI.facet.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'SUPCAT.UI.facet.status_placeholder' => ['Virtuali e promossi', 'Virtual and promoted', 'Virtuell und übernommen', 'Virtuels et promus'],
            'SUPCAT.UI.drawer.title' => ['Dettaglio articolo', 'Article detail', 'Artikeldetail', 'Détail de l’article'],
            'SUPCAT.UI.drawer.per_units' => ['ogni {count} pezzi', 'per {count} pieces', 'pro {count} Stück', 'pour {count} pièces'],
            'SUPCAT.UI.drawer.promote' => ['Promuovi a prodotto', 'Promote to product', 'Zu Produkt übernehmen', 'Promouvoir en produit'],
            'SUPCAT.UI.drawer.promoted' => ['Articolo promosso a prodotto.', 'The article was promoted to a product.', 'Der Artikel wurde zu einem Produkt übernommen.', 'L’article a été promu en produit.'],
            'SUPCAT.UI.drawer.linked' => ['Articolo collegato a un prodotto esistente.', 'The article was linked to an existing product.', 'Der Artikel wurde mit einem bestehenden Produkt verknüpft.', 'L’article a été lié à un produit existant.'],
            'SUPCAT.UI.drawer.promoted_hint' => ['Già presente tra i prodotti', 'Already in the product master', 'Bereits in den Artikelstammdaten', 'Déjà dans la fiche produits'],
            'SUPCAT.UI.drawer.compare' => ['Confronta fornitori e ordina', 'Compare suppliers and order', 'Lieferanten vergleichen und bestellen', 'Comparer les fournisseurs et commander'],
            'SUPCAT.UI.drawer.etim_features' => ['Caratteristiche tecniche ETIM', 'ETIM technical attributes', 'ETIM-Merkmale', 'Caractéristiques techniques ETIM'],
            'SUPCAT.UI.drawer.feature' => ['Caratteristica', 'Feature', 'Merkmal', 'Caractéristique'],
            'SUPCAT.UI.drawer.value' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'SUPCAT.UI.drawer.unit' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'SUPCAT.UI.drawer.media' => ['Immagini e schede tecniche', 'Images and data sheets', 'Bilder und Datenblätter', 'Images et fiches techniques'],
            'SUPCAT.UI.drawer.datasheet' => ['Scheda tecnica', 'Data sheet', 'Datenblatt', 'Fiche technique'],
            'SUPCAT.UI.drawer.offers' => ['Offerte degli altri fornitori per lo stesso articolo', 'Offers of the other suppliers for the same article', 'Angebote der anderen Lieferanten für denselben Artikel', 'Offres des autres fournisseurs pour le même article'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function imports(): array
    {
        return [
            'SUPCAT.UI.imports.subtitle' => ['Carica listini BMEcat, METEL, ELDAS, DATANORM, CSV o Excel: l’importazione procede in background.', 'Upload BMEcat, METEL, ELDAS, DATANORM, CSV or Excel price lists: the import runs in the background.', 'Laden Sie BMEcat-, METEL-, ELDAS-, DATANORM-, CSV- oder Excel-Preislisten hoch: Der Import läuft im Hintergrund.', 'Téléversez des tarifs BMEcat, METEL, ELDAS, DATANORM, CSV ou Excel : l’import s’exécute en arrière-plan.'],
            'SUPCAT.UI.imports.new' => ['Nuova importazione', 'New import', 'Neuer Import', 'Nouvel import'],
            'SUPCAT.UI.imports.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'SUPCAT.UI.imports.all_statuses' => ['Tutti gli stati', 'All statuses', 'Alle Status', 'Tous les statuts'],
            'SUPCAT.UI.imports.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'SUPCAT.UI.imports.all_suppliers' => ['Tutti i fornitori', 'All suppliers', 'Alle Lieferanten', 'Tous les fournisseurs'],
            'SUPCAT.UI.imports.file' => ['File', 'File', 'Datei', 'Fichier'],
            'SUPCAT.UI.imports.format' => ['Formato', 'Format', 'Format', 'Format'],
            'SUPCAT.UI.imports.progress' => ['Avanzamento', 'Progress', 'Fortschritt', 'Progression'],
            'SUPCAT.UI.imports.inserted' => ['Nuovi', 'New', 'Neu', 'Nouveaux'],
            'SUPCAT.UI.imports.updated' => ['Aggiornati', 'Updated', 'Aktualisiert', 'Mis à jour'],
            'SUPCAT.UI.imports.errors' => ['Errori', 'Errors', 'Fehler', 'Erreurs'],
            'SUPCAT.UI.imports.created' => ['Caricato il', 'Uploaded', 'Hochgeladen', 'Téléversé le'],
            'SUPCAT.UI.imports.report' => ['Variazioni prezzo', 'Price changes', 'Preisänderungen', 'Variations de prix'],
            'SUPCAT.UI.imports.delete_confirm' => ['Eliminare l’importazione e il file caricato? Gli articoli restano nel catalogo.', 'Delete the import and its uploaded file? The articles stay in the catalogue.', 'Import und hochgeladene Datei löschen? Die Artikel bleiben im Katalog.', 'Supprimer l’import et le fichier téléversé ? Les articles restent dans le catalogue.'],
            'SUPCAT.UI.imports.deleted' => ['Importazione eliminata.', 'Import deleted.', 'Import gelöscht.', 'Import supprimé.'],
            'SUPCAT.UI.imports.errors_title' => ['Errori dell’importazione', 'Import errors', 'Importfehler', 'Erreurs d’import'],
            'SUPCAT.UI.imports.line' => ['Riga {line}', 'Line {line}', 'Zeile {line}', 'Ligne {line}'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function wizard(): array
    {
        return [
            'SUPCAT.UI.wizard.title' => ['Importazione guidata del listino', 'Price list import wizard', 'Assistent für den Preislisten-Import', 'Assistant d’import de tarif'],
            'SUPCAT.UI.wizard.step_source' => ['Fornitore e formato', 'Supplier and format', 'Lieferant und Format', 'Fournisseur et format'],
            'SUPCAT.UI.wizard.step_file' => ['File e colonne', 'File and columns', 'Datei und Spalten', 'Fichier et colonnes'],
            'SUPCAT.UI.wizard.step_progress' => ['Avanzamento', 'Progress', 'Fortschritt', 'Progression'],
            'SUPCAT.UI.wizard.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'SUPCAT.UI.wizard.format' => ['Formato del listino', 'Price list format', 'Format der Preisliste', 'Format du tarif'],
            'SUPCAT.UI.wizard.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'SUPCAT.UI.wizard.currency_auto' => ['Dal fornitore o dal file', 'From the supplier or the file', 'Vom Lieferanten oder aus der Datei', 'Du fournisseur ou du fichier'],
            'SUPCAT.UI.wizard.threshold' => ['Soglia di allerta aumenti (%)', 'Price increase alert threshold (%)', 'Warnschwelle für Preiserhöhungen (%)', 'Seuil d’alerte des hausses (%)'],
            'SUPCAT.UI.wizard.threshold_hint' => ['Gli aumenti di prezzo netto oltre la soglia vengono segnalati nel rapporto delle variazioni.', 'Net price increases above the threshold are flagged in the price change report.', 'Nettopreiserhöhungen über der Schwelle werden im Änderungsbericht markiert.', 'Les hausses de prix net au-delà du seuil sont signalées dans le rapport de variations.'],
            'SUPCAT.UI.wizard.drop' => ['Trascina qui il listino o fai clic per sceglierlo', 'Drop the price list here or click to choose it', 'Ziehen Sie die Preisliste hierher oder klicken Sie zur Auswahl', 'Déposez le tarif ici ou cliquez pour le choisir'],
            'SUPCAT.UI.wizard.drop_hint' => ['Sono supportati file molto grandi: vengono letti in streaming senza saturare la memoria.', 'Very large files are supported: they are streamed without filling the memory.', 'Sehr grosse Dateien werden unterstützt: Sie werden gestreamt, ohne den Speicher zu füllen.', 'Les fichiers très volumineux sont pris en charge : ils sont lus en flux sans saturer la mémoire.'],
            'SUPCAT.UI.wizard.charset' => ['Set di caratteri', 'Character set', 'Zeichensatz', 'Jeu de caractères'],
            'SUPCAT.UI.wizard.charset_auto' => ['Rilevamento automatico', 'Auto-detect', 'Automatisch erkennen', 'Détection automatique'],
            'SUPCAT.UI.wizard.mapper' => ['Mappatura delle colonne', 'Column mapping', 'Spaltenzuordnung', 'Correspondance des colonnes'],
            'SUPCAT.UI.wizard.mapper_hint' => ['Scrivi il titolo della colonna del file per ogni campo. Le colonne non indicate vengono riconosciute dai titoli standard.', 'Type the file column title for each field. Columns left empty are recognised by the standard titles.', 'Geben Sie für jedes Feld den Spaltentitel der Datei ein. Nicht angegebene Spalten werden an den Standardtiteln erkannt.', 'Saisissez le titre de colonne du fichier pour chaque champ. Les colonnes non indiquées sont reconnues par les titres standard.'],
            'SUPCAT.UI.wizard.start' => ['Avvia importazione', 'Start import', 'Import starten', 'Lancer l’import'],
            'SUPCAT.UI.wizard.rows' => ['{done} righe lette su {total}', '{done} rows read of {total}', '{done} von {total} Zeilen gelesen', '{done} lignes lues sur {total}'],
            'SUPCAT.UI.wizard.counts' => ['Nuovi {inserted}, aggiornati {updated}, saltati {skipped}, errori {errors}', 'New {inserted}, updated {updated}, skipped {skipped}, errors {errors}', 'Neu {inserted}, aktualisiert {updated}, übersprungen {skipped}, Fehler {errors}', 'Nouveaux {inserted}, mis à jour {updated}, ignorés {skipped}, erreurs {errors}'],
            'SUPCAT.UI.wizard.open_report' => ['Apri il rapporto delle variazioni di prezzo', 'Open the price change report', 'Preisänderungsbericht öffnen', 'Ouvrir le rapport de variations de prix'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function discounts(): array
    {
        return [
            'SUPCAT.UI.discounts.subtitle' => ['Famiglie di sconto, produttori e gruppi merceologici con sconti a cascata S1, S2, S3.', 'Discount families, manufacturers and merchandise groups with cascading discounts S1, S2, S3.', 'Rabattfamilien, Hersteller und Warengruppen mit Kaskadenrabatten S1, S2, S3.', 'Familles de remises, fabricants et groupes de marchandises avec remises en cascade S1, S2, S3.'],
            'SUPCAT.UI.discounts.import_metel' => ['Importa file sconti METEL', 'Import METEL discount file', 'METEL-Rabattdatei importieren', 'Importer le fichier de remises METEL'],
            'SUPCAT.UI.discounts.import_started' => ['File caricato: gli sconti vengono importati e gli articoli ricalcolati in background.', 'File uploaded: the discounts are imported and the articles priced again in the background.', 'Datei hochgeladen: Die Rabatte werden importiert und die Artikel im Hintergrund neu bewertet.', 'Fichier téléversé : les remises sont importées et les articles recalculés en arrière-plan.'],
            'SUPCAT.UI.discounts.new' => ['Nuova regola', 'New rule', 'Neue Regel', 'Nouvelle règle'],
            'SUPCAT.UI.discounts.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'SUPCAT.UI.discounts.choose_supplier' => ['Scegli un fornitore', 'Choose a supplier', 'Lieferant wählen', 'Choisissez un fournisseur'],
            'SUPCAT.UI.discounts.rule_type' => ['Tipo di regola', 'Rule type', 'Regeltyp', 'Type de règle'],
            'SUPCAT.UI.discounts.all_types' => ['Tutti i tipi', 'All types', 'Alle Typen', 'Tous les types'],
            'SUPCAT.UI.discounts.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'SUPCAT.UI.discounts.code' => ['Codice', 'Code', 'Code', 'Code'],
            'SUPCAT.UI.discounts.net_override' => ['Prezzo netto fisso', 'Fixed net price', 'Fester Nettopreis', 'Prix net fixe'],
            'SUPCAT.UI.discounts.multiplier' => ['Unità di prezzo', 'Price unit', 'Preiseinheit', 'Unité de prix'],
            'SUPCAT.UI.discounts.valid_from' => ['Valido dal', 'Valid from', 'Gültig ab', 'Valable du'],
            'SUPCAT.UI.discounts.valid_until' => ['Valido fino al', 'Valid until', 'Gültig bis', 'Valable jusqu’au'],
            'SUPCAT.UI.discounts.saved' => ['Regola salvata: gli articoli del fornitore vengono ricalcolati.', 'Rule saved: the supplier articles are being priced again.', 'Regel gespeichert: Die Artikel des Lieferanten werden neu bewertet.', 'Règle enregistrée : les articles du fournisseur sont recalculés.'],
            'SUPCAT.UI.discounts.deleted' => ['Regola eliminata.', 'Rule deleted.', 'Regel gelöscht.', 'Règle supprimée.'],
            'SUPCAT.UI.discounts.delete_confirm' => ['Eliminare la regola di sconto?', 'Delete the discount rule?', 'Rabattregel löschen?', 'Supprimer la règle de remise ?'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function comparison(): array
    {
        return [
            'SUPCAT.UI.comparison.subtitle' => ['Confronta tutti i fornitori sugli stessi materiali e genera gli ordini d’acquisto in bozza.', 'Compare all suppliers on the same materials and generate the draft purchase orders.', 'Vergleichen Sie alle Lieferanten für dieselben Materialien und erzeugen Sie Bestellentwürfe.', 'Comparez tous les fournisseurs sur les mêmes matériaux et générez les commandes d’achat en brouillon.'],
            'SUPCAT.UI.comparison.tab_search' => ['Dal catalogo', 'From the catalogue', 'Aus dem Katalog', 'Depuis le catalogue'],
            'SUPCAT.UI.comparison.tab_paste' => ['Incolla un elenco', 'Paste a list', 'Liste einfügen', 'Coller une liste'],
            'SUPCAT.UI.comparison.tab_documents' => ['Da preventivo, distinta o richiesta', 'From a quote, bill of materials or request', 'Aus Angebot, Stückliste oder Anforderung', 'Depuis un devis, une nomenclature ou une demande'],
            'SUPCAT.UI.comparison.search_placeholder' => ['Cerca un articolo del catalogo da aggiungere', 'Search a catalogue article to add', 'Katalogartikel zum Hinzufügen suchen', 'Rechercher un article du catalogue à ajouter'],
            'SUPCAT.UI.comparison.paste_placeholder' => ['Una riga per materiale: EAN o codice produttore; quantità', 'One line per material: EAN or manufacturer code; quantity', 'Eine Zeile pro Material: EAN oder Herstellernummer; Menge', 'Une ligne par matériau : EAN ou référence fabricant ; quantité'],
            'SUPCAT.UI.comparison.paste_add' => ['Aggiungi le righe', 'Add the lines', 'Zeilen hinzufügen', 'Ajouter les lignes'],
            'SUPCAT.UI.comparison.quote_id' => ['ID del preventivo', 'Quote ID', 'Angebots-ID', 'ID du devis'],
            'SUPCAT.UI.comparison.bom_id' => ['ID della distinta base', 'Bill of materials ID', 'Stücklisten-ID', 'ID de la nomenclature'],
            'SUPCAT.UI.comparison.request_id' => ['ID della richiesta d’acquisto', 'Purchase requisition ID', 'Bestellanforderungs-ID', 'ID de la demande d’achat'],
            'SUPCAT.UI.comparison.multiplier' => ['Quantità della distinta', 'Bill of materials quantity', 'Stücklistenmenge', 'Quantité de la nomenclature'],
            'SUPCAT.UI.comparison.documents_hint' => ['Incolla l’ID del documento: le righe con prodotto vengono confrontate in base a EAN e codice.', 'Paste the document ID: the lines with a product are compared by EAN and code.', 'Fügen Sie die Dokument-ID ein: Zeilen mit Produkt werden über EAN und Nummer verglichen.', 'Collez l’ID du document : les lignes avec produit sont comparées par EAN et référence.'],
            'SUPCAT.UI.comparison.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'SUPCAT.UI.comparison.max_lead' => ['Consegna max (gg)', 'Max lead time (d)', 'Max. Lieferzeit (Tg.)', 'Délai max (j)'],
            'SUPCAT.UI.comparison.evaluate' => ['Confronta i fornitori', 'Compare suppliers', 'Lieferanten vergleichen', 'Comparer les fournisseurs'],
            'SUPCAT.UI.comparison.clear' => ['Svuota', 'Clear', 'Leeren', 'Vider'],
            'SUPCAT.UI.comparison.warning' => ['Attenzione: {detail}', 'Warning: {detail}', 'Achtung: {detail}', 'Attention : {detail}'],
            'SUPCAT.UI.comparison.unmatched' => ['Nessuna offerta utilizzabile per le righe: {lines}', 'No usable offer for the lines: {lines}', 'Kein verwendbares Angebot für die Zeilen: {lines}', 'Aucune offre exploitable pour les lignes : {lines}'],
            'SUPCAT.UI.comparison.savings_list' => ['Risparmio sul listino', 'Savings vs list price', 'Ersparnis gegenüber Liste', 'Économie sur le catalogue'],
            'SUPCAT.UI.comparison.savings_single' => ['Risparmio sul fornitore unico', 'Savings vs single supplier', 'Ersparnis gegenüber einem Lieferanten', 'Économie sur le fournisseur unique'],
            'SUPCAT.UI.comparison.longest_lead' => ['Consegna più lunga: {count} gg', 'Longest lead time: {count} d', 'Längste Lieferzeit: {count} Tg.', 'Délai le plus long : {count} j'],
            'SUPCAT.UI.comparison.uncovered' => ['{count} righe fuori dal fornitore', '{count} lines outside the supplier', '{count} Zeilen ausserhalb des Lieferanten', '{count} lignes hors du fournisseur'],
            'SUPCAT.UI.comparison.material' => ['Materiale', 'Material', 'Material', 'Matériau'],
            'SUPCAT.UI.comparison.line_total' => ['Totale riga', 'Line total', 'Zeilensumme', 'Total ligne'],
            'SUPCAT.UI.comparison.moq_warning' => ['Q.tà minima: ordine di {quantity}', 'MOQ: order {quantity}', 'Mindestmenge: Bestellung von {quantity}', 'Quantité minimale : commande de {quantity}'],
            'SUPCAT.UI.comparison.best_price' => ['Miglior prezzo', 'Best price', 'Bester Preis', 'Meilleur prix'],
            'SUPCAT.UI.comparison.too_slow' => ['Troppo lento', 'Too slow', 'Zu langsam', 'Trop long'],
            'SUPCAT.UI.comparison.create_orders' => ['Genera gli ordini d’acquisto in bozza', 'Generate draft purchase orders', 'Bestellentwürfe erzeugen', 'Générer les commandes d’achat en brouillon'],
            'SUPCAT.UI.comparison.orders_created' => ['{count} ordini d’acquisto in bozza creati', '{count} draft purchase orders created', '{count} Bestellentwürfe erstellt', '{count} commandes d’achat en brouillon créées'],
            'SUPCAT.UI.comparison.orders_ready' => ['Gli articoli sono stati promossi a prodotti e gli ordini sono pronti per la revisione.', 'The articles were promoted to products and the orders are ready for review.', 'Die Artikel wurden zu Produkten übernommen, die Bestellungen sind zur Prüfung bereit.', 'Les articles ont été promus en produits et les commandes sont prêtes à être révisées.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function diffs(): array
    {
        return [
            'SUPCAT.UI.diffs.subtitle' => ['Aumenti e riduzioni di prezzo trovati a ogni importazione, con l’impatto su preventivi e distinte.', 'Price increases and decreases found by every import, with the impact on quotes and bills of materials.', 'Bei jedem Import gefundene Preiserhöhungen und -senkungen mit Auswirkung auf Angebote und Stücklisten.', 'Hausses et baisses de prix trouvées à chaque import, avec l’impact sur les devis et nomenclatures.'],
            'SUPCAT.UI.diffs.banner' => ['{items} articoli in {reports} importazioni superano la soglia di aumento.', '{items} articles in {reports} imports exceed the increase threshold.', '{items} Artikel in {reports} Importen überschreiten die Erhöhungsschwelle.', '{items} articles dans {reports} imports dépassent le seuil de hausse.'],
            'SUPCAT.UI.diffs.banner_hint' => ['Apri un rapporto per proteggere il margine dei prodotti già promossi.', 'Open a report to protect the margin of the products already promoted.', 'Öffnen Sie einen Bericht, um die Marge der bereits übernommenen Produkte zu schützen.', 'Ouvrez un rapport pour protéger la marge des produits déjà promus.'],
            'SUPCAT.UI.diffs.compared' => ['Confrontati', 'Compared', 'Verglichen', 'Comparés'],
            'SUPCAT.UI.diffs.changed' => ['Variati', 'Changed', 'Geändert', 'Modifiés'],
            'SUPCAT.UI.diffs.above' => ['Oltre soglia', 'Above threshold', 'Über Schwelle', 'Au-delà du seuil'],
            'SUPCAT.UI.diffs.new' => ['Nuovi', 'New', 'Neu', 'Nouveaux'],
            'SUPCAT.UI.diffs.promoted' => ['Prodotti coinvolti', 'Products affected', 'Betroffene Produkte', 'Produits concernés'],
            'SUPCAT.UI.diffs.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'SUPCAT.UI.diffs.summary' => ['{changed} articoli variati, {above} oltre la soglia del {threshold}%.', '{changed} articles changed, {above} above the {threshold}% threshold.', '{changed} Artikel geändert, {above} über der Schwelle von {threshold}%.', '{changed} articles modifiés, {above} au-delà du seuil de {threshold}%.'],
            'SUPCAT.UI.diffs.only_alerts' => ['Solo aumenti oltre soglia', 'Only increases above threshold', 'Nur Erhöhungen über der Schwelle', 'Uniquement les hausses au-delà du seuil'],
            'SUPCAT.UI.diffs.only_promoted' => ['Solo prodotti promossi', 'Only promoted products', 'Nur übernommene Produkte', 'Uniquement les produits promus'],
            'SUPCAT.UI.diffs.min_delta' => ['Variazione minima (%)', 'Minimum change (%)', 'Mindeständerung (%)', 'Variation minimale (%)'],
            'SUPCAT.UI.diffs.select_all' => ['Seleziona tutti i prodotti ricalcolabili', 'Select all recalculable products', 'Alle neu berechenbaren Produkte auswählen', 'Sélectionner tous les produits recalculables'],
            'SUPCAT.UI.diffs.old_net' => ['Netto precedente', 'Previous net', 'Bisheriger Nettopreis', 'Net précédent'],
            'SUPCAT.UI.diffs.new_net' => ['Netto nuovo', 'New net', 'Neuer Nettopreis', 'Nouveau net'],
            'SUPCAT.UI.diffs.increase' => ['Variazione', 'Change', 'Änderung', 'Variation'],
            'SUPCAT.UI.diffs.quotes' => ['Preventivi', 'Quotes', 'Angebote', 'Devis'],
            'SUPCAT.UI.diffs.boms' => ['Distinte', 'Bills of materials', 'Stücklisten', 'Nomenclatures'],
            'SUPCAT.UI.diffs.margin_now' => ['Margine attuale', 'Current margin', 'Aktuelle Marge', 'Marge actuelle'],
            'SUPCAT.UI.diffs.margin_projected' => ['Margine se invariato', 'Margin if unchanged', 'Marge bei unverändertem Preis', 'Marge si inchangé'],
            'SUPCAT.UI.diffs.recalculate' => ['Ricalcola i prezzi di vendita per mantenere il margine', 'Recalculate sales prices to preserve margin', 'Verkaufspreise zum Erhalt der Marge neu berechnen', 'Recalculer les prix de vente pour préserver la marge'],
            'SUPCAT.UI.diffs.modal_title' => ['Ricalcolo dei prezzi di vendita', 'Sales price recalculation', 'Neuberechnung der Verkaufspreise', 'Recalcul des prix de vente'],
            'SUPCAT.UI.diffs.modal_ok' => ['Ricalcola', 'Recalculate', 'Neu berechnen', 'Recalculer'],
            'SUPCAT.UI.diffs.modal_body' => ['{count} prodotti selezionati: il costo diventa il nuovo prezzo netto e il prezzo di vendita segue la regola scelta.', '{count} products selected: the cost becomes the new net price and the sale price follows the chosen rule.', '{count} Produkte ausgewählt: Die Kosten werden zum neuen Nettopreis, der Verkaufspreis folgt der gewählten Regel.', '{count} produits sélectionnés : le coût devient le nouveau prix net et le prix de vente suit la règle choisie.'],
            'SUPCAT.UI.diffs.mode_margin' => ['Mantieni il margine percentuale (e il ricarico)', 'Preserve the margin percentage (and the markup)', 'Margenprozentsatz (und Aufschlag) erhalten', 'Préserver le pourcentage de marge (et la majoration)'],
            'SUPCAT.UI.diffs.mode_amount' => ['Mantieni il margine in valore assoluto', 'Preserve the absolute margin amount', 'Absoluten Margenbetrag erhalten', 'Préserver le montant absolu de la marge'],
            'SUPCAT.UI.diffs.update_quotes' => ['Aggiorna anche i preventivi in bozza', 'Also update the draft quotes', 'Auch die Angebotsentwürfe aktualisieren', 'Mettre aussi à jour les devis brouillons'],
            'SUPCAT.UI.diffs.recalculated' => ['{count} prezzi di vendita ricalcolati, {quotes} preventivi aggiornati, {skipped} saltati.', '{count} sales prices recalculated, {quotes} quotes updated, {skipped} skipped.', '{count} Verkaufspreise neu berechnet, {quotes} Angebote aktualisiert, {skipped} übersprungen.', '{count} prix de vente recalculés, {quotes} devis mis à jour, {skipped} ignorés.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function picker(): array
    {
        return [
            'SUPCAT.UI.picker.open' => ['Cerca nel catalogo fornitori', 'Search the supplier catalogue', 'Im Lieferantenkatalog suchen', 'Rechercher dans le catalogue fournisseurs'],
            'SUPCAT.UI.picker.title' => ['Catalogo virtuale dei fornitori', 'Virtual supplier catalogue', 'Virtueller Lieferantenkatalog', 'Catalogue virtuel des fournisseurs'],
            'SUPCAT.UI.picker.promote' => ['Promuovi e usa', 'Promote and use', 'Übernehmen und verwenden', 'Promouvoir et utiliser'],
            'SUPCAT.UI.picker.use' => ['Usa', 'Use', 'Verwenden', 'Utiliser'],
        ];
    }

    /**
     * Field names of the column mapper of the import wizard (SUPCAT.UI.field.<column>).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'SUPCAT.UI.field.supplier_sku' => ['Codice articolo fornitore', 'Supplier article code', 'Lieferantenartikelnummer', 'Référence article fournisseur'],
            'SUPCAT.UI.field.manufacturer_code' => ['Codice produttore (MPN)', 'Manufacturer code (MPN)', 'Herstellernummer (MPN)', 'Référence fabricant (MPN)'],
            'SUPCAT.UI.field.manufacturer_name' => ['Produttore', 'Manufacturer', 'Hersteller', 'Fabricant'],
            'SUPCAT.UI.field.ean_gtin' => ['EAN / GTIN', 'EAN / GTIN', 'EAN / GTIN', 'EAN / GTIN'],
            'SUPCAT.UI.field.short_description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'SUPCAT.UI.field.list_price' => ['Prezzo di listino', 'List price', 'Listenpreis', 'Prix catalogue'],
            'SUPCAT.UI.field.price_unit_multiplier' => ['Unità di prezzo (1, 100, 1000)', 'Price unit (1, 100, 1000)', 'Preiseinheit (1, 100, 1000)', 'Unité de prix (1, 100, 1000)'],
            'SUPCAT.UI.field.discount_family_code' => ['Famiglia di sconto', 'Discount family', 'Rabattgruppe', 'Famille de remise'],
            'SUPCAT.UI.field.discount_1' => ['Sconto 1', 'Discount 1', 'Rabatt 1', 'Remise 1'],
            'SUPCAT.UI.field.discount_2' => ['Sconto 2', 'Discount 2', 'Rabatt 2', 'Remise 2'],
            'SUPCAT.UI.field.discount_3' => ['Sconto 3', 'Discount 3', 'Rabatt 3', 'Remise 3'],
            'SUPCAT.UI.field.net_price' => ['Prezzo netto', 'Net price', 'Nettopreis', 'Prix net'],
            'SUPCAT.UI.field.moq' => ['Quantità minima', 'Minimum order quantity', 'Mindestbestellmenge', 'Quantité minimale de commande'],
            'SUPCAT.UI.field.lead_time_days' => ['Giorni di consegna', 'Lead time days', 'Lieferzeit in Tagen', 'Délai en jours'],
            'SUPCAT.UI.field.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'SUPCAT.UI.field.vat_rate' => ['Aliquota IVA', 'VAT rate', 'MwSt-Satz', 'Taux de TVA'],
            'SUPCAT.UI.field.merchandise_group_code' => ['Gruppo merceologico', 'Merchandise group', 'Warengruppe', 'Groupe de marchandises'],
            'SUPCAT.UI.field.etim_class_code' => ['Classe ETIM', 'ETIM class', 'ETIM-Klasse', 'Classe ETIM'],
        ];
    }

    /**
     * Error codes of the importer: the row errors kept in the import log and the stable codes of the API (SUPCAT.ERR.<code>).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'SUPCAT.ERR.file_unreadable' => ['Il file non può essere letto.', 'The file cannot be read.', 'Die Datei kann nicht gelesen werden.', 'Le fichier ne peut pas être lu.'],
            'SUPCAT.ERR.supplier_not_found' => ['Fornitore non trovato.', 'Supplier not found.', 'Lieferant nicht gefunden.', 'Fournisseur introuvable.'],
            'SUPCAT.ERR.import_in_progress' => ['L’importazione è ancora in corso.', 'The import is still running.', 'Der Import läuft noch.', 'L’import est encore en cours.'],
            'SUPCAT.ERR.format_not_resolved' => ['Formato del listino non riconosciuto.', 'Price list format not recognised.', 'Format der Preisliste nicht erkannt.', 'Format du tarif non reconnu.'],
            'SUPCAT.ERR.invalid_xml' => ['XML non valido.', 'Invalid XML.', 'Ungültiges XML.', 'XML invalide.'],
            'SUPCAT.ERR.missing_sku_column' => ['Manca la colonna del codice articolo.', 'The article code column is missing.', 'Die Spalte der Artikelnummer fehlt.', 'La colonne de la référence article est absente.'],
            'SUPCAT.ERR.missing_price_column' => ['Manca la colonna del prezzo.', 'The price column is missing.', 'Die Preisspalte fehlt.', 'La colonne du prix est absente.'],
            'SUPCAT.ERR.item_not_found' => ['Articolo non trovato.', 'Article not found.', 'Artikel nicht gefunden.', 'Article introuvable.'],
            'SUPCAT.ERR.source_not_found' => ['Documento di origine non trovato.', 'Source document not found.', 'Quelldokument nicht gefunden.', 'Document source introuvable.'],
            'SUPCAT.ERR.no_material_lines' => ['Nessuna riga materiale.', 'No material lines.', 'Keine Materialzeilen.', 'Aucune ligne de matériel.'],
            'SUPCAT.ERR.exchange_rate_missing' => ['Tasso di cambio mancante.', 'Exchange rate missing.', 'Wechselkurs fehlt.', 'Taux de change manquant.'],
            'SUPCAT.ERR.missing_supplier_aid' => ['Codice articolo fornitore mancante.', 'Supplier article code missing.', 'Lieferantenartikelnummer fehlt.', 'Référence article fournisseur manquante.'],
            'SUPCAT.ERR.missing_price' => ['Prezzo mancante.', 'Price missing.', 'Preis fehlt.', 'Prix manquant.'],
            'SUPCAT.ERR.invalid_price' => ['Prezzo non valido.', 'Invalid price.', 'Ungültiger Preis.', 'Prix invalide.'],
            'SUPCAT.ERR.negative_price' => ['Prezzo negativo.', 'Negative price.', 'Negativer Preis.', 'Prix négatif.'],
            'SUPCAT.ERR.missing_product_code' => ['Codice prodotto mancante.', 'Product code missing.', 'Produktnummer fehlt.', 'Référence produit manquante.'],
            'SUPCAT.ERR.missing_supplier_sku' => ['Codice articolo mancante.', 'Article code missing.', 'Artikelnummer fehlt.', 'Référence article manquante.'],
            'SUPCAT.ERR.missing_article_number' => ['Numero articolo mancante.', 'Article number missing.', 'Artikelnummer fehlt.', 'Numéro d’article manquant.'],
            'SUPCAT.ERR.invalid_price_record' => ['Record prezzo non valido.', 'Invalid price record.', 'Ungültiger Preissatz.', 'Enregistrement de prix invalide.'],
            'SUPCAT.ERR.invalid_discount_record' => ['Record sconto non valido.', 'Invalid discount record.', 'Ungültiger Rabattsatz.', 'Enregistrement de remise invalide.'],
            'SUPCAT.ERR.discount_out_of_range' => ['Sconto fuori dall’intervallo 0-100.', 'Discount outside the 0-100 range.', 'Rabatt ausserhalb von 0-100.', 'Remise hors de la plage 0-100.'],
        ];
    }
}
