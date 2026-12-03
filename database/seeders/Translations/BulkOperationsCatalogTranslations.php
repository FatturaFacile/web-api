<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Catalog texts of the bulk import / export / data quality engine (issue 279): the entity and field labels (also the headers of the downloadable
 * templates), duplicate keys, normalizers, quality rules, operation statuses, template hints, error report columns and the issue messages the
 * API returns (preview, error report, merge, rollback). The interface texts of the screens are in BulkOperationsUiFrontendTranslations.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH. Technical acronyms
 * (CSV, XLSX, IBAN, QR-IBAN, UID, IVA, P.IVA, SDI, PEC, INPS, HS) stay untranslated. Placeholders are written {name}. The group of every key
 * is BULK, which the engine reads at run time (BulkMessages), so tenants can override a text.
 */
final class BulkOperationsCatalogTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::entities(),
            self::fields(),
            self::dedupeKeys(),
            self::normalizers(),
            self::rules(),
            self::enumerations(),
            self::template(),
            self::issues(),
            self::requestIssues(),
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
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function entities(): array
    {
        return [
            'BULK.ENTITY.customers' => ['Clienti', 'Customers', 'Kunden', 'Clients'],
            'BULK.ENTITY.suppliers' => ['Fornitori', 'Suppliers', 'Lieferanten', 'Fournisseurs'],
            'BULK.ENTITY.products' => ['Prodotti e servizi', 'Products and services', 'Produkte und Dienstleistungen', 'Produits et services'],
            'BULK.ENTITY.product_categories' => ['Categorie prodotto', 'Product categories', 'Produktkategorien', 'Catégories de produits'],
            'BULK.ENTITY.chart_of_accounts' => ['Piano dei conti', 'Chart of accounts', 'Kontenplan', 'Plan comptable'],
            'BULK.ENTITY.vat_codes' => ['Aliquote e codici IVA', 'Tax rates and VAT codes', 'Steuersätze und MWST-Codes', 'Taux et codes TVA'],
            'BULK.ENTITY.payment_terms' => ['Condizioni di pagamento', 'Payment terms', 'Zahlungsbedingungen', 'Conditions de paiement'],
            'BULK.ENTITY.warehouses' => ['Magazzini', 'Warehouses', 'Lager', 'Entrepôts'],
            'BULK.ENTITY.employees' => ['Dipendenti', 'Employees', 'Mitarbeitende', 'Employés'],
            'BULK.ENTITY.assets' => ['Cespiti', 'Fixed assets', 'Anlagegüter', 'Immobilisations'],
            'BULK.ENTITY.invoices' => ['Fatture e documenti', 'Invoices and documents', 'Rechnungen und Belege', 'Factures et documents'],
            'BULK.ENTITY.journal_entries' => ['Scritture contabili', 'Journal entries', 'Buchungssätze', 'Écritures comptables'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'BULK.FIELD.company_name' => ['Ragione sociale', 'Company name', 'Firmenname', 'Raison sociale'],
            'BULK.FIELD.first_name' => ['Nome', 'First name', 'Vorname', 'Prénom'],
            'BULK.FIELD.last_name' => ['Cognome', 'Last name', 'Nachname', 'Nom de famille'],
            'BULK.FIELD.email' => ['E-mail', 'Email', 'E-Mail', 'E-mail'],
            'BULK.FIELD.phone' => ['Telefono', 'Phone', 'Telefon', 'Téléphone'],
            'BULK.FIELD.country' => ['Paese', 'Country', 'Land', 'Pays'],
            'BULK.FIELD.vat_number' => ['P.IVA / numero IVA', 'VAT number', 'MWST-Nummer', 'Numéro de TVA'],
            'BULK.FIELD.uid_number' => ['Numero IDI / UID', 'UID number', 'UID-Nummer', 'Numéro IDE / UID'],
            'BULK.FIELD.fiscal_code' => ['Codice fiscale', 'Fiscal code', 'Steuernummer', 'Code fiscal'],
            'BULK.FIELD.sdi_code' => ['Codice SDI', 'SDI code', 'SDI-Code', 'Code SDI'],
            'BULK.FIELD.pec' => ['PEC', 'PEC', 'PEC', 'PEC'],
            'BULK.FIELD.iban' => ['IBAN', 'IBAN', 'IBAN', 'IBAN'],
            'BULK.FIELD.qr_iban' => ['QR-IBAN', 'QR-IBAN', 'QR-IBAN', 'QR-IBAN'],
            'BULK.FIELD.payment_terms_days' => ['Giorni di pagamento', 'Payment days', 'Zahlungsfrist (Tage)', 'Délai de paiement (jours)'],
            'BULK.FIELD.payment_term_code' => ['Codice condizione di pagamento', 'Payment term code', 'Code der Zahlungsbedingung', 'Code de la condition de paiement'],
            'BULK.FIELD.sku' => ['Codice articolo (SKU)', 'Item code (SKU)', 'Artikelnummer (SKU)', 'Code article (SKU)'],
            'BULK.FIELD.barcode' => ['Codice a barre', 'Barcode', 'Barcode', 'Code-barres'],
            'BULK.FIELD.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'BULK.FIELD.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'BULK.FIELD.unit_measure' => ['Unità di misura', 'Unit of measure', 'Masseinheit', 'Unité de mesure'],
            'BULK.FIELD.cost_price' => ['Prezzo di costo', 'Cost price', 'Einstandspreis', 'Prix de revient'],
            'BULK.FIELD.sale_price' => ['Prezzo di vendita', 'Sale price', 'Verkaufspreis', 'Prix de vente'],
            'BULK.FIELD.tax_rate' => ['Aliquota IVA %', 'VAT rate %', 'MWST-Satz %', 'Taux de TVA %'],
            'BULK.FIELD.hs_code' => ['Codice HS', 'HS code', 'HS-Code', 'Code SH'],
            'BULK.FIELD.track_inventory' => ['Gestione scorte', 'Track inventory', 'Bestandsführung', 'Gestion des stocks'],
            'BULK.FIELD.is_active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'BULK.FIELD.min_stock' => ['Scorta minima', 'Minimum stock', 'Mindestbestand', 'Stock minimum'],
            'BULK.FIELD.country_of_origin' => ['Paese di origine', 'Country of origin', 'Ursprungsland', 'Pays d’origine'],
            'BULK.FIELD.net_weight_kg' => ['Peso netto (kg)', 'Net weight (kg)', 'Nettogewicht (kg)', 'Poids net (kg)'],
            'BULK.FIELD.gross_weight_kg' => ['Peso lordo (kg)', 'Gross weight (kg)', 'Bruttogewicht (kg)', 'Poids brut (kg)'],
            'BULK.FIELD.category_name' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'BULK.FIELD.parent_name' => ['Categoria padre', 'Parent category', 'Übergeordnete Kategorie', 'Catégorie parente'],
            'BULK.FIELD.code' => ['Codice', 'Code', 'Code', 'Code'],
            'BULK.FIELD.type' => ['Tipo', 'Type', 'Typ', 'Type'],
            'BULK.FIELD.standard' => ['Standard contabile', 'Accounting standard', 'Rechnungslegungsstandard', 'Norme comptable'],
            'BULK.FIELD.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'BULK.FIELD.is_postable' => ['Movimentabile', 'Postable', 'Bebuchbar', 'Imputable'],
            'BULK.FIELD.parent_code' => ['Codice conto padre', 'Parent account code', 'Code des übergeordneten Kontos', 'Code du compte parent'],
            'BULK.FIELD.country_iso' => ['Paese (ISO)', 'Country (ISO)', 'Land (ISO)', 'Pays (ISO)'],
            'BULK.FIELD.rate' => ['Aliquota %', 'Rate %', 'Satz %', 'Taux %'],
            'BULK.FIELD.nature' => ['Natura', 'Nature', 'Natur', 'Nature'],
            'BULK.FIELD.is_split_payment' => ['Scissione dei pagamenti', 'Split payment', 'Split Payment', 'Paiement scindé'],
            'BULK.FIELD.is_reverse_charge' => ['Inversione contabile', 'Reverse charge', 'Reverse Charge', 'Autoliquidation'],
            'BULK.FIELD.days' => ['Giorni', 'Days', 'Tage', 'Jours'],
            'BULK.FIELD.end_of_month' => ['Fine mese', 'End of month', 'Monatsende', 'Fin de mois'],
            'BULK.FIELD.discount_percent' => ['Sconto %', 'Discount %', 'Skonto %', 'Escompte %'],
            'BULK.FIELD.discount_days' => ['Giorni di sconto', 'Discount days', 'Skontotage', 'Jours d’escompte'],
            'BULK.FIELD.address' => ['Indirizzo', 'Address', 'Adresse', 'Adresse'],
            'BULK.FIELD.city' => ['Città', 'City', 'Ort', 'Ville'],
            'BULK.FIELD.postal_code' => ['CAP / NPA', 'Postal code', 'PLZ', 'Code postal / NPA'],
            'BULK.FIELD.user_email' => ['E-mail dell’utente', 'User email', 'E-Mail der Benutzerin / des Benutzers', 'E-mail de l’utilisateur'],
            'BULK.FIELD.job_title' => ['Qualifica', 'Job title', 'Funktion', 'Fonction'],
            'BULK.FIELD.department' => ['Reparto', 'Department', 'Abteilung', 'Département'],
            'BULK.FIELD.hire_date' => ['Data di assunzione', 'Hire date', 'Eintrittsdatum', 'Date d’embauche'],
            'BULK.FIELD.termination_date' => ['Data di cessazione', 'Termination date', 'Austrittsdatum', 'Date de fin de contrat'],
            'BULK.FIELD.base_salary' => ['Retribuzione base', 'Base salary', 'Grundlohn', 'Salaire de base'],
            'BULK.FIELD.inps_code' => ['Matricola INPS', 'INPS code', 'INPS-Nummer', 'Matricule INPS'],
            'BULK.FIELD.is_cross_border_commuter' => ['Frontaliere', 'Cross-border commuter', 'Grenzgänger', 'Frontalier'],
            'BULK.FIELD.asset_number' => ['Numero cespite', 'Asset number', 'Anlagennummer', 'Numéro d’immobilisation'],
            'BULK.FIELD.serial_number' => ['Numero di serie', 'Serial number', 'Seriennummer', 'Numéro de série'],
            'BULK.FIELD.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'BULK.FIELD.acquisition_date' => ['Data di acquisto', 'Acquisition date', 'Anschaffungsdatum', 'Date d’acquisition'],
            'BULK.FIELD.acquisition_cost' => ['Costo di acquisto', 'Acquisition cost', 'Anschaffungskosten', 'Coût d’acquisition'],
            'BULK.FIELD.carrying_amount' => ['Valore residuo', 'Carrying amount', 'Buchwert', 'Valeur comptable'],
            'BULK.FIELD.useful_life_years' => ['Vita utile (anni)', 'Useful life (years)', 'Nutzungsdauer (Jahre)', 'Durée d’utilité (années)'],
            'BULK.FIELD.invoice_number' => ['Numero documento', 'Document number', 'Belegnummer', 'Numéro de document'],
            'BULK.FIELD.invoice_type' => ['Tipo documento', 'Document type', 'Belegart', 'Type de document'],
            'BULK.FIELD.date' => ['Data', 'Date', 'Datum', 'Date'],
            'BULK.FIELD.due_date' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'BULK.FIELD.total_net' => ['Imponibile', 'Net total', 'Nettobetrag', 'Total net'],
            'BULK.FIELD.total_tax' => ['Imposta', 'Tax total', 'Steuerbetrag', 'Total de la taxe'],
            'BULK.FIELD.total_gross' => ['Totale documento', 'Gross total', 'Bruttobetrag', 'Total brut'],
            'BULK.FIELD.payment_status' => ['Stato pagamento', 'Payment status', 'Zahlungsstatus', 'Statut de paiement'],
            'BULK.FIELD.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'BULK.FIELD.entry_number' => ['Numero scrittura', 'Entry number', 'Buchungsnummer', 'Numéro d’écriture'],
            'BULK.FIELD.posting_date' => ['Data di registrazione', 'Posting date', 'Buchungsdatum', 'Date de comptabilisation'],
            'BULK.FIELD.document_date' => ['Data documento', 'Document date', 'Belegdatum', 'Date du document'],
            'BULK.FIELD.journal_type' => ['Tipo di giornale', 'Journal type', 'Journaltyp', 'Type de journal'],
            'BULK.FIELD.total_amount' => ['Importo totale', 'Total amount', 'Gesamtbetrag', 'Montant total'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dedupeKeys(): array
    {
        return [
            'BULK.DEDUPE.vat_number' => ['Partita IVA / numero IVA', 'VAT number', 'MWST-Nummer', 'Numéro de TVA'],
            'BULK.DEDUPE.fiscal_code' => ['Codice fiscale', 'Fiscal code', 'Steuernummer', 'Code fiscal'],
            'BULK.DEDUPE.uid_number' => ['Numero IDI / UID', 'UID number', 'UID-Nummer', 'Numéro IDE / UID'],
            'BULK.DEDUPE.email' => ['E-mail', 'Email', 'E-Mail', 'E-mail'],
            'BULK.DEDUPE.name_country' => ['Ragione sociale + paese', 'Company name + country', 'Firmenname + Land', 'Raison sociale + pays'],
            'BULK.DEDUPE.sku' => ['Codice articolo (SKU)', 'Item code (SKU)', 'Artikelnummer (SKU)', 'Code article (SKU)'],
            'BULK.DEDUPE.barcode' => ['Codice a barre', 'Barcode', 'Barcode', 'Code-barres'],
            'BULK.DEDUPE.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'BULK.DEDUPE.code' => ['Codice', 'Code', 'Code', 'Code'],
            'BULK.DEDUPE.code_country' => ['Codice + paese', 'Code + country', 'Code + Land', 'Code + pays'],
            'BULK.DEDUPE.user_email' => ['E-mail dell’utente', 'User email', 'E-Mail der Benutzerin / des Benutzers', 'E-mail de l’utilisateur'],
            'BULK.DEDUPE.asset_number' => ['Numero cespite', 'Asset number', 'Anlagennummer', 'Numéro d’immobilisation'],
            'BULK.DEDUPE.invoice_number' => ['Numero documento', 'Document number', 'Belegnummer', 'Numéro de document'],
            'BULK.DEDUPE.entry_number' => ['Numero scrittura', 'Entry number', 'Buchungsnummer', 'Numéro d’écriture'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function normalizers(): array
    {
        return [
            'BULK.NORM.trim' => ['Rimuovi spazi iniziali e finali', 'Trim leading and trailing spaces', 'Führende und nachfolgende Leerzeichen entfernen', 'Supprimer les espaces au début et à la fin'],
            'BULK.NORM.collapse_spaces' => ['Riduci gli spazi multipli', 'Collapse repeated spaces', 'Mehrfache Leerzeichen zusammenfassen', 'Réduire les espaces multiples'],
            'BULK.NORM.title_case_names' => ['Maiuscola iniziale per nomi e città', 'Capitalise names and cities', 'Namen und Orte gross schreiben', 'Majuscule initiale pour noms et villes'],
            'BULK.NORM.uppercase_codes' => ['Codici paese e valuta in maiuscolo', 'Upper-case country and currency codes', 'Länder- und Währungscodes in Grossbuchstaben', 'Codes pays et devise en majuscules'],
            'BULK.NORM.lowercase_email' => ['E-mail in minuscolo', 'Lower-case e-mail addresses', 'E-Mail-Adressen in Kleinbuchstaben', 'Adresses e-mail en minuscules'],
            'BULK.NORM.iban' => ['Formatta IBAN e QR-IBAN', 'Format IBAN and QR-IBAN', 'IBAN und QR-IBAN formatieren', 'Formater IBAN et QR-IBAN'],
            'BULK.NORM.vat' => ['Normalizza P.IVA e UID svizzero', 'Normalise Italian VAT and Swiss UID', 'Italienische MWST und Schweizer UID normalisieren', 'Normaliser la TVA italienne et l’IDE suisse'],
            'BULK.NORM.fiscal_code' => ['Normalizza il codice fiscale', 'Normalise the fiscal code', 'Steuernummer normalisieren', 'Normaliser le code fiscal'],
            'BULK.NORM.phone' => ['Normalizza i numeri di telefono', 'Normalise phone numbers', 'Telefonnummern normalisieren', 'Normaliser les numéros de téléphone'],
            'BULK.NORM.postal_code' => ['Normalizza CAP e NPA', 'Normalise postal codes (CAP / NPA)', 'Postleitzahlen (CAP / NPA) normalisieren', 'Normaliser les codes postaux (CAP / NPA)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function rules(): array
    {
        return [
            'BULK.RULE.invalid_iban' => ['IBAN con checksum errato', 'IBAN with an invalid checksum', 'IBAN mit ungültiger Prüfsumme', 'IBAN avec une somme de contrôle invalide'],
            'BULK.RULE.invalid_vat' => ['P.IVA o UID non valido', 'Invalid VAT or UID number', 'Ungültige MWST- oder UID-Nummer', 'Numéro de TVA ou d’IDE invalide'],
            'BULK.RULE.invalid_fiscal_code' => ['Codice fiscale non valido', 'Invalid fiscal code', 'Ungültige Steuernummer', 'Code fiscal invalide'],
            'BULK.RULE.invalid_phone' => ['Numero di telefono non valido', 'Invalid phone number', 'Ungültige Telefonnummer', 'Numéro de téléphone invalide'],
            'BULK.RULE.invalid_postal_code' => ['CAP o NPA non valido', 'Invalid postal code', 'Ungültige Postleitzahl', 'Code postal invalide'],
            'BULK.RULE.missing_fiscal_identifier' => ['Dati fiscali obbligatori mancanti', 'Missing mandatory fiscal identifier', 'Fehlende Pflicht-Steuerangaben', 'Identifiant fiscal obligatoire manquant'],
            'BULK.RULE.orphan_reference' => ['Riferimento a un record inesistente', 'Reference to a missing record', 'Verweis auf einen fehlenden Datensatz', 'Référence à un enregistrement inexistant'],
            'BULK.RULE.price_outlier' => ['Prezzo anomalo', 'Outlier price', 'Auffälliger Preis', 'Prix aberrant'],
            'BULK.RULE.quantity_outlier' => ['Quantità anomala', 'Outlier quantity', 'Auffällige Menge', 'Quantité aberrante'],
            'BULK.RULE.required' => ['Campo obbligatorio vuoto', 'Empty mandatory field', 'Leeres Pflichtfeld', 'Champ obligatoire vide'],
            'BULK.RULE.dedupe_vat_number' => ['Duplicati per P.IVA', 'Duplicates by VAT number', 'Duplikate nach MWST-Nummer', 'Doublons par numéro de TVA'],
            'BULK.RULE.dedupe_fiscal_code' => ['Duplicati per codice fiscale', 'Duplicates by fiscal code', 'Duplikate nach Steuernummer', 'Doublons par code fiscal'],
            'BULK.RULE.dedupe_uid_number' => ['Duplicati per UID', 'Duplicates by UID', 'Duplikate nach UID', 'Doublons par IDE'],
            'BULK.RULE.dedupe_email' => ['Duplicati per e-mail', 'Duplicates by email', 'Duplikate nach E-Mail', 'Doublons par e-mail'],
            'BULK.RULE.dedupe_name_country' => ['Duplicati per ragione sociale e paese', 'Duplicates by company name and country', 'Duplikate nach Firmenname und Land', 'Doublons par raison sociale et pays'],
            'BULK.RULE.dedupe_sku' => ['Duplicati per SKU', 'Duplicates by SKU', 'Duplikate nach SKU', 'Doublons par SKU'],
            'BULK.RULE.dedupe_barcode' => ['Duplicati per codice a barre', 'Duplicates by barcode', 'Duplikate nach Barcode', 'Doublons par code-barres'],
            'BULK.RULE.dedupe_name' => ['Duplicati per nome', 'Duplicates by name', 'Duplikate nach Name', 'Doublons par nom'],
            'BULK.RULE.dedupe_code' => ['Duplicati per codice', 'Duplicates by code', 'Duplikate nach Code', 'Doublons par code'],
            'BULK.RULE.dedupe_code_country' => ['Duplicati per codice e paese', 'Duplicates by code and country', 'Duplikate nach Code und Land', 'Doublons par code et pays'],
            'BULK.RULE.dedupe_user_email' => ['Duplicati per utente', 'Duplicates by user', 'Duplikate nach Benutzer', 'Doublons par utilisateur'],
            'BULK.RULE.dedupe_asset_number' => ['Duplicati per numero cespite', 'Duplicates by asset number', 'Duplikate nach Anlagennummer', 'Doublons par numéro d’immobilisation'],
            'BULK.RULE.dedupe_invoice_number' => ['Duplicati per numero documento', 'Duplicates by document number', 'Duplikate nach Belegnummer', 'Doublons par numéro de document'],
            'BULK.RULE.dedupe_entry_number' => ['Duplicati per numero scrittura', 'Duplicates by entry number', 'Duplikate nach Buchungsnummer', 'Doublons par numéro d’écriture'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return [
            'BULK.STATUS.pending' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'BULK.STATUS.validating' => ['In validazione', 'Validating', 'Wird geprüft', 'Validation en cours'],
            'BULK.STATUS.processing' => ['In elaborazione', 'Processing', 'In Bearbeitung', 'En cours de traitement'],
            'BULK.STATUS.completed' => ['Completata', 'Completed', 'Abgeschlossen', 'Terminée'],
            'BULK.STATUS.failed' => ['Fallita', 'Failed', 'Fehlgeschlagen', 'Échouée'],
            'BULK.STATUS.rolled_back' => ['Annullata (rollback)', 'Rolled back', 'Rückgängig gemacht', 'Annulée (rollback)'],
            'BULK.TYPE.import' => ['Import', 'Import', 'Import', 'Import'],
            'BULK.TYPE.export' => ['Export', 'Export', 'Export', 'Export'],
            'BULK.TYPE.bulk_update' => ['Aggiornamento massivo', 'Bulk update', 'Massenänderung', 'Mise à jour en masse'],
            'BULK.TYPE.merge' => ['Unione duplicati', 'Duplicate merge', 'Duplikate zusammenführen', 'Fusion de doublons'],
            'BULK.STRATEGY.skip' => ['Salta i duplicati', 'Skip duplicates', 'Duplikate überspringen', 'Ignorer les doublons'],
            'BULK.STRATEGY.update_existing' => ['Aggiorna il record esistente', 'Update the existing record', 'Bestehenden Datensatz aktualisieren', 'Mettre à jour l’enregistrement existant'],
            'BULK.STRATEGY.create_duplicate' => ['Crea comunque il duplicato', 'Create the duplicate anyway', 'Duplikat trotzdem anlegen', 'Créer quand même le doublon'],
            'BULK.STRATEGY.flag_for_review' => ['Segnala per revisione', 'Flag for review', 'Zur Prüfung markieren', 'Signaler pour vérification'],
            'BULK.UPDATEMODE.merge_non_empty' => ['Unisci solo i valori non vuoti', 'Merge non-empty values only', 'Nur nicht leere Werte übernehmen', 'Fusionner uniquement les valeurs non vides'],
            'BULK.UPDATEMODE.overwrite' => ['Sovrascrivi tutti i valori', 'Overwrite all values', 'Alle Werte überschreiben', 'Écraser toutes les valeurs'],
            'BULK.UPDATEMODE.set' => ['Imposta valore', 'Set value', 'Wert setzen', 'Définir la valeur'],
            'BULK.UPDATEMODE.clear' => ['Svuota il campo', 'Clear the field', 'Feld leeren', 'Vider le champ'],
            'BULK.UPDATEMODE.increase_percent' => ['Aumenta di una percentuale', 'Increase by a percentage', 'Um Prozent erhöhen', 'Augmenter d’un pourcentage'],
            'BULK.UPDATEMODE.decrease_percent' => ['Riduci di una percentuale', 'Decrease by a percentage', 'Um Prozent senken', 'Diminuer d’un pourcentage'],
            'BULK.UPDATEMODE.increase_amount' => ['Aumenta di un importo fisso', 'Increase by a fixed amount', 'Um einen Festbetrag erhöhen', 'Augmenter d’un montant fixe'],
            'BULK.UPDATEMODE.decrease_amount' => ['Riduci di un importo fisso', 'Decrease by a fixed amount', 'Um einen Festbetrag senken', 'Diminuer d’un montant fixe'],
            'BULK.TYPE_FIELD.string' => ['testo', 'text', 'Text', 'texte'],
            'BULK.TYPE_FIELD.integer' => ['numero intero', 'whole number', 'Ganzzahl', 'nombre entier'],
            'BULK.TYPE_FIELD.decimal' => ['numero decimale', 'decimal number', 'Dezimalzahl', 'nombre décimal'],
            'BULK.TYPE_FIELD.boolean' => ['sì/no', 'yes/no', 'ja/nein', 'oui/non'],
            'BULK.TYPE_FIELD.date' => ['data (AAAA-MM-GG)', 'date (YYYY-MM-DD)', 'Datum (JJJJ-MM-TT)', 'date (AAAA-MM-JJ)'],
            'BULK.TYPE_FIELD.enum' => ['valore da elenco', 'value from a list', 'Wert aus einer Liste', 'valeur d’une liste'],
            'BULK.TYPE_FIELD.email' => ['indirizzo e-mail', 'email address', 'E-Mail-Adresse', 'adresse e-mail'],
            'BULK.TYPE_FIELD.iban' => ['IBAN', 'IBAN', 'IBAN', 'IBAN'],
            'BULK.TYPE_FIELD.vat' => ['P.IVA / UID', 'VAT / UID number', 'MWST- / UID-Nummer', 'numéro de TVA / IDE'],
            'BULK.TYPE_FIELD.fiscal_code' => ['codice fiscale', 'fiscal code', 'Steuernummer', 'code fiscal'],
            'BULK.TYPE_FIELD.phone' => ['telefono', 'phone number', 'Telefonnummer', 'numéro de téléphone'],
            'BULK.TYPE_FIELD.postal_code' => ['CAP / NPA', 'postal code', 'Postleitzahl', 'code postal'],
            'BULK.TYPE_FIELD.lookup' => ['riferimento (nome o codice esistente)', 'reference (existing name or code)', 'Verweis (bestehender Name oder Code)', 'référence (nom ou code existant)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function template(): array
    {
        return [
            'BULK.TEMPLATE.sheet_data' => ['Dati', 'Data', 'Daten', 'Données'],
            'BULK.TEMPLATE.sheet_instructions' => ['Istruzioni', 'Instructions', 'Anleitung', 'Instructions'],
            'BULK.TEMPLATE.note' => [
                'Compila il foglio «Dati». La prima riga contiene i suggerimenti e l’ultima l’esempio: entrambe iniziano con # e vengono ignorate in fase di import.',
                'Fill in the “Data” sheet. The first row holds the hints and the last one the example: both start with # and are ignored on import.',
                'Füllen Sie das Blatt «Daten» aus. Die erste Zeile enthält die Hinweise, die letzte das Beispiel: beide beginnen mit # und werden beim Import ignoriert.',
                'Remplissez la feuille « Données ». La première ligne contient les indications et la dernière l’exemple : toutes deux commencent par # et sont ignorées à l’import.',
            ],
            'BULK.TEMPLATE.col_field' => ['Campo', 'Field', 'Feld', 'Champ'],
            'BULK.TEMPLATE.col_label' => ['Intestazione', 'Header', 'Kopfzeile', 'En-tête'],
            'BULK.TEMPLATE.col_type' => ['Tipo di dato', 'Data type', 'Datentyp', 'Type de donnée'],
            'BULK.TEMPLATE.col_required' => ['Obbligatorio', 'Required', 'Pflichtfeld', 'Obligatoire'],
            'BULK.TEMPLATE.col_values' => ['Valori ammessi', 'Accepted values', 'Zulässige Werte', 'Valeurs acceptées'],
            'BULK.TEMPLATE.col_example' => ['Esempio', 'Example', 'Beispiel', 'Exemple'],
            'BULK.TEMPLATE.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'BULK.TEMPLATE.no' => ['No', 'No', 'Nein', 'Non'],
            'BULK.TEMPLATE.required' => ['obbligatorio', 'required', 'Pflicht', 'obligatoire'],
            'BULK.TEMPLATE.optional' => ['facoltativo', 'optional', 'optional', 'facultatif'],
            'BULK.TEMPLATE.max_length' => ['max {max} caratteri', 'max {max} characters', 'max. {max} Zeichen', 'max {max} caractères'],
            'BULK.TEMPLATE.values' => ['valori: {values}', 'values: {values}', 'Werte: {values}', 'valeurs : {values}'],
            'BULK.REPORT.row_number' => ['Riga del file', 'File row', 'Zeile in der Datei', 'Ligne du fichier'],
            'BULK.REPORT.failing_columns' => ['Colonne in errore', 'Failing columns', 'Fehlerhafte Spalten', 'Colonnes en erreur'],
            'BULK.REPORT.error_messages' => ['Messaggi di errore', 'Error messages', 'Fehlermeldungen', 'Messages d’erreur'],
        ];
    }

    /**
     * Issues raised while validating rows (preview, dry-run, import, bulk update).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function issues(): array
    {
        return [
            'BULK.ERR.required' => ['Il campo è obbligatorio.', 'The field is required.', 'Das Feld ist ein Pflichtfeld.', 'Le champ est obligatoire.'],
            'BULK.ERR.too_long' => ['Il valore supera la lunghezza massima di {max} caratteri.', 'The value is longer than the maximum of {max} characters.', 'Der Wert überschreitet die maximale Länge von {max} Zeichen.', 'La valeur dépasse la longueur maximale de {max} caractères.'],
            'BULK.ERR.invalid_number' => ['Il valore non è un numero valido.', 'The value is not a valid number.', 'Der Wert ist keine gültige Zahl.', 'La valeur n’est pas un nombre valide.'],
            'BULK.ERR.out_of_range' => ['Il valore è fuori dall’intervallo consentito.', 'The value is outside the allowed range.', 'Der Wert liegt ausserhalb des zulässigen Bereichs.', 'La valeur est en dehors de la plage autorisée.'],
            'BULK.ERR.invalid_boolean' => ['Il valore deve essere sì/no (true/false, 1/0).', 'The value must be yes/no (true/false, 1/0).', 'Der Wert muss ja/nein sein (true/false, 1/0).', 'La valeur doit être oui/non (true/false, 1/0).'],
            'BULK.ERR.invalid_date' => ['La data non è valida: usa AAAA-MM-GG o GG.MM.AAAA.', 'The date is not valid: use YYYY-MM-DD or DD.MM.YYYY.', 'Das Datum ist ungültig: verwenden Sie JJJJ-MM-TT oder TT.MM.JJJJ.', 'La date n’est pas valide : utilisez AAAA-MM-JJ ou JJ.MM.AAAA.'],
            'BULK.ERR.invalid_enum' => ['Valore non ammesso. Valori consentiti: {values}.', 'Value not allowed. Accepted values: {values}.', 'Wert nicht zulässig. Zulässige Werte: {values}.', 'Valeur non autorisée. Valeurs acceptées : {values}.'],
            'BULK.ERR.invalid_email' => ['L’indirizzo e-mail non è valido.', 'The email address is not valid.', 'Die E-Mail-Adresse ist ungültig.', 'L’adresse e-mail n’est pas valide.'],
            'BULK.ERR.invalid_iban' => ['L’IBAN non è valido (checksum errato).', 'The IBAN is not valid (wrong checksum).', 'Die IBAN ist ungültig (falsche Prüfsumme).', 'L’IBAN n’est pas valide (somme de contrôle erronée).'],
            'BULK.ERR.invalid_vat' => ['La partita IVA o il numero UID non è valido.', 'The VAT or UID number is not valid.', 'Die MWST- oder UID-Nummer ist ungültig.', 'Le numéro de TVA ou d’IDE n’est pas valide.'],
            'BULK.ERR.invalid_fiscal_code' => ['Il codice fiscale non è valido.', 'The fiscal code is not valid.', 'Die Steuernummer ist ungültig.', 'Le code fiscal n’est pas valide.'],
            'BULK.ERR.invalid_phone' => ['Il numero di telefono non è valido.', 'The phone number is not valid.', 'Die Telefonnummer ist ungültig.', 'Le numéro de téléphone n’est pas valide.'],
            'BULK.ERR.invalid_postal_code' => ['Il CAP o NPA non è valido per il paese indicato.', 'The postal code is not valid for the country.', 'Die Postleitzahl ist für das Land ungültig.', 'Le code postal n’est pas valide pour ce pays.'],
            'BULK.ERR.missing_fiscal_identifier' => ['Manca ogni identificativo fiscale (P.IVA, codice fiscale o UID).', 'No fiscal identifier is given (VAT, fiscal code or UID).', 'Es fehlt jede Steuerkennung (MWST, Steuernummer oder UID).', 'Aucun identifiant fiscal n’est indiqué (TVA, code fiscal ou IDE).'],
            'BULK.ERR.missing_identity' => ['Indica almeno uno tra: {fields}.', 'Provide at least one of: {fields}.', 'Geben Sie mindestens eines an: {fields}.', 'Indiquez au moins un des champs : {fields}.'],
            'BULK.ERR.orphan_reference' => ['Nessun record corrisponde al riferimento «{value}».', 'No record matches the reference “{value}”.', 'Kein Datensatz entspricht dem Verweis «{value}».', 'Aucun enregistrement ne correspond à la référence « {value} ».'],
            'BULK.ERR.price_outlier' => ['Prezzo anomalo: controlla prezzo di vendita ({sale}) e di costo ({cost}).', 'Outlier price: check the sale price ({sale}) and the cost price ({cost}).', 'Auffälliger Preis: prüfen Sie Verkaufspreis ({sale}) und Einstandspreis ({cost}).', 'Prix aberrant : vérifiez le prix de vente ({sale}) et le prix de revient ({cost}).'],
            'BULK.ERR.quantity_outlier' => ['Quantità anomala ({value}).', 'Outlier quantity ({value}).', 'Auffällige Menge ({value}).', 'Quantité aberrante ({value}).'],
            'BULK.ERR.write_failed' => ['Il record non è stato salvato: {reason}', 'The record could not be saved: {reason}', 'Der Datensatz konnte nicht gespeichert werden: {reason}', 'L’enregistrement n’a pas pu être sauvegardé : {reason}'],
        ];
    }

    /**
     * Problems of the request itself (the file, the options, the state of the operation).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function requestIssues(): array
    {
        return [
            'BULK.ERR.entity_not_importable' => ['Questa entità non supporta l’import.', 'This entity does not support import.', 'Diese Entität unterstützt keinen Import.', 'Cette entité ne prend pas en charge l’import.'],
            'BULK.ERR.entity_not_exportable' => ['Questa entità non supporta l’export.', 'This entity does not support export.', 'Diese Entität unterstützt keinen Export.', 'Cette entité ne prend pas en charge l’export.'],
            'BULK.ERR.entity_not_updatable' => ['Questa entità non supporta gli aggiornamenti massivi.', 'This entity does not support bulk updates.', 'Diese Entität unterstützt keine Massenänderungen.', 'Cette entité ne prend pas en charge les mises à jour en masse.'],
            'BULK.ERR.unsupported_file' => ['Formato del file non supportato: usa CSV o XLSX.', 'Unsupported file format: use CSV or XLSX.', 'Nicht unterstütztes Dateiformat: verwenden Sie CSV oder XLSX.', 'Format de fichier non pris en charge : utilisez CSV ou XLSX.'],
            'BULK.ERR.unreadable_file' => ['Il file non può essere letto: controlla formato, delimitatore e codifica.', 'The file cannot be read: check the format, delimiter and encoding.', 'Die Datei kann nicht gelesen werden: prüfen Sie Format, Trennzeichen und Zeichenkodierung.', 'Le fichier ne peut pas être lu : vérifiez le format, le séparateur et l’encodage.'],
            'BULK.ERR.empty_file' => ['Il file non contiene righe da importare.', 'The file contains no rows to import.', 'Die Datei enthält keine zu importierenden Zeilen.', 'Le fichier ne contient aucune ligne à importer.'],
            'BULK.ERR.not_an_import' => ['L’operazione non è un import.', 'The operation is not an import.', 'Der Vorgang ist kein Import.', 'L’opération n’est pas un import.'],
            'BULK.ERR.import_not_pending' => ['L’import è già stato avviato.', 'The import has already been started.', 'Der Import wurde bereits gestartet.', 'L’import a déjà été lancé.'],
            'BULK.ERR.unknown_dedupe_key' => ['Chiave di deduplica sconosciuta.', 'Unknown deduplication key.', 'Unbekannter Deduplizierungsschlüssel.', 'Clé de déduplication inconnue.'],
            'BULK.ERR.unknown_field' => ['Campo sconosciuto o non utilizzabile: {field}.', 'Unknown or unusable field: {field}.', 'Unbekanntes oder nicht verwendbares Feld: {field}.', 'Champ inconnu ou inutilisable : {field}.'],
            'BULK.ERR.duplicate_mapping' => ['Lo stesso campo è associato a più colonne.', 'The same field is mapped to several columns.', 'Dasselbe Feld ist mehreren Spalten zugeordnet.', 'Le même champ est associé à plusieurs colonnes.'],
            'BULK.ERR.mapping_incomplete' => ['Mappatura incompleta: associa i campi obbligatori ({fields}).', 'Incomplete mapping: map the required fields ({fields}).', 'Unvollständige Zuordnung: ordnen Sie die Pflichtfelder zu ({fields}).', 'Association incomplète : associez les champs obligatoires ({fields}).'],
            'BULK.ERR.review_already_resolved' => ['Il duplicato è già stato risolto.', 'The duplicate has already been resolved.', 'Das Duplikat wurde bereits bearbeitet.', 'Le doublon a déjà été traité.'],
            'BULK.ERR.operation_not_completed' => ['L’operazione non è completata.', 'The operation is not completed.', 'Der Vorgang ist nicht abgeschlossen.', 'L’opération n’est pas terminée.'],
            'BULK.ERR.empty_selection' => ['Seleziona dei record o imposta almeno un filtro.', 'Select records or set at least one filter.', 'Wählen Sie Datensätze aus oder setzen Sie mindestens einen Filter.', 'Sélectionnez des enregistrements ou définissez au moins un filtre.'],
            'BULK.ERR.no_changes' => ['Indica almeno una modifica.', 'Provide at least one change.', 'Geben Sie mindestens eine Änderung an.', 'Indiquez au moins une modification.'],
            'BULK.ERR.field_not_updatable' => ['Il campo {field} non è modificabile in massa.', 'The field {field} cannot be changed in bulk.', 'Das Feld {field} kann nicht in Masse geändert werden.', 'Le champ {field} ne peut pas être modifié en masse.'],
            'BULK.ERR.invalid_mode' => ['La modalità di modifica non è valida per il campo {field}.', 'The change mode is not valid for the field {field}.', 'Der Änderungsmodus ist für das Feld {field} ungültig.', 'Le mode de modification n’est pas valide pour le champ {field}.'],
            'BULK.ERR.cannot_clear_required' => ['Il campo obbligatorio {field} non può essere svuotato.', 'The required field {field} cannot be cleared.', 'Das Pflichtfeld {field} kann nicht geleert werden.', 'Le champ obligatoire {field} ne peut pas être vidé.'],
            'BULK.ERR.unknown_rule' => ['Regola di qualità dati sconosciuta: {rule}.', 'Unknown data quality rule: {rule}.', 'Unbekannte Datenqualitätsregel: {rule}.', 'Règle de qualité des données inconnue : {rule}.'],
            'BULK.ERR.no_duplicates_selected' => ['Seleziona almeno un record duplicato da unire.', 'Select at least one duplicate record to merge.', 'Wählen Sie mindestens einen zusammenzuführenden Datensatz aus.', 'Sélectionnez au moins un doublon à fusionner.'],
            'BULK.ERR.records_not_found' => ['Uno o più record non sono stati trovati.', 'One or more records were not found.', 'Ein oder mehrere Datensätze wurden nicht gefunden.', 'Un ou plusieurs enregistrements sont introuvables.'],
            'BULK.ERR.merge_failed' => ['Unione non riuscita: nessuna modifica è stata applicata.', 'The merge failed: no change was applied.', 'Zusammenführung fehlgeschlagen: es wurde nichts geändert.', 'La fusion a échoué : aucune modification n’a été appliquée.'],
            'BULK.ERR.not_reversible' => ['Questa operazione non può essere annullata.', 'This operation cannot be rolled back.', 'Dieser Vorgang kann nicht rückgängig gemacht werden.', 'Cette opération ne peut pas être annulée.'],
            'BULK.ERR.rollback_blocked' => ['Rollback bloccato: {count} record creati sono già usati da altri documenti. Nessuna modifica è stata applicata.', 'Rollback blocked: {count} created records are already used by other documents. Nothing was changed.', 'Rückgängigmachen blockiert: {count} angelegte Datensätze werden bereits von anderen Belegen verwendet. Es wurde nichts geändert.', 'Annulation bloquée : {count} enregistrements créés sont déjà utilisés par d’autres documents. Rien n’a été modifié.'],
        ];
    }
}
