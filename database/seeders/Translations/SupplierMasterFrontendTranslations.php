<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * UI strings of the supplier master, qualification and vendor rating (Mod 043 / issue #339): the registry, the master data
 * form (CH / IT), certifications, ESG onboarding, rating, purchase order eligibility and settings (supplier_master.*), plus
 * their menu and page titles. Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text
 * de-CH and the French text fr-CH. Legal acronyms (SDI, PEC, AVS/AHV, SUVA, UID, MWST, IVA, QR-IBAN, P.IVA, CF, VIES,
 * Zefix, DURC, DUVRI, ISO) stay untranslated. Placeholders: `{name}` is filled by the frontend, `{{name}}` by the API.
 */
final class SupplierMasterFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(self::screens(), self::masterData(), self::compliance(), self::enums(), self::esg(), self::codes());
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function screens(): array
    {
        return [
            'NAV.SUPPLIER_MASTER' => ['Anagrafica fornitori', 'Supplier master', 'Lieferantenstamm', 'Fiche fournisseurs'],
            'NAV.SUPPLIER_MASTER_SETTINGS' => ['Impostazioni rating fornitori', 'Vendor rating settings', 'Einstellungen Lieferantenbewertung', 'Paramètres de notation des fournisseurs'],
            'PAGE_TITLE.SUPPLIER_MASTER' => ['Anagrafica e qualifica fornitori', 'Supplier master and qualification', 'Lieferantenstamm und Qualifizierung', 'Fiche et qualification des fournisseurs'],
            'PAGE_TITLE.SUPPLIER_MASTER_DETAIL' => ['Scheda fornitore', 'Supplier record', 'Lieferantenakte', 'Dossier fournisseur'],
            'PAGE_TITLE.SUPPLIER_MASTER_SETTINGS' => ['Impostazioni di rating e blocco ordini', 'Rating and order block settings', 'Einstellungen für Bewertung und Bestellsperre', 'Paramètres de notation et de blocage des commandes'],

            'supplier_master.registry.title' => ['Anagrafica fornitori', 'Supplier registry', 'Lieferantenregister', 'Registre des fournisseurs'],
            'supplier_master.registry.subtitle' => ['Fornitori svizzeri e italiani con stato di qualifica, rating, certificati in scadenza e blocco ordini', 'Swiss and Italian suppliers with qualification status, rating, expiring certificates and order block', 'Schweizer und italienische Lieferanten mit Qualifikationsstatus, Rating, ablaufenden Zertifikaten und Bestellsperre', 'Fournisseurs suisses et italiens avec statut de qualification, notation, certificats arrivant à échéance et blocage des commandes'],
            'supplier_master.registry.openSuppliers' => ['Fornitori e qualifica', 'Suppliers and qualification', 'Lieferanten und Qualifizierung', 'Fournisseurs et qualification'],
            'supplier_master.registry.settings' => ['Impostazioni', 'Settings', 'Einstellungen', 'Paramètres'],
            'supplier_master.registry.export' => ['Esporta', 'Export', 'Exportieren', 'Exporter'],
            'supplier_master.registry.export.csv' => ['CSV', 'CSV', 'CSV', 'CSV'],
            'supplier_master.registry.export.xlsx' => ['Excel', 'Excel', 'Excel', 'Excel'],
            'supplier_master.registry.export.pdf' => ['PDF', 'PDF', 'PDF', 'PDF'],
            'supplier_master.registry.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'supplier_master.registry.search' => ['Cerca per nome, codice o partita IVA', 'Search by name, code or VAT number', 'Suche nach Name, Code oder Steuernummer', 'Rechercher par nom, code ou numéro de TVA'],
            'supplier_master.registry.allCountries' => ['Tutti i paesi', 'All countries', 'Alle Länder', 'Tous les pays'],
            'supplier_master.registry.allStatuses' => ['Tutti gli stati', 'All statuses', 'Alle Status', 'Tous les statuts'],
            'supplier_master.registry.allTiers' => ['Tutte le classi', 'All tiers', 'Alle Klassen', 'Toutes les classes'],
            'supplier_master.registry.quickFilters' => ['Filtri rapidi', 'Quick filters', 'Schnellfilter', 'Filtres rapides'],
            'supplier_master.registry.filter.expiring' => ['Certificati in scadenza', 'Expiring certificates', 'Ablaufende Zertifikate', 'Certificats arrivant à échéance'],
            'supplier_master.registry.filter.expired' => ['Certificati scaduti', 'Expired certificates', 'Abgelaufene Zertifikate', 'Certificats expirés'],
            'supplier_master.registry.filter.poBlocked' => ['Ordini bloccati', 'Orders blocked', 'Bestellungen gesperrt', 'Commandes bloquées'],
            'supplier_master.registry.clear' => ['Azzera filtri', 'Clear filters', 'Filter zurücksetzen', 'Réinitialiser les filtres'],
            'supplier_master.registry.loadError' => ['Impossibile caricare i fornitori', 'The suppliers could not be loaded', 'Die Lieferanten konnten nicht geladen werden', 'Impossible de charger les fournisseurs'],
            'supplier_master.registry.empty' => ['Nessun fornitore corrisponde ai filtri', 'No supplier matches the filters', 'Kein Lieferant entspricht den Filtern', 'Aucun fournisseur ne correspond aux filtres'],
            'supplier_master.registry.notRated' => ['Non valutato', 'Not rated', 'Nicht bewertet', 'Non noté'],
            'supplier_master.registry.expiredCount' => ['{count} scaduti', '{count} expired', '{count} abgelaufen', '{count} expirés'],
            'supplier_master.registry.expiringCount' => ['{count} in scadenza', '{count} expiring', '{count} laufen ab', '{count} arrivent à échéance'],
            'supplier_master.registry.col.code' => ['Codice', 'Code', 'Code', 'Code'],
            'supplier_master.registry.col.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'supplier_master.registry.col.country' => ['Paese', 'Country', 'Land', 'Pays'],
            'supplier_master.registry.col.type' => ['Tipo', 'Type', 'Typ', 'Type'],
            'supplier_master.registry.col.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'supplier_master.registry.col.rating' => ['Rating', 'Rating', 'Rating', 'Notation'],
            'supplier_master.registry.col.certifications' => ['Certificati', 'Certificates', 'Zertifikate', 'Certificats'],
            'supplier_master.registry.col.po' => ['Ordini', 'Orders', 'Bestellungen', 'Commandes'],
            'supplier_master.badge.poBlocked' => ['Ordini bloccati', 'Orders blocked', 'Bestellungen gesperrt', 'Commandes bloquées'],
            'supplier_master.badge.qrIban' => ['QR-IBAN', 'QR-IBAN', 'QR-IBAN', 'QR-IBAN'],

            'supplier_master.detail.title' => ['Scheda fornitore', 'Supplier record', 'Lieferantenakte', 'Dossier fournisseur'],
            'supplier_master.detail.back' => ['Torna all\'anagrafica', 'Back to the registry', 'Zurück zum Register', 'Retour au registre'],
            'supplier_master.detail.loadError' => ['Impossibile caricare il fornitore', 'The supplier could not be loaded', 'Der Lieferant konnte nicht geladen werden', 'Impossible de charger le fournisseur'],
            'supplier_master.tab.master' => ['Anagrafica', 'Master data', 'Stammdaten', 'Données de base'],
            'supplier_master.tab.certifications' => ['Certificazioni e conformità', 'Certifications and compliance', 'Zertifizierungen und Compliance', 'Certifications et conformité'],
            'supplier_master.tab.onboarding' => ['ESG e onboarding', 'ESG and onboarding', 'ESG und Onboarding', 'ESG et intégration'],
            'supplier_master.tab.rating' => ['Rating fornitore', 'Vendor rating', 'Lieferantenbewertung', 'Notation du fournisseur'],
            'supplier_master.forbidden' => ['Non hai i permessi per eseguire questa azione', 'You do not have permission to perform this action', 'Sie haben keine Berechtigung für diese Aktion', "Vous n'avez pas l'autorisation d'effectuer cette action"],

            'supplier_master.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'supplier_master.action.reset' => ['Annulla modifiche', 'Discard changes', 'Änderungen verwerfen', 'Annuler les modifications'],
            'supplier_master.action.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Supprimer'],
            'supplier_master.action.addAddress' => ['Aggiungi indirizzo', 'Add address', 'Adresse hinzufügen', 'Ajouter une adresse'],
            'supplier_master.action.addContact' => ['Aggiungi contatto', 'Add contact', 'Kontakt hinzufügen', 'Ajouter un contact'],

            'supplier_master.upload.tooLarge' => ['Il file supera i 25 MB', 'The file exceeds 25 MB', 'Die Datei überschreitet 25 MB', 'Le fichier dépasse 25 Mo'],
            'supplier_master.upload.failed' => ['Caricamento del file non riuscito', 'The file upload failed', 'Das Hochladen der Datei ist fehlgeschlagen', 'Le téléversement du fichier a échoué'],
            'supplier_master.upload.downloadFailed' => ['Download del file non riuscito', 'The file download failed', 'Das Herunterladen der Datei ist fehlgeschlagen', 'Le téléchargement du fichier a échoué'],

            'supplier_master.validation.required' => ['Campo obbligatorio', 'This field is required', 'Pflichtfeld', 'Champ obligatoire'],
            'supplier_master.validation.email' => ['Indirizzo e-mail non valido', 'Invalid e-mail address', 'Ungültige E-Mail-Adresse', 'Adresse e-mail non valide'],
            'supplier_master.validation.format' => ['Formato non valido', 'Invalid format', 'Ungültiges Format', 'Format non valide'],
            'supplier_master.validation.range' => ['Valore fuori intervallo', 'Value out of range', 'Wert ausserhalb des Bereichs', 'Valeur hors limites'],
            'supplier_master.validation.length' => ['Lunghezza non valida', 'Invalid length', 'Ungültige Länge', 'Longueur non valide'],
            'supplier_master.validation.expiryBeforeIssue' => ['La scadenza precede la data di emissione', 'The expiry date is before the issue date', 'Das Ablaufdatum liegt vor dem Ausstellungsdatum', "La date d'expiration précède la date d'émission"],
            'supplier_master.validation.uid_invalid' => ['Numero UID/IDE non valido (formato CHE-123.456.789)', 'Invalid UID number (format CHE-123.456.789)', 'Ungültige UID-Nummer (Format CHE-123.456.789)', 'Numéro IDE non valide (format CHE-123.456.789)'],
            'supplier_master.validation.iban_invalid' => ['IBAN non valido', 'Invalid IBAN', 'Ungültige IBAN', 'IBAN non valide'],
            'supplier_master.validation.partita_iva_invalid' => ['Partita IVA non valida', 'Invalid VAT number (P.IVA)', 'Ungültige Umsatzsteuernummer (P.IVA)', 'Numéro de TVA (P.IVA) non valide'],
            'supplier_master.validation.codice_fiscale_invalid' => ['Codice fiscale non valido', 'Invalid tax code (CF)', 'Ungültiger Steuercode (CF)', 'Code fiscal (CF) non valide'],
            'supplier_master.validation.sdi_code_invalid' => ['Codice SDI non valido (7 caratteri alfanumerici)', 'Invalid SDI code (7 alphanumeric characters)', 'Ungültiger SDI-Code (7 alphanumerische Zeichen)', 'Code SDI non valide (7 caractères alphanumériques)'],
            'supplier_master.validation.qr_reference_mismatch' => ['Il tipo di riferimento non corrisponde all\'IBAN: il QR-IBAN richiede il riferimento QR (QRR), l\'IBAN normale un riferimento creditore (SCOR) o nessuno', 'The reference type does not match the IBAN: a QR-IBAN needs a QR reference (QRR), a normal IBAN a creditor reference (SCOR) or none', 'Der Referenztyp passt nicht zur IBAN: eine QR-IBAN verlangt eine QR-Referenz (QRR), eine normale IBAN eine Gläubigerreferenz (SCOR) oder keine', "Le type de référence ne correspond pas à l'IBAN : un QR-IBAN exige une référence QR (QRR), un IBAN normal une référence créancier (SCOR) ou aucune"],

            'supplier_master.notification.expiryTitle' => ['Certificato in scadenza: {{supplier}}', 'Certificate expiring: {{supplier}}', 'Zertifikat läuft ab: {{supplier}}', 'Certificat arrivant à échéance : {{supplier}}'],
            'supplier_master.notification.expiryBody' => ['Il documento {{document}} del fornitore {{supplier}} scade il {{date}} (tra {{days}} giorni).', 'The document {{document}} of the supplier {{supplier}} expires on {{date}} (in {{days}} days).', 'Das Dokument {{document}} des Lieferanten {{supplier}} läuft am {{date}} ab (in {{days}} Tagen).', 'Le document {{document}} du fournisseur {{supplier}} expire le {{date}} (dans {{days}} jours).'],

            'supplier_master.settings.title' => ['Impostazioni di rating e blocco ordini', 'Rating and order block settings', 'Einstellungen für Bewertung und Bestellsperre', 'Paramètres de notation et de blocage des commandes'],
            'supplier_master.settings.subtitle' => ['Pesi del rating, soglie delle classi, blocco degli ordini e avvisi di scadenza', 'Rating weights, tier thresholds, order blocking and expiry alerts', 'Gewichte der Bewertung, Klassengrenzen, Bestellsperre und Ablaufwarnungen', "Pondérations de la notation, seuils des classes, blocage des commandes et alertes d'échéance"],
            'supplier_master.settings.error' => ['Impossibile completare l\'operazione', 'The operation could not be completed', 'Der Vorgang konnte nicht abgeschlossen werden', "L'opération n'a pas pu être effectuée"],
            'supplier_master.settings.saved' => ['Impostazioni salvate', 'Settings saved', 'Einstellungen gespeichert', 'Paramètres enregistrés'],
            'supplier_master.settings.recalculate' => ['Ricalcola tutti i rating', 'Recalculate all ratings', 'Alle Bewertungen neu berechnen', 'Recalculer toutes les notations'],
            'supplier_master.settings.recalculateConfirm' => ['Ricalcolare il rating di tutti i fornitori?', 'Recalculate the rating of all suppliers?', 'Die Bewertung aller Lieferanten neu berechnen?', 'Recalculer la notation de tous les fournisseurs ?'],
            'supplier_master.settings.recalculated' => ['Rating ricalcolati: {count} fornitori', 'Ratings recalculated: {count} suppliers', 'Bewertungen neu berechnet: {count} Lieferanten', 'Notations recalculées : {count} fournisseurs'],
            'supplier_master.settings.weights' => ['Pesi dei componenti (totale 100)', 'Component weights (total 100)', 'Gewichte der Komponenten (Summe 100)', 'Pondérations des composantes (total 100)'],
            'supplier_master.settings.weightsSum' => ['La somma dei pesi è {sum}: deve essere 100', 'The weights add up to {sum}: they must add up to 100', 'Die Gewichte ergeben {sum}: Die Summe muss 100 betragen', 'La somme des pondérations est {sum} : elle doit être égale à 100'],
            'supplier_master.settings.tiers' => ['Punteggio minimo e classi', 'Minimum score and tiers', 'Mindestpunktzahl und Klassen', 'Score minimal et classes'],
            'supplier_master.settings.minimumScore' => ['Punteggio minimo per ordinare', 'Minimum score to order', 'Mindestpunktzahl für Bestellungen', 'Score minimal pour commander'],
            'supplier_master.settings.tierA' => ['Soglia classe A (da)', 'Tier A threshold (from)', 'Schwelle Klasse A (ab)', 'Seuil classe A (à partir de)'],
            'supplier_master.settings.tierB' => ['Soglia classe B (da)', 'Tier B threshold (from)', 'Schwelle Klasse B (ab)', 'Seuil classe B (à partir de)'],
            'supplier_master.settings.tierC' => ['Soglia classe C (da)', 'Tier C threshold (from)', 'Schwelle Klasse C (ab)', 'Seuil classe C (à partir de)'],
            'supplier_master.settings.tiersOrder' => ['Le soglie devono essere decrescenti: A superiore a B, B superiore a C', 'The thresholds must descend: A above B, B above C', 'Die Schwellen müssen absteigen: A über B, B über C', 'Les seuils doivent être décroissants : A supérieur à B, B supérieur à C'],
            'supplier_master.settings.blocking' => ['Blocco degli ordini di acquisto', 'Purchase order blocking', 'Sperre von Einkaufsbestellungen', "Blocage des commandes d'achat"],
            'supplier_master.settings.modeCreate' => ['Modalità alla creazione', 'Mode at creation', 'Modus bei der Erstellung', 'Mode à la création'],
            'supplier_master.settings.modeApprove' => ['Modalità all\'approvazione', 'Mode at approval', 'Modus bei der Genehmigung', "Mode à l'approbation"],
            'supplier_master.settings.modeIssue' => ['Modalità all\'emissione', 'Mode at issue', 'Modus bei der Ausgabe', "Mode à l'émission"],
            'supplier_master.settings.modePayment' => ['Modalità al pagamento (certificati)', 'Mode at payment (certificates)', 'Modus bei der Zahlung (Zertifikate)', 'Mode au paiement (certificats)'],
            'supplier_master.settings.blockOnCertifications' => ['Blocca per certificati mancanti o scaduti', 'Block on missing or expired certificates', 'Sperren bei fehlenden oder abgelaufenen Zertifikaten', 'Bloquer en cas de certificats manquants ou expirés'],
            'supplier_master.settings.blockOnRating' => ['Blocca per rating sotto il minimo', 'Block on rating below the minimum', 'Sperren bei Rating unter dem Minimum', 'Bloquer en cas de notation sous le minimum'],
            'supplier_master.settings.blockOnStatus' => ['Blocca fornitori sospesi o in blacklist', 'Block suspended or blacklisted suppliers', 'Gesperrte oder auf der Blacklist stehende Lieferanten sperren', 'Bloquer les fournisseurs suspendus ou sur liste noire'],
            'supplier_master.settings.alerts' => ['Avvisi di scadenza dei certificati', 'Certificate expiry alerts', 'Ablaufwarnungen für Zertifikate', "Alertes d'échéance des certificats"],
            'supplier_master.settings.alertDaysHint' => ['Giorni prima della scadenza in cui inviare l\'avviso (0 = il giorno stesso)', 'Days before expiry on which the alert is sent (0 = on the day)', 'Tage vor Ablauf, an denen die Warnung gesendet wird (0 = am Tag selbst)', "Jours avant l'échéance auxquels l'alerte est envoyée (0 = le jour même)"],
            'supplier_master.settings.alertDay' => ['Giorni prima della scadenza', 'Days before expiry', 'Tage vor Ablauf', "Jours avant l'échéance"],
            'supplier_master.settings.addAlertDay' => ['Aggiungi avviso', 'Add alert', 'Warnung hinzufügen', 'Ajouter une alerte'],
            'supplier_master.settings.otif' => ['Tolleranze OTIF e periodo di valutazione', 'OTIF tolerances and evaluation period', 'OTIF-Toleranzen und Bewertungszeitraum', "Tolérances OTIF et période d'évaluation"],
            'supplier_master.settings.toleranceDays' => ['Tolleranza consegna (giorni)', 'Delivery tolerance (days)', 'Liefertoleranz (Tage)', 'Tolérance de livraison (jours)'],
            'supplier_master.settings.tolerancePercent' => ['Tolleranza quantità (%)', 'Quantity tolerance (%)', 'Mengentoleranz (%)', 'Tolérance de quantité (%)'],
            'supplier_master.settings.evaluationMonths' => ['Mesi di valutazione', 'Evaluation months', 'Bewertungsmonate', "Mois d'évaluation"],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function masterData(): array
    {
        return [
            'supplier_master.section.general' => ['Dati generali', 'General data', 'Allgemeine Daten', 'Données générales'],
            'supplier_master.section.switzerland' => ['Dati svizzeri', 'Swiss data', 'Schweizer Daten', 'Données suisses'],
            'supplier_master.section.banking' => ['Dati bancari', 'Banking details', 'Bankverbindung', 'Coordonnées bancaires'],
            'supplier_master.section.italy' => ['Dati italiani', 'Italian data', 'Italienische Daten', 'Données italiennes'],
            'supplier_master.section.withholding' => ['Ritenuta d\'acconto e cassa previdenziale', 'Withholding tax and pension fund', 'Quellensteuer und Vorsorgekasse', 'Retenue à la source et caisse de prévoyance'],
            'supplier_master.section.qualification' => ['Qualifica', 'Qualification', 'Qualifizierung', 'Qualification'],
            'supplier_master.section.addresses' => ['Indirizzi', 'Addresses', 'Adressen', 'Adresses'],
            'supplier_master.section.contacts' => ['Contatti', 'Contacts', 'Kontakte', 'Contacts'],

            'supplier_master.field.country_code' => ['Paese', 'Country', 'Land', 'Pays'],
            'supplier_master.field.legal_name' => ['Ragione sociale', 'Legal name', 'Firma', 'Raison sociale'],
            'supplier_master.field.trade_name' => ['Nome commerciale', 'Trade name', 'Handelsname', 'Nom commercial'],
            'supplier_master.field.supplier_type' => ['Tipo di fornitore', 'Supplier type', 'Lieferantentyp', 'Type de fournisseur'],
            'supplier_master.field.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'supplier_master.field.payment_terms_code' => ['Condizioni di pagamento', 'Payment terms', 'Zahlungsbedingungen', 'Conditions de paiement'],
            'supplier_master.field.default_payment_method' => ['Metodo di pagamento', 'Payment method', 'Zahlungsart', 'Mode de paiement'],
            'supplier_master.field.incoterms' => ['Incoterms', 'Incoterms', 'Incoterms', 'Incoterms'],
            'supplier_master.field.minimum_order_value' => ['Ordine minimo', 'Minimum order value', 'Mindestbestellwert', 'Commande minimale'],
            'supplier_master.field.lead_time_days' => ['Tempo di consegna (giorni)', 'Lead time (days)', 'Lieferzeit (Tage)', 'Délai de livraison (jours)'],
            'supplier_master.field.uid_number' => ['Numero UID/IDE', 'UID number', 'UID-Nummer', 'Numéro IDE'],
            'supplier_master.field.legal_form' => ['Forma giuridica', 'Legal form', 'Rechtsform', 'Forme juridique'],
            'supplier_master.field.legal_seat' => ['Sede legale', 'Registered seat', 'Sitz', 'Siège'],
            'supplier_master.field.ch_vat_liable' => ['Soggetto a MWST/TVA/IVA', 'Liable to MWST/TVA/IVA', 'MWST-pflichtig', 'Assujetti à la TVA'],
            'supplier_master.field.ch_vat_rate' => ['Aliquota MWST/TVA/IVA', 'MWST/TVA/IVA rate', 'MWST-Satz', 'Taux de TVA'],
            'supplier_master.field.avs_status' => ['Stato AVS/AHV', 'AVS/AHV status', 'AHV-Status', 'Statut AVS'],
            'supplier_master.field.suva_number' => ['Numero SUVA', 'SUVA number', 'SUVA-Nummer', 'Numéro SUVA'],
            'supplier_master.field.suva_status' => ['Stato SUVA', 'SUVA status', 'SUVA-Status', 'Statut SUVA'],
            'supplier_master.field.iban' => ['IBAN / QR-IBAN', 'IBAN / QR-IBAN', 'IBAN / QR-IBAN', 'IBAN / QR-IBAN'],
            'supplier_master.field.qr_reference_type' => ['Tipo di riferimento', 'Reference type', 'Referenztyp', 'Type de référence'],
            'supplier_master.field.bic' => ['BIC/SWIFT', 'BIC/SWIFT', 'BIC/SWIFT', 'BIC/SWIFT'],
            'supplier_master.field.clearing_number' => ['Numero di clearing', 'Clearing number', 'Clearing-Nummer', 'Numéro de clearing'],
            'supplier_master.field.partita_iva' => ['Partita IVA', 'VAT number (P.IVA)', 'Umsatzsteuernummer (P.IVA)', 'Numéro de TVA (P.IVA)'],
            'supplier_master.field.codice_fiscale' => ['Codice fiscale', 'Tax code (CF)', 'Steuercode (CF)', 'Code fiscal (CF)'],
            'supplier_master.field.sdi_code' => ['Codice destinatario SDI', 'SDI recipient code', 'SDI-Empfängercode', 'Code destinataire SDI'],
            'supplier_master.field.pec_email' => ['PEC', 'PEC e-mail', 'PEC-E-Mail', 'E-mail PEC'],
            'supplier_master.field.regime_fiscale' => ['Regime fiscale', 'Tax regime', 'Steuerregime', 'Régime fiscal'],
            'supplier_master.field.split_payment' => ['Scissione dei pagamenti (split payment)', 'Split payment', 'Split Payment', 'Split payment'],
            'supplier_master.field.virtual_stamp_duty' => ['Bollo virtuale', 'Virtual stamp duty', 'Virtuelle Stempelsteuer', 'Droit de timbre virtuel'],
            'supplier_master.field.withholding_enabled' => ['Soggetto a ritenuta d\'acconto', 'Subject to withholding tax', 'Quellensteuerpflichtig', 'Soumis à la retenue à la source'],
            'supplier_master.field.withholding_rate' => ['Aliquota ritenuta (%)', 'Withholding rate (%)', 'Quellensteuersatz (%)', 'Taux de retenue (%)'],
            'supplier_master.field.withholding_taxable_base_percent' => ['Base imponibile (%)', 'Taxable base (%)', 'Steuerbemessungsgrundlage (%)', 'Base imposable (%)'],
            'supplier_master.field.withholding_reason_code' => ['Causale pagamento', 'Payment reason code', 'Zahlungsgrund', 'Motif du paiement'],
            'supplier_master.field.pension_fund_enabled' => ['Cassa previdenziale', 'Pension fund contribution', 'Vorsorgekassenbeitrag', 'Cotisation à la caisse de prévoyance'],
            'supplier_master.field.pension_fund_type' => ['Tipo cassa previdenziale', 'Pension fund type', 'Art der Vorsorgekasse', 'Type de caisse de prévoyance'],
            'supplier_master.field.pension_fund_rate' => ['Aliquota cassa (%)', 'Fund rate (%)', 'Kassensatz (%)', 'Taux de la caisse (%)'],
            'supplier_master.field.qualification_status' => ['Stato di qualifica', 'Qualification status', 'Qualifikationsstatus', 'Statut de qualification'],
            'supplier_master.field.qualification_review_date' => ['Prossima revisione', 'Next review', 'Nächste Überprüfung', 'Prochaine révision'],
            'supplier_master.field.qualification_notes' => ['Note di qualifica', 'Qualification notes', 'Qualifikationsnotizen', 'Notes de qualification'],
            'supplier_master.field.address_type' => ['Tipo di indirizzo', 'Address type', 'Adresstyp', "Type d'adresse"],
            'supplier_master.field.street' => ['Via e numero', 'Street and number', 'Strasse und Nummer', 'Rue et numéro'],
            'supplier_master.field.postal_code' => ['CAP', 'Postal code', 'Postleitzahl', 'Code postal'],
            'supplier_master.field.city' => ['Città', 'City', 'Ort', 'Ville'],
            'supplier_master.field.province' => ['Provincia / Cantone', 'Province / Canton', 'Provinz / Kanton', 'Province / Canton'],
            'supplier_master.field.address_country' => ['Paese (ISO)', 'Country (ISO)', 'Land (ISO)', 'Pays (ISO)'],
            'supplier_master.field.is_primary' => ['Principale', 'Primary', 'Hauptadresse', 'Principal'],
            'supplier_master.field.contact_type' => ['Tipo di contatto', 'Contact type', 'Kontakttyp', 'Type de contact'],
            'supplier_master.field.contact_name' => ['Nome', 'Name', 'Name', 'Nom'],
            'supplier_master.field.contact_email' => ['E-mail', 'E-mail', 'E-Mail', 'E-mail'],
            'supplier_master.field.contact_phone' => ['Telefono', 'Phone', 'Telefon', 'Téléphone'],
            'supplier_master.field.job_title' => ['Ruolo', 'Job title', 'Funktion', 'Fonction'],

            'supplier_master.profile.saved' => ['Anagrafica salvata', 'Master data saved', 'Stammdaten gespeichert', 'Données de base enregistrées'],
            'supplier_master.profile.invalid' => ['Controlla i campi evidenziati', 'Check the highlighted fields', 'Bitte die markierten Felder prüfen', 'Vérifiez les champs signalés'],
            'supplier_master.profile.saveError' => ['Salvataggio non riuscito', 'The data could not be saved', 'Speichern fehlgeschlagen', "L'enregistrement a échoué"],
            'supplier_master.withholding.example' => ['Esempio: su {gross} lordi la ritenuta è {withheld}', 'Example: on {gross} gross the withholding is {withheld}', 'Beispiel: bei {gross} brutto beträgt der Abzug {withheld}', 'Exemple : sur {gross} brut, la retenue est de {withheld}'],

            'supplier_master.lookup.zefix' => ['Verifica / compila da Zefix', 'Verify / autofill from Zefix', 'Prüfen / aus Zefix übernehmen', 'Vérifier / remplir depuis Zefix'],
            'supplier_master.lookup.vies' => ['Verifica con VIES', 'Verify with VIES', 'Mit VIES prüfen', 'Vérifier avec VIES'],
            'supplier_master.lookup.verified' => ['Verificato', 'Verified', 'Geprüft', 'Vérifié'],
            'supplier_master.lookup.apply' => ['Applica', 'Apply', 'Übernehmen', 'Appliquer'],
            'supplier_master.lookup.inactive' => ['Non attiva', 'Inactive', 'Nicht aktiv', 'Inactive'],
            'supplier_master.lookup.needUid' => ['Inserisci il numero UID o almeno 3 caratteri della ragione sociale', 'Enter the UID number or at least 3 characters of the legal name', 'UID-Nummer oder mindestens 3 Zeichen der Firma eingeben', 'Saisissez le numéro IDE ou au moins 3 caractères de la raison sociale'],
            'supplier_master.lookup.needVat' => ['Inserisci la partita IVA', 'Enter the VAT number', 'Umsatzsteuernummer eingeben', 'Saisissez le numéro de TVA'],
            'supplier_master.lookup.viesValid' => ['Partita IVA valida in VIES', 'VAT number valid in VIES', 'Umsatzsteuernummer in VIES gültig', 'Numéro de TVA valide dans VIES'],
            'supplier_master.lookup.viesInvalid' => ['Partita IVA non valida in VIES', 'VAT number not valid in VIES', 'Umsatzsteuernummer in VIES nicht gültig', 'Numéro de TVA non valide dans VIES'],
            'supplier_master.lookup.status.ok' => ['Registro consultato', 'Registry answered', 'Register abgefragt', 'Registre consulté'],
            'supplier_master.lookup.status.not_found' => ['Nessuna azienda trovata', 'No company found', 'Kein Unternehmen gefunden', 'Aucune entreprise trouvée'],
            'supplier_master.lookup.status.unavailable' => ['Servizio momentaneamente non disponibile', 'Service temporarily unavailable', 'Dienst vorübergehend nicht verfügbar', 'Service momentanément indisponible'],
            'supplier_master.lookup.status.invalid_uid' => ['Numero UID non valido', 'Invalid UID number', 'Ungültige UID-Nummer', 'Numéro IDE non valide'],
            'supplier_master.lookup.status.invalid_format' => ['Formato non valido', 'Invalid format', 'Ungültiges Format', 'Format non valide'],
            'supplier_master.lookup.status.invalid' => ['Non valido', 'Not valid', 'Nicht gültig', 'Non valide'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function compliance(): array
    {
        return [
            'supplier_master.cert.matrix' => ['Matrice di validità', 'Validity matrix', 'Gültigkeitsmatrix', 'Matrice de validité'],
            'supplier_master.cert.list' => ['Certificati e documenti', 'Certificates and documents', 'Zertifikate und Dokumente', 'Certificats et documents'],
            'supplier_master.cert.timeline' => ['Cronologia delle scadenze', 'Expiry timeline', 'Ablauf-Zeitleiste', 'Chronologie des échéances'],
            'supplier_master.cert.add' => ['Aggiungi certificato', 'Add certificate', 'Zertifikat hinzufügen', 'Ajouter un certificat'],
            'supplier_master.cert.dialog.add' => ['Nuovo certificato', 'New certificate', 'Neues Zertifikat', 'Nouveau certificat'],
            'supplier_master.cert.dialog.edit' => ['Modifica certificato', 'Edit certificate', 'Zertifikat bearbeiten', 'Modifier le certificat'],
            'supplier_master.cert.dialog.renew' => ['Rinnova certificato', 'Renew certificate', 'Zertifikat erneuern', 'Renouveler le certificat'],
            'supplier_master.cert.blocking' => ['Certificati che bloccano gli ordini', 'Certificates blocking purchase orders', 'Zertifikate, die Bestellungen sperren', 'Certificats bloquant les commandes'],
            'supplier_master.cert.blocksPo' => ['Blocca gli ordini', 'Blocks purchase orders', 'Sperrt Bestellungen', 'Bloque les commandes'],
            'supplier_master.cert.watchedForPo' => ['Controllato per gli ordini', 'Checked for orders', 'Für Bestellungen geprüft', 'Contrôlé pour les commandes'],
            'supplier_master.cert.mandatory' => ['Obbligatorio', 'Mandatory', 'Obligatorisch', 'Obligatoire'],
            'supplier_master.cert.required' => ['Richiesto', 'Required', 'Erforderlich', 'Requis'],
            'supplier_master.cert.optional' => ['Facoltativo', 'Optional', 'Optional', 'Facultatif'],
            'supplier_master.cert.col.type' => ['Documento', 'Document', 'Dokument', 'Document'],
            'supplier_master.cert.col.requirement' => ['Requisito', 'Requirement', 'Anforderung', 'Exigence'],
            'supplier_master.cert.col.state' => ['Stato', 'State', 'Zustand', 'État'],
            'supplier_master.cert.col.expires' => ['Scadenza', 'Expiry', 'Ablauf', 'Échéance'],
            'supplier_master.cert.col.po' => ['Effetto sugli ordini', 'Effect on orders', 'Auswirkung auf Bestellungen', 'Effet sur les commandes'],
            'supplier_master.cert.col.number' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'supplier_master.cert.col.authority' => ['Ente emittente', 'Issuing authority', 'Ausstellende Stelle', 'Autorité émettrice'],
            'supplier_master.cert.col.verification' => ['Verifica', 'Verification', 'Prüfung', 'Vérification'],
            'supplier_master.cert.col.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'supplier_master.cert.issuedAt' => ['Data di emissione', 'Issue date', 'Ausstellungsdatum', "Date d'émission"],
            'supplier_master.cert.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'supplier_master.cert.evidence' => ['Evidenza', 'Evidence', 'Nachweis', 'Justificatif'],
            'supplier_master.cert.evidenceKept' => ['L\'evidenza esistente viene mantenuta', 'The existing evidence is kept', 'Der vorhandene Nachweis bleibt erhalten', 'Le justificatif existant est conservé'],
            'supplier_master.cert.upload' => ['Carica file', 'Upload file', 'Datei hochladen', 'Téléverser un fichier'],
            'supplier_master.cert.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'supplier_master.cert.renew' => ['Rinnova', 'Renew', 'Erneuern', 'Renouveler'],
            'supplier_master.cert.verify' => ['Verifica', 'Verify', 'Prüfen', 'Vérifier'],
            'supplier_master.cert.reject' => ['Respingi', 'Reject', 'Ablehnen', 'Rejeter'],
            'supplier_master.cert.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'supplier_master.cert.deleteConfirm' => ['Eliminare questo certificato?', 'Delete this certificate?', 'Dieses Zertifikat löschen?', 'Supprimer ce certificat ?'],
            'supplier_master.cert.saved' => ['Certificato salvato', 'Certificate saved', 'Zertifikat gespeichert', 'Certificat enregistré'],
            'supplier_master.cert.verified' => ['Verifica aggiornata', 'Verification updated', 'Prüfung aktualisiert', 'Vérification mise à jour'],
            'supplier_master.cert.deleted' => ['Certificato eliminato', 'Certificate deleted', 'Zertifikat gelöscht', 'Certificat supprimé'],
            'supplier_master.cert.empty' => ['Nessun certificato registrato', 'No certificate recorded', 'Kein Zertifikat erfasst', 'Aucun certificat enregistré'],
            'supplier_master.cert.emptyMatrix' => ['Nessun documento richiesto', 'No document required', 'Kein Dokument erforderlich', 'Aucun document requis'],
            'supplier_master.cert.error' => ['Operazione sui certificati non riuscita', 'The certificate operation failed', 'Der Zertifikatsvorgang ist fehlgeschlagen', "L'opération sur les certificats a échoué"],
            'supplier_master.cert.noExpiry' => ['Senza scadenza', 'No expiry', 'Ohne Ablauf', 'Sans échéance'],
            'supplier_master.cert.daysLeft' => ['scade tra {days} giorni', 'expires in {days} days', 'läuft in {days} Tagen ab', 'expire dans {days} jours'],
            'supplier_master.cert.expiresToday' => ['scade oggi', 'expires today', 'läuft heute ab', "expire aujourd'hui"],
            'supplier_master.cert.expiredAgo' => ['scaduto da {days} giorni', 'expired {days} days ago', 'seit {days} Tagen abgelaufen', 'expiré depuis {days} jours'],

            'supplier_master.onboarding.none' => ['Nessun onboarding avviato per questo fornitore', 'No onboarding started for this supplier', 'Für diesen Lieferanten wurde kein Onboarding gestartet', "Aucune intégration n'a été démarrée pour ce fournisseur"],
            'supplier_master.onboarding.start' => ['Avvia onboarding', 'Start onboarding', 'Onboarding starten', "Démarrer l'intégration"],
            'supplier_master.onboarding.error' => ['Operazione di onboarding non riuscita', 'The onboarding operation failed', 'Der Onboarding-Vorgang ist fehlgeschlagen', "L'opération d'intégration a échoué"],
            'supplier_master.onboarding.overall' => ['Punteggio complessivo', 'Overall score', 'Gesamtpunktzahl', 'Score global'],
            'supplier_master.onboarding.saving' => ['Salvataggio…', 'Saving…', 'Speichern…', 'Enregistrement…'],
            'supplier_master.onboarding.unsaved' => ['Modifiche in attesa di salvataggio', 'Changes waiting to be saved', 'Änderungen warten auf das Speichern', "Modifications en attente d'enregistrement"],
            'supplier_master.onboarding.submit' => ['Invia per approvazione', 'Submit for approval', 'Zur Genehmigung einreichen', 'Soumettre pour approbation'],
            'supplier_master.onboarding.submitConfirm' => ['Inviare il questionario? Dopo l\'invio non sarà più modificabile.', 'Submit the questionnaire? It cannot be changed afterwards.', 'Fragebogen einreichen? Danach ist er nicht mehr änderbar.', 'Soumettre le questionnaire ? Il ne pourra plus être modifié.'],
            'supplier_master.onboarding.submitted' => ['Questionario inviato', 'Questionnaire submitted', 'Fragebogen eingereicht', 'Questionnaire soumis'],
            'supplier_master.onboarding.incomplete' => ['Mancano {missing} risposte obbligatorie e {evidence} evidenze', '{missing} required answers and {evidence} evidence files are missing', 'Es fehlen {missing} Pflichtantworten und {evidence} Nachweise', 'Il manque {missing} réponses obligatoires et {evidence} justificatifs'],
            'supplier_master.onboarding.decision' => ['Decisione di compliance', 'Compliance decision', 'Compliance-Entscheid', 'Décision de conformité'],
            'supplier_master.onboarding.notes' => ['Note della decisione', 'Decision notes', 'Notizen zum Entscheid', 'Notes de la décision'],
            'supplier_master.onboarding.notesPlaceholder' => ['Motivazione (obbligatoria in caso di rifiuto)', 'Reason (required when rejecting)', 'Begründung (bei Ablehnung erforderlich)', 'Motif (obligatoire en cas de refus)'],
            'supplier_master.onboarding.rejectNeedsNotes' => ['Il rifiuto richiede una motivazione', 'A rejection needs a reason', 'Eine Ablehnung braucht eine Begründung', 'Un refus nécessite un motif'],
            'supplier_master.onboarding.approve' => ['Approva', 'Approve', 'Genehmigen', 'Approuver'],
            'supplier_master.onboarding.reject' => ['Rifiuta', 'Reject', 'Ablehnen', 'Refuser'],
            'supplier_master.onboarding.approved' => ['Onboarding approvato', 'Onboarding approved', 'Onboarding genehmigt', 'Intégration approuvée'],
            'supplier_master.onboarding.rejected' => ['Onboarding rifiutato', 'Onboarding rejected', 'Onboarding abgelehnt', 'Intégration refusée'],
            'supplier_master.onboarding.signoff' => ['Firma digitale della decisione', 'Digital sign-off of the decision', 'Digitale Freigabe des Entscheids', 'Signature numérique de la décision'],
            'supplier_master.signoff.decision' => ['Decisione', 'Decision', 'Entscheid', 'Décision'],
            'supplier_master.signoff.decidedBy' => ['Deciso da', 'Decided by', 'Entschieden von', 'Décidé par'],
            'supplier_master.signoff.decidedAt' => ['Data e ora', 'Date and time', 'Datum und Uhrzeit', 'Date et heure'],
            'supplier_master.signoff.score' => ['Punteggio', 'Score', 'Punktzahl', 'Score'],
            'supplier_master.signoff.ip' => ['Indirizzo IP', 'IP address', 'IP-Adresse', 'Adresse IP'],
            'supplier_master.signoff.userAgent' => ['Browser', 'Browser', 'Browser', 'Navigateur'],
            'supplier_master.signoff.digest' => ['Impronta SHA-256', 'SHA-256 digest', 'SHA-256-Prüfsumme', 'Empreinte SHA-256'],
            'supplier_master.signoff.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'supplier_master.checklist.documents_collected' => ['Documenti raccolti e validi', 'Documents collected and valid', 'Dokumente vollständig und gültig', 'Documents collectés et valides'],
            'supplier_master.checklist.questionnaire_completed' => ['Questionario completato ({answered} di {total} risposte obbligatorie)', 'Questionnaire completed ({answered} of {total} required answers)', 'Fragebogen ausgefüllt ({answered} von {total} Pflichtantworten)', 'Questionnaire complété ({answered} sur {total} réponses obligatoires)'],
            'supplier_master.checklist.compliance_review' => ['Revisione di compliance', 'Compliance review', 'Compliance-Prüfung', 'Revue de conformité'],

            'supplier_master.rating.score' => ['Punteggio', 'Score', 'Punktzahl', 'Score'],
            'supplier_master.rating.tier' => ['Classe', 'Tier', 'Klasse', 'Classe'],
            'supplier_master.rating.recalculate' => ['Ricalcola', 'Recalculate', 'Neu berechnen', 'Recalculer'],
            'supplier_master.rating.recalculated' => ['Rating ricalcolato', 'Rating recalculated', 'Bewertung neu berechnet', 'Notation recalculée'],
            'supplier_master.rating.calculatedAt' => ['Calcolato il', 'Calculated on', 'Berechnet am', 'Calculé le'],
            'supplier_master.rating.notRated' => ['Non ci sono ancora dati sufficienti (ricevimenti e fatture abbinate) per calcolare il rating', 'There is not enough data yet (receipts and matched invoices) to calculate the rating', 'Es liegen noch nicht genügend Daten (Wareneingänge und abgeglichene Rechnungen) für die Bewertung vor', "Il n'y a pas encore assez de données (réceptions et factures rapprochées) pour calculer la notation"],
            'supplier_master.rating.error' => ['Operazione sul rating non riuscita', 'The rating operation failed', 'Der Bewertungsvorgang ist fehlgeschlagen', "L'opération sur la notation a échoué"],
            'supplier_master.rating.breakdown' => ['Dettaglio dei componenti', 'Component breakdown', 'Aufschlüsselung der Komponenten', 'Détail des composantes'],
            'supplier_master.rating.col.component' => ['Componente', 'Component', 'Komponente', 'Composante'],
            'supplier_master.rating.col.value' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'supplier_master.rating.col.weight' => ['Peso', 'Weight', 'Gewicht', 'Pondération'],
            'supplier_master.rating.col.contribution' => ['Contributo', 'Contribution', 'Beitrag', 'Contribution'],
            'supplier_master.rating.noData' => ['Nessun dato', 'No data', 'Keine Daten', 'Aucune donnée'],
            'supplier_master.rating.sample' => ['Base di calcolo: {receipts} righe di ricevimento e {invoices} righe di fattura abbinate', 'Basis: {receipts} receipt lines and {invoices} matched invoice lines', 'Berechnungsbasis: {receipts} Wareneingangspositionen und {invoices} abgeglichene Rechnungspositionen', 'Base de calcul : {receipts} lignes de réception et {invoices} lignes de facture rapprochées'],
            'supplier_master.rating.trend' => ['Andamento del rating', 'Rating trend', 'Entwicklung der Bewertung', 'Évolution de la notation'],
            'supplier_master.rating.noHistory' => ['Nessuna storia del rating', 'No rating history', 'Kein Bewertungsverlauf', 'Aucun historique de notation'],
            'supplier_master.component.otif' => ['Consegne puntuali e complete (OTIF)', 'On time in full (OTIF)', 'Pünktlich und vollständig (OTIF)', 'Livraisons à temps et complètes (OTIF)'],
            'supplier_master.component.quality' => ['Qualità (non conformità)', 'Quality (non-conformances)', 'Qualität (Nichtkonformitäten)', 'Qualité (non-conformités)'],
            'supplier_master.component.price' => ['Prezzo (scostamento)', 'Price (variance)', 'Preis (Abweichung)', 'Prix (écart)'],
            'supplier_master.component.compliance' => ['Conformità ed ESG', 'Compliance and ESG', 'Compliance und ESG', 'Conformité et ESG'],
            'supplier_master.componentHint.otif' => ['Quota di righe consegnate nei tempi e nelle quantità', 'Share of lines delivered on time and in full', 'Anteil der pünktlich und vollständig gelieferten Positionen', 'Part des lignes livrées à temps et en quantité'],
            'supplier_master.componentHint.quality' => ['Resi e non conformità sul ricevuto', 'Returns and non-conformances on goods received', 'Retouren und Nichtkonformitäten auf Wareneingänge', 'Retours et non-conformités sur les réceptions'],
            'supplier_master.componentHint.price' => ['Scostamento tra prezzo fatturato e ordinato', 'Variance between invoiced and ordered price', 'Abweichung zwischen berechnetem und bestelltem Preis', 'Écart entre le prix facturé et commandé'],
            'supplier_master.componentHint.compliance' => ['Certificati validi e punteggio ESG approvato', 'Valid certificates and approved ESG score', 'Gültige Zertifikate und genehmigte ESG-Punktzahl', 'Certificats valides et score ESG approuvé'],

            'supplier_master.eligibility.title' => ['Idoneità agli ordini di acquisto', 'Purchase order eligibility', 'Eignung für Einkaufsbestellungen', "Éligibilité aux commandes d'achat"],
            'supplier_master.eligibility.overrideBy' => ['Deroga attiva', 'Active override', 'Aktive Ausnahme', 'Dérogation active'],
            'supplier_master.eligibility.state.ok' => ['Nessun impedimento', 'No obstacle', 'Kein Hindernis', 'Aucun obstacle'],
            'supplier_master.eligibility.state.warn' => ['Attenzione: il fornitore presenta criticità', 'Warning: the supplier has issues', 'Achtung: Der Lieferant weist Mängel auf', 'Attention : le fournisseur présente des problèmes'],
            'supplier_master.eligibility.state.overridden' => ['Ordini consentiti con deroga', 'Orders allowed by override', 'Bestellungen per Ausnahme erlaubt', 'Commandes autorisées par dérogation'],
            'supplier_master.eligibility.state.blocked' => ['Ordini bloccati per questo fornitore', 'Orders blocked for this supplier', 'Bestellungen für diesen Lieferanten gesperrt', 'Commandes bloquées pour ce fournisseur'],

            'supplier_master.override.title' => ['Deroghe al blocco (con audit)', 'Block overrides (audited)', 'Ausnahmen von der Sperre (mit Audit)', 'Dérogations au blocage (avec audit)'],
            'supplier_master.override.hint' => ['Una deroga consente temporaneamente gli ordini nonostante il blocco; motivazione, autore e scadenza sono registrati.', 'An override temporarily allows orders despite the block; reason, author and validity are recorded.', 'Eine Ausnahme erlaubt Bestellungen vorübergehend trotz Sperre; Begründung, Urheber und Gültigkeit werden protokolliert.', 'Une dérogation autorise temporairement les commandes malgré le blocage ; le motif, l’auteur et la validité sont enregistrés.'],
            'supplier_master.override.reason' => ['Motivazione', 'Reason', 'Begründung', 'Motif'],
            'supplier_master.override.reasonPlaceholder' => ['Motivazione della deroga', 'Reason for the override', 'Begründung der Ausnahme', 'Motif de la dérogation'],
            'supplier_master.override.reasonTooShort' => ['Almeno {min} caratteri', 'At least {min} characters', 'Mindestens {min} Zeichen', 'Au moins {min} caractères'],
            'supplier_master.override.validUntil' => ['Valida fino al', 'Valid until', 'Gültig bis', "Valable jusqu'au"],
            'supplier_master.override.grant' => ['Concedi deroga', 'Grant override', 'Ausnahme erteilen', 'Accorder la dérogation'],
            'supplier_master.override.granted' => ['Deroga concessa', 'Override granted', 'Ausnahme erteilt', 'Dérogation accordée'],
            'supplier_master.override.revoke' => ['Revoca', 'Revoke', 'Widerrufen', 'Révoquer'],
            'supplier_master.override.revokeConfirm' => ['Revocare la deroga?', 'Revoke the override?', 'Die Ausnahme widerrufen?', 'Révoquer la dérogation ?'],
            'supplier_master.override.revokedDone' => ['Deroga revocata', 'Override revoked', 'Ausnahme widerrufen', 'Dérogation révoquée'],
            'supplier_master.override.empty' => ['Nessuna deroga', 'No override', 'Keine Ausnahme', 'Aucune dérogation'],
            'supplier_master.override.active' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'supplier_master.override.expired' => ['Scaduta', 'Expired', 'Abgelaufen', 'Expirée'],
            'supplier_master.override.revoked' => ['Revocata', 'Revoked', 'Widerrufen', 'Révoquée'],
            'supplier_master.override.col.actions' => ['Fasi consentite', 'Allowed stages', 'Erlaubte Phasen', 'Étapes autorisées'],
            'supplier_master.override.col.grantedBy' => ['Concessa da', 'Granted by', 'Erteilt von', 'Accordée par'],
            'supplier_master.override.col.status' => ['Stato', 'Status', 'Status', 'Statut'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enums(): array
    {
        return [
            'supplier_master.country.CH' => ['Svizzera', 'Switzerland', 'Schweiz', 'Suisse'],
            'supplier_master.country.IT' => ['Italia', 'Italy', 'Italien', 'Italie'],

            'supplier_master.supplierType.goods' => ['Beni', 'Goods', 'Waren', 'Biens'],
            'supplier_master.supplierType.services' => ['Servizi', 'Services', 'Dienstleistungen', 'Services'],
            'supplier_master.supplierType.professional_withholding' => ['Professionista con ritenuta', 'Professional with withholding', 'Freiberufler mit Quellenabzug', 'Professionnel avec retenue'],
            'supplier_master.supplierType.transporter' => ['Trasportatore', 'Carrier', 'Transporteur', 'Transporteur'],

            'supplier_master.addressType.headquarters' => ['Sede legale', 'Headquarters', 'Hauptsitz', 'Siège social'],
            'supplier_master.addressType.operational' => ['Sede operativa', 'Operational site', 'Betriebsstätte', 'Site opérationnel'],
            'supplier_master.addressType.logistics' => ['Magazzino / logistica', 'Warehouse / logistics', 'Lager / Logistik', 'Entrepôt / logistique'],
            'supplier_master.addressType.billing' => ['Fatturazione', 'Billing', 'Rechnungsstellung', 'Facturation'],

            'supplier_master.contactType.commercial' => ['Commerciale', 'Sales', 'Verkauf', 'Commercial'],
            'supplier_master.contactType.administrative' => ['Amministrativo', 'Administrative', 'Administration', 'Administratif'],
            'supplier_master.contactType.accounting' => ['Contabilità', 'Accounting', 'Buchhaltung', 'Comptabilité'],
            'supplier_master.contactType.logistics' => ['Logistica', 'Logistics', 'Logistik', 'Logistique'],
            'supplier_master.contactType.quality' => ['Qualità', 'Quality', 'Qualität', 'Qualité'],

            'supplier_master.status.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'supplier_master.status.pending_review' => ['In revisione', 'Pending review', 'In Prüfung', 'En cours de revue'],
            'supplier_master.status.qualified' => ['Qualificato', 'Qualified', 'Qualifiziert', 'Qualifié'],
            'supplier_master.status.suspended' => ['Sospeso', 'Suspended', 'Gesperrt', 'Suspendu'],
            'supplier_master.status.blacklisted' => ['In blacklist', 'Blacklisted', 'Auf der Blacklist', 'Sur liste noire'],

            'supplier_master.certState.valid' => ['Valido', 'Valid', 'Gültig', 'Valide'],
            'supplier_master.certState.expiring_soon' => ['In scadenza', 'Expiring soon', 'Läuft bald ab', 'Bientôt expiré'],
            'supplier_master.certState.expired' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
            'supplier_master.certState.pending_verification' => ['Da verificare', 'Pending verification', 'Prüfung ausstehend', 'Vérification en attente'],
            'supplier_master.certState.missing' => ['Mancante', 'Missing', 'Fehlt', 'Manquant'],

            'supplier_master.verification.pending' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'supplier_master.verification.verified' => ['Verificato', 'Verified', 'Geprüft', 'Vérifié'],
            'supplier_master.verification.rejected' => ['Respinto', 'Rejected', 'Abgelehnt', 'Rejeté'],

            'supplier_master.onboardingStatus.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'supplier_master.onboardingStatus.in_progress' => ['In corso', 'In progress', 'In Bearbeitung', 'En cours'],
            'supplier_master.onboardingStatus.submitted' => ['Inviato', 'Submitted', 'Eingereicht', 'Soumis'],
            'supplier_master.onboardingStatus.approved' => ['Approvato', 'Approved', 'Genehmigt', 'Approuvé'],
            'supplier_master.onboardingStatus.rejected' => ['Rifiutato', 'Rejected', 'Abgelehnt', 'Refusé'],

            'supplier_master.tier.A' => ['A - Strategico / preferito', 'A - Strategic / preferred', 'A - Strategisch / bevorzugt', 'A - Stratégique / préféré'],
            'supplier_master.tier.B' => ['B - Approvato', 'B - Approved', 'B - Freigegeben', 'B - Approuvé'],
            'supplier_master.tier.C' => ['C - Condizionato / sotto osservazione', 'C - Conditional / watch list', 'C - Bedingt / Beobachtungsliste', 'C - Conditionnel / sous surveillance'],
            'supplier_master.tier.D' => ['D - Bloccato / critico', 'D - Blocked / critical', 'D - Gesperrt / kritisch', 'D - Bloqué / critique'],

            'supplier_master.issue.supplier_suspended' => ['Fornitore sospeso', 'Supplier suspended', 'Lieferant gesperrt', 'Fournisseur suspendu'],
            'supplier_master.issue.supplier_blacklisted' => ['Fornitore in blacklist', 'Supplier blacklisted', 'Lieferant auf der Blacklist', 'Fournisseur sur liste noire'],
            'supplier_master.issue.certification_missing' => ['Certificato mancante', 'Certificate missing', 'Zertifikat fehlt', 'Certificat manquant'],
            'supplier_master.issue.certification_expired' => ['Certificato scaduto', 'Certificate expired', 'Zertifikat abgelaufen', 'Certificat expiré'],
            'supplier_master.issue.certification_rejected' => ['Certificato respinto', 'Certificate rejected', 'Zertifikat abgelehnt', 'Certificat rejeté'],
            'supplier_master.issue.rating_below_minimum' => ['Rating sotto il minimo', 'Rating below the minimum', 'Rating unter dem Minimum', 'Notation sous le minimum'],

            'supplier_master.blockMode.off' => ['Disattivato', 'Off', 'Aus', 'Désactivé'],
            'supplier_master.blockMode.warn' => ['Avviso', 'Warn', 'Warnung', 'Avertissement'],
            'supplier_master.blockMode.block' => ['Blocco', 'Block', 'Sperre', 'Blocage'],

            'supplier_master.stage.create' => ['Creazione', 'Create', 'Erstellung', 'Création'],
            'supplier_master.stage.approve' => ['Approvazione', 'Approve', 'Genehmigung', 'Approbation'],
            'supplier_master.stage.issue' => ['Emissione', 'Issue', 'Ausgabe', 'Émission'],
            'supplier_master.stage.payment' => ['Pagamento', 'Payment', 'Zahlung', 'Paiement'],

            'supplier_master.avs.registered' => ['Registrato', 'Registered', 'Registriert', 'Enregistré'],
            'supplier_master.avs.not_registered' => ['Non registrato', 'Not registered', 'Nicht registriert', 'Non enregistré'],
            'supplier_master.avs.exempt' => ['Esente', 'Exempt', 'Befreit', 'Exempté'],
            'supplier_master.suva.insured' => ['Assicurato', 'Insured', 'Versichert', 'Assuré'],
            'supplier_master.suva.not_insured' => ['Non assicurato', 'Not insured', 'Nicht versichert', 'Non assuré'],
            'supplier_master.suva.exempt' => ['Esente', 'Exempt', 'Befreit', 'Exempté'],

            'supplier_master.qrReference.QRR' => ['QRR - Riferimento QR', 'QRR - QR reference', 'QRR - QR-Referenz', 'QRR - Référence QR'],
            'supplier_master.qrReference.SCOR' => ['SCOR - Riferimento del creditore', 'SCOR - Creditor reference', 'SCOR - Gläubigerreferenz', 'SCOR - Référence du créancier'],
            'supplier_master.qrReference.NON' => ['NON - Nessun riferimento', 'NON - No reference', 'NON - Keine Referenz', 'NON - Aucune référence'],

            'supplier_master.trigger.manual' => ['Ricalcolo manuale', 'Manual recalculation', 'Manuelle Neuberechnung', 'Recalcul manuel'],
            'supplier_master.trigger.batch' => ['Ricalcolo periodico', 'Scheduled recalculation', 'Periodische Neuberechnung', 'Recalcul périodique'],
            'supplier_master.trigger.first_view' => ['Primo calcolo', 'First calculation', 'Erstberechnung', 'Premier calcul'],
            'supplier_master.trigger.goods_receipt' => ['Ricevimento merce', 'Goods receipt', 'Wareneingang', 'Réception de marchandises'],
            'supplier_master.trigger.vendor_return' => ['Reso al fornitore', 'Vendor return', 'Lieferantenretoure', 'Retour fournisseur'],
            'supplier_master.trigger.invoice_matched' => ['Fattura abbinata', 'Invoice matched', 'Rechnung abgeglichen', 'Facture rapprochée'],
            'supplier_master.trigger.certification_added' => ['Certificato aggiunto', 'Certificate added', 'Zertifikat hinzugefügt', 'Certificat ajouté'],
            'supplier_master.trigger.certification_renewed' => ['Certificato rinnovato', 'Certificate renewed', 'Zertifikat erneuert', 'Certificat renouvelé'],
            'supplier_master.trigger.certification_verified' => ['Certificato verificato', 'Certificate verified', 'Zertifikat geprüft', 'Certificat vérifié'],
            'supplier_master.trigger.certification_removed' => ['Certificato rimosso', 'Certificate removed', 'Zertifikat entfernt', 'Certificat supprimé'],
            'supplier_master.trigger.certification_expired' => ['Certificato scaduto', 'Certificate expired', 'Zertifikat abgelaufen', 'Certificat expiré'],
            'supplier_master.trigger.onboarding_decided' => ['Onboarding deciso', 'Onboarding decided', 'Onboarding entschieden', 'Intégration décidée'],

            'supplier_master.docType.durc' => ['DURC - Regolarità contributiva', 'DURC - Social security compliance certificate', 'DURC - Bescheinigung der Beitragsregularität', 'DURC - Attestation de régularité contributive'],
            'supplier_master.docType.rc_insurance' => ['Assicurazione di responsabilità civile', 'Liability insurance', 'Haftpflichtversicherung', 'Assurance responsabilité civile'],
            'supplier_master.docType.visura_camerale' => ['Visura camerale', 'Chamber of commerce extract', 'Handelskammerauszug', 'Extrait de la chambre de commerce'],
            'supplier_master.docType.duvri' => ['DUVRI - Rischi da interferenze', 'DUVRI - Interference risk assessment', 'DUVRI - Bewertung der Schnittstellenrisiken', 'DUVRI - Évaluation des risques d\'interférence'],
            'supplier_master.docType.suva_attestation' => ['Attestato SUVA', 'SUVA attestation', 'SUVA-Bescheinigung', 'Attestation SUVA'],
            'supplier_master.docType.avs_attestation' => ['Attestato AVS/AHV', 'AVS/AHV attestation', 'AHV-Bescheinigung', 'Attestation AVS'],
            'supplier_master.docType.betreibungsauszug' => ['Estratto esecuzioni (Betreibungsauszug)', 'Debt enforcement extract (Betreibungsauszug)', 'Betreibungsregisterauszug', 'Extrait du registre des poursuites'],
            'supplier_master.docType.commercial_register_extract' => ['Estratto del registro di commercio', 'Commercial register extract', 'Handelsregisterauszug', 'Extrait du registre du commerce'],
            'supplier_master.docType.iso_9001' => ['ISO 9001 - Qualità', 'ISO 9001 - Quality', 'ISO 9001 - Qualität', 'ISO 9001 - Qualité'],
            'supplier_master.docType.iso_14001' => ['ISO 14001 - Ambiente', 'ISO 14001 - Environment', 'ISO 14001 - Umwelt', 'ISO 14001 - Environnement'],
            'supplier_master.docType.iso_45001' => ['ISO 45001 - Salute e sicurezza', 'ISO 45001 - Health and safety', 'ISO 45001 - Gesundheit und Sicherheit', 'ISO 45001 - Santé et sécurité'],
            'supplier_master.docType.custom' => ['Altro documento', 'Other document', 'Anderes Dokument', 'Autre document'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function esg(): array
    {
        return [
            'supplier_master.esg.questionnaire.supplier_qualification' => ['Questionario di qualifica fornitore (ESG e compliance)', 'Supplier qualification questionnaire (ESG and compliance)', 'Lieferantenqualifizierung (ESG und Compliance)', 'Questionnaire de qualification fournisseur (ESG et conformité)'],
            'supplier_master.esg.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'supplier_master.esg.no' => ['No', 'No', 'Nein', 'Non'],
            'supplier_master.esg.selectMany' => ['Seleziona una o più opzioni', 'Select one or more options', 'Eine oder mehrere Optionen wählen', 'Sélectionnez une ou plusieurs options'],
            'supplier_master.esg.range' => ['Da {min} a {max}', 'From {min} to {max}', 'Von {min} bis {max}', 'De {min} à {max}'],
            'supplier_master.esg.higherBetter' => ['più alto è meglio', 'higher is better', 'höher ist besser', 'plus élevé est meilleur'],
            'supplier_master.esg.lowerBetter' => ['più basso è meglio', 'lower is better', 'niedriger ist besser', 'plus bas est meilleur'],
            'supplier_master.esg.evidenceRequired' => ['Evidenza richiesta', 'Evidence required', 'Nachweis erforderlich', 'Justificatif requis'],
            'supplier_master.esg.uploadEvidence' => ['Carica evidenza', 'Upload evidence', 'Nachweis hochladen', 'Téléverser un justificatif'],
            'supplier_master.esg.evidenceAttached' => ['Evidenza allegata', 'Evidence attached', 'Nachweis angehängt', 'Justificatif joint'],

            'supplier_master.pillar.E' => ['Ambiente (E)', 'Environment (E)', 'Umwelt (E)', 'Environnement (E)'],
            'supplier_master.pillar.S' => ['Sociale (S)', 'Social (S)', 'Soziales (S)', 'Social (S)'],
            'supplier_master.pillar.G' => ['Governance (G)', 'Governance (G)', 'Unternehmensführung (G)', 'Gouvernance (G)'],
            'supplier_master.pillar.C' => ['Conformità operativa e finanziaria (C)', 'Operational and financial compliance (C)', 'Operative und finanzielle Compliance (C)', 'Conformité opérationnelle et financière (C)'],

            'supplier_master.esg.question.e_iso14001' => ['Il fornitore ha una certificazione ISO 14001?', 'Does the supplier hold an ISO 14001 certification?', 'Verfügt der Lieferant über eine ISO-14001-Zertifizierung?', 'Le fournisseur détient-il une certification ISO 14001 ?'],
            'supplier_master.esg.question.e_energy_policy' => ['Livello della politica energetica e di riduzione dei consumi', 'Level of the energy and consumption reduction policy', 'Niveau der Energie- und Verbrauchsreduktionspolitik', 'Niveau de la politique énergétique et de réduction des consommations'],
            'supplier_master.esg.question.e_waste_recycling_rate' => ['Tasso di riciclo dei rifiuti (%)', 'Waste recycling rate (%)', 'Recyclingquote der Abfälle (%)', 'Taux de recyclage des déchets (%)'],
            'supplier_master.esg.question.e_carbon_reporting' => ['Il fornitore rendiconta le proprie emissioni di CO2?', 'Does the supplier report its CO2 emissions?', 'Berichtet der Lieferant über seine CO2-Emissionen?', 'Le fournisseur rend-il compte de ses émissions de CO2 ?'],
            'supplier_master.esg.question.s_code_of_conduct' => ['Il fornitore ha adottato un codice di condotta?', 'Has the supplier adopted a code of conduct?', 'Hat der Lieferant einen Verhaltenskodex eingeführt?', 'Le fournisseur a-t-il adopté un code de conduite ?'],
            'supplier_master.esg.question.s_iso45001' => ['Il fornitore ha una certificazione ISO 45001?', 'Does the supplier hold an ISO 45001 certification?', 'Verfügt der Lieferant über eine ISO-45001-Zertifizierung?', 'Le fournisseur détient-il une certification ISO 45001 ?'],
            'supplier_master.esg.question.s_accident_rate' => ['Indice di infortuni (per 100 addetti)', 'Accident rate (per 100 employees)', 'Unfallrate (pro 100 Mitarbeitende)', "Taux d'accidents (pour 100 employés)"],
            'supplier_master.esg.question.s_fair_wages' => ['Livello di rispetto dei salari equi e dei contratti collettivi', 'Level of compliance with fair wages and collective agreements', 'Grad der Einhaltung fairer Löhne und Gesamtarbeitsverträge', 'Niveau de respect des salaires équitables et des conventions collectives'],
            'supplier_master.esg.question.s_forced_labour_policy' => ['Esiste una politica contro lavoro forzato e minorile?', 'Is there a policy against forced and child labour?', 'Gibt es eine Richtlinie gegen Zwangs- und Kinderarbeit?', 'Existe-t-il une politique contre le travail forcé et le travail des enfants ?'],
            'supplier_master.esg.question.g_anti_corruption' => ['Esiste una politica anticorruzione?', 'Is there an anti-corruption policy?', 'Gibt es eine Antikorruptionsrichtlinie?', 'Existe-t-il une politique anticorruption ?'],
            'supplier_master.esg.question.g_data_protection' => ['Il fornitore rispetta la protezione dei dati (nLPD / GDPR)?', 'Does the supplier comply with data protection (nFADP / GDPR)?', 'Hält der Lieferant den Datenschutz (nDSG / DSGVO) ein?', 'Le fournisseur respecte-t-il la protection des données (nLPD / RGPD) ?'],
            'supplier_master.esg.question.g_ownership_transparency' => ['Trasparenza della compagine societaria', 'Ownership transparency', 'Transparenz der Eigentümerstruktur', "Transparence de l'actionnariat"],
            'supplier_master.esg.question.g_whistleblowing' => ['Esiste un canale di segnalazione (whistleblowing)?', 'Is there a whistleblowing channel?', 'Gibt es einen Meldekanal (Whistleblowing)?', "Existe-t-il un canal de signalement (lanceurs d'alerte) ?"],
            'supplier_master.esg.question.c_tax_compliance' => ['Documento di regolarità fiscale', 'Tax compliance document', 'Nachweis der steuerlichen Regularität', 'Document de conformité fiscale'],
            'supplier_master.esg.question.c_social_security' => ['I contributi previdenziali sono regolari?', 'Are the social security contributions up to date?', 'Sind die Sozialversicherungsbeiträge ordnungsgemäss bezahlt?', 'Les cotisations sociales sont-elles à jour ?'],
            'supplier_master.esg.question.c_insurance' => ['Il fornitore ha un\'assicurazione di responsabilità civile adeguata?', 'Does the supplier have adequate liability insurance?', 'Hat der Lieferant eine angemessene Haftpflichtversicherung?', 'Le fournisseur dispose-t-il d\'une assurance responsabilité civile adéquate ?'],
            'supplier_master.esg.question.c_financial_stability' => ['Stabilità finanziaria', 'Financial stability', 'Finanzielle Stabilität', 'Stabilité financière'],
            'supplier_master.esg.question.c_subcontractor_vetting' => ['Come seleziona i subappaltatori?', 'How does the supplier vet its subcontractors?', 'Wie prüft der Lieferant seine Subunternehmer?', 'Comment le fournisseur sélectionne-t-il ses sous-traitants ?'],

            'supplier_master.esg.option.none' => ['Nessuna', 'None', 'Keine', 'Aucune'],
            'supplier_master.esg.option.partial' => ['Parziale', 'Partial', 'Teilweise', 'Partielle'],
            'supplier_master.esg.option.full' => ['Completa', 'Full', 'Vollständig', 'Complète'],
            'supplier_master.esg.option.opaque' => ['Opaca', 'Opaque', 'Intransparent', 'Opaque'],
            'supplier_master.esg.option.known_owners' => ['Titolari noti', 'Known owners', 'Bekannte Eigentümer', 'Propriétaires connus'],
            'supplier_master.esg.option.public_register' => ['Registro pubblico', 'Public register', 'Öffentliches Register', 'Registre public'],
            'supplier_master.esg.option.unstable' => ['Instabile', 'Unstable', 'Instabil', 'Instable'],
            'supplier_master.esg.option.stable' => ['Stabile', 'Stable', 'Stabil', 'Stable'],
            'supplier_master.esg.option.strong' => ['Solida', 'Strong', 'Solide', 'Solide'],
            'supplier_master.esg.option.audit' => ['Audit', 'Audit', 'Audit', 'Audit'],
            'supplier_master.esg.option.contract_clauses' => ['Clausole contrattuali', 'Contract clauses', 'Vertragsklauseln', 'Clauses contractuelles'],
            'supplier_master.esg.option.certifications' => ['Certificazioni', 'Certifications', 'Zertifizierungen', 'Certifications'],
        ];
    }

    /**
     * Italian fiscal regimes (FatturaPA RegimeFiscale), payment reason codes (CausalePagamento) and pension fund types
     * (TipoCassa).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function codes(): array
    {
        $regimes = [
            'RF01' => ['Ordinario', 'Ordinary', 'Ordentlich', 'Ordinaire'],
            'RF02' => ['Contribuenti minimi', 'Minimum taxpayers', 'Kleinstunternehmen', 'Contribuables minimaux'],
            'RF04' => ['Agricoltura e attività connesse e pesca', 'Agriculture, related activities and fishing', 'Landwirtschaft, verwandte Tätigkeiten und Fischerei', 'Agriculture, activités connexes et pêche'],
            'RF05' => ['Vendita sali e tabacchi', 'Sale of salt and tobacco', 'Verkauf von Salz und Tabak', 'Vente de sel et de tabac'],
            'RF06' => ['Commercio di fiammiferi', 'Matches trade', 'Handel mit Streichhölzern', "Commerce d'allumettes"],
            'RF07' => ['Editoria', 'Publishing', 'Verlagswesen', 'Édition'],
            'RF08' => ['Gestione servizi telefonia pubblica', 'Public telephony services', 'Öffentliche Telefondienste', 'Services de téléphonie publique'],
            'RF09' => ['Rivendita documenti di trasporto pubblico e di sosta', 'Resale of public transport and parking tickets', 'Wiederverkauf von Fahrausweisen und Parkscheinen', 'Revente de titres de transport et de stationnement'],
            'RF10' => ['Intrattenimenti, giochi e altre attività', 'Entertainment, games and other activities', 'Unterhaltung, Spiele und andere Tätigkeiten', 'Divertissements, jeux et autres activités'],
            'RF11' => ['Agenzie viaggi e turismo', 'Travel and tourism agencies', 'Reise- und Tourismusagenturen', 'Agences de voyage et de tourisme'],
            'RF12' => ['Agriturismo', 'Farm holidays', 'Agritourismus', 'Agritourisme'],
            'RF13' => ['Vendite a domicilio', 'Door-to-door sales', 'Haustürverkäufe', 'Ventes à domicile'],
            'RF14' => ['Rivendita beni usati, oggetti d\'arte, antiquariato', 'Resale of used goods, art and antiques', 'Wiederverkauf von Gebrauchtwaren, Kunst und Antiquitäten', 'Revente de biens d\'occasion, art et antiquités'],
            'RF15' => ['Agenzie di vendite all\'asta', 'Auction agencies', 'Versteigerungsagenturen', 'Agences de ventes aux enchères'],
            'RF16' => ['IVA per cassa PA', 'Cash-basis VAT for public bodies', 'Umsatzsteuer nach vereinnahmten Entgelten (öffentliche Hand)', 'TVA de caisse pour les administrations publiques'],
            'RF17' => ['IVA per cassa', 'Cash-basis VAT', 'Umsatzsteuer nach vereinnahmten Entgelten', 'TVA de caisse'],
            'RF18' => ['Altro', 'Other', 'Andere', 'Autre'],
            'RF19' => ['Regime forfettario', 'Flat-rate regime', 'Pauschalregime', 'Régime forfaitaire'],
        ];

        $reasons = [
            'A' => ['Prestazioni di lavoro autonomo rientranti nell\'esercizio di arti o professioni abituale', 'Self-employed services in the habitual exercise of arts or professions', 'Selbständige Leistungen in der gewohnheitsmässigen Ausübung von Kunst oder Beruf', 'Prestations de travail indépendant dans l\'exercice habituel d\'arts ou de professions'],
            'B' => ['Utilizzazione economica di opere dell\'ingegno, brevetti industriali e simili', 'Economic use of intellectual works, industrial patents and the like', 'Wirtschaftliche Verwertung von Werken, Patenten und Ähnlichem', 'Exploitation économique d\'œuvres de l\'esprit, brevets industriels et similaires'],
            'C' => ['Utili derivanti da contratti di associazione in partecipazione', 'Profits from joint-venture participation contracts', 'Gewinne aus stillen Gesellschaften', 'Bénéfices issus de contrats d\'association en participation'],
            'D' => ['Utili spettanti ai soci promotori e ai soci fondatori delle società di capitali', 'Profits due to promoter and founder shareholders of companies', 'Gewinne der Gründer und Initiatoren von Kapitalgesellschaften', 'Bénéfices revenant aux associés promoteurs et fondateurs de sociétés de capitaux'],
            'E' => ['Levata di protesti cambiari da parte dei segretari comunali', 'Protests of bills raised by municipal secretaries', 'Wechselproteste durch Gemeindeschreiber', 'Protêts de lettres de change levés par les secrétaires communaux'],
            'G' => ['Indennità corrisposte per la cessazione di attività sportiva professionale', 'Indemnities for the end of professional sports activity', 'Entschädigungen für die Beendigung der Profisporttätigkeit', 'Indemnités pour la cessation d\'une activité sportive professionnelle'],
            'H' => ['Indennità corrisposte per la cessazione dei rapporti di agenzia', 'Indemnities for the termination of agency relationships', 'Entschädigungen für die Beendigung von Agenturverhältnissen', 'Indemnités pour la cessation des relations d\'agence'],
            'I' => ['Indennità corrisposte per la cessazione da funzioni notarili', 'Indemnities for the end of notarial functions', 'Entschädigungen für die Beendigung notarieller Funktionen', 'Indemnités pour la cessation de fonctions notariales'],
            'L' => ['Utilizzazione economica di opere dell\'ingegno da parte di soggetto diverso dall\'autore', 'Economic use of intellectual works by someone other than the author', 'Wirtschaftliche Verwertung von Werken durch Dritte', 'Exploitation économique d\'œuvres de l\'esprit par une personne autre que l\'auteur'],
            'L1' => ['Redditi derivanti dall\'utilizzazione economica di opere dell\'ingegno percepiti da eredi e legatari', 'Income from intellectual works received by heirs and legatees', 'Einkünfte aus Werken, die Erben und Vermächtnisnehmer beziehen', 'Revenus d\'œuvres de l\'esprit perçus par des héritiers et légataires'],
            'M' => ['Prestazioni di lavoro autonomo non esercitate abitualmente', 'Self-employed services not habitually exercised', 'Nicht gewohnheitsmässig erbrachte selbständige Leistungen', 'Prestations de travail indépendant non exercées habituellement'],
            'M1' => ['Redditi derivanti dall\'assunzione di obblighi di fare, non fare o permettere', 'Income from obligations to do, not do or permit', 'Einkünfte aus Verpflichtungen zum Tun, Unterlassen oder Dulden', 'Revenus issus d\'obligations de faire, ne pas faire ou permettre'],
            'M2' => ['Prestazioni di lavoro autonomo per cui è dovuta la contribuzione alla Gestione Separata INPS', 'Self-employed services subject to INPS Separate Management contributions', 'Selbständige Leistungen mit Beiträgen an die getrennte INPS-Verwaltung', 'Prestations indépendantes soumises aux cotisations à la gestion séparée INPS'],
            'N' => ['Indennità di trasferta, rimborso forfetario di spese, premi e compensi a sportivi dilettanti', 'Travel allowances, flat-rate expense refunds, prizes and fees to amateur sportspeople', 'Reisespesen, Pauschalspesen, Prämien und Honorare für Amateursportler', 'Indemnités de déplacement, remboursements forfaitaires, primes et rémunérations de sportifs amateurs'],
            'O' => ['Prestazioni di lavoro autonomo non esercitate abitualmente, senza obbligo di contribuzione', 'Occasional self-employed services without contribution obligation', 'Gelegentliche selbständige Leistungen ohne Beitragspflicht', 'Prestations indépendantes occasionnelles sans obligation de cotisation'],
            'O1' => ['Redditi derivanti dall\'assunzione di obblighi di fare, non fare o permettere, senza obbligo di contribuzione', 'Income from obligations to do, not do or permit, without contribution obligation', 'Einkünfte aus Verpflichtungen zum Tun, Unterlassen oder Dulden ohne Beitragspflicht', 'Revenus d\'obligations de faire, ne pas faire ou permettre, sans obligation de cotisation'],
            'P' => ['Compensi corrisposti a non residenti per l\'uso di attrezzature nel territorio dello Stato', 'Fees paid to non-residents for the use of equipment in Italy', 'Entschädigungen an Gebietsfremde für die Nutzung von Ausrüstung in Italien', 'Rémunérations versées à des non-résidents pour l\'usage d\'équipements en Italie'],
            'Q' => ['Provvigioni corrisposte ad agente o rappresentante di commercio monomandatario', 'Commissions paid to a single-principal sales agent or representative', 'Provisionen an einen Einfirmenvertreter', 'Commissions versées à un agent ou représentant commercial monomandataire'],
            'R' => ['Provvigioni corrisposte ad agente o rappresentante di commercio plurimandatario', 'Commissions paid to a multi-principal sales agent or representative', 'Provisionen an einen Mehrfirmenvertreter', 'Commissions versées à un agent ou représentant commercial multimandataire'],
            'S' => ['Provvigioni corrisposte a commissionario', 'Commissions paid to a commission agent', 'Provisionen an einen Kommissionär', 'Commissions versées à un commissionnaire'],
            'T' => ['Provvigioni corrisposte a mediatore', 'Commissions paid to a broker', 'Provisionen an einen Makler', 'Commissions versées à un courtier'],
            'U' => ['Provvigioni corrisposte a procacciatore di affari', 'Commissions paid to a business finder', 'Provisionen an einen Geschäftsvermittler', 'Commissions versées à un apporteur d\'affaires'],
            'V' => ['Provvigioni corrisposte a incaricato per la vendita a domicilio e per la vendita porta a porta', 'Commissions paid to door-to-door sales agents', 'Provisionen an Beauftragte für den Haustürverkauf', 'Commissions versées aux démarcheurs de vente à domicile'],
            'V1' => ['Redditi derivanti da attività commerciali non esercitate abitualmente', 'Income from commercial activities not habitually exercised', 'Einkünfte aus nicht gewohnheitsmässigen Handelstätigkeiten', 'Revenus d\'activités commerciales non exercées habituellement'],
            'V2' => ['Redditi derivanti dalle prestazioni non esercitate abitualmente rese dagli incaricati alle vendite a domicilio', 'Income from non-habitual services by door-to-door sales agents', 'Einkünfte aus nicht gewohnheitsmässigen Leistungen von Haustürverkäufern', 'Revenus de prestations non habituelles des démarcheurs à domicile'],
            'W' => ['Corrispettivi dovuti dal committente alle imprese appaltatrici ex art. 25-ter DPR 600/1973', 'Consideration due by the principal to contractors (art. 25-ter DPR 600/1973)', 'Vergütungen des Auftraggebers an Auftragnehmer (Art. 25-ter DPR 600/1973)', 'Rémunérations dues par le donneur d\'ordre aux entreprises sous-traitantes (art. 25-ter DPR 600/1973)'],
            'X' => ['Canoni corrisposti nel 2004 da società o enti residenti ad altre società UE', 'Royalties paid in 2004 by resident companies to other EU companies', 'Lizenzgebühren, die 2004 von ansässigen Gesellschaften an andere EU-Gesellschaften gezahlt wurden', 'Redevances versées en 2004 par des sociétés résidentes à d\'autres sociétés de l\'UE'],
            'Y' => ['Canoni corrisposti dopo il 2004 da società o enti residenti ad altre società UE', 'Royalties paid after 2004 by resident companies to other EU companies', 'Lizenzgebühren, die nach 2004 von ansässigen Gesellschaften an andere EU-Gesellschaften gezahlt wurden', 'Redevances versées après 2004 par des sociétés résidentes à d\'autres sociétés de l\'UE'],
            'ZO' => ['Titolo diverso dai precedenti', 'Reason other than the above', 'Anderer Grund als die vorstehenden', 'Motif autre que les précédents'],
        ];

        $funds = [
            'TC01' => ['Cassa nazionale previdenza e assistenza avvocati e procuratori legali', 'National pension and assistance fund for lawyers', 'Nationale Vorsorge- und Fürsorgekasse der Rechtsanwälte', 'Caisse nationale de prévoyance et d\'assistance des avocats'],
            'TC02' => ['Cassa previdenza dottori commercialisti', 'Pension fund of chartered accountants', 'Vorsorgekasse der Wirtschaftsprüfer', 'Caisse de prévoyance des experts-comptables'],
            'TC03' => ['Cassa previdenza e assistenza geometri', 'Pension and assistance fund for surveyors', 'Vorsorge- und Fürsorgekasse der Geometer', 'Caisse de prévoyance et d\'assistance des géomètres'],
            'TC04' => ['Cassa nazionale previdenza e assistenza ingegneri e architetti liberi professionisti', 'National pension fund for freelance engineers and architects', 'Nationale Vorsorgekasse der freiberuflichen Ingenieure und Architekten', 'Caisse nationale de prévoyance des ingénieurs et architectes libéraux'],
            'TC05' => ['Cassa nazionale del notariato', 'National notaries fund', 'Nationale Notarkasse', 'Caisse nationale du notariat'],
            'TC06' => ['Cassa nazionale previdenza e assistenza ragionieri e periti commerciali', 'National pension fund for accountants and commercial experts', 'Nationale Vorsorgekasse der Buchhalter und Handelsexperten', 'Caisse nationale de prévoyance des comptables et experts commerciaux'],
            'TC07' => ['Ente nazionale assistenza agenti e rappresentanti di commercio (ENASARCO)', 'National assistance body for sales agents and representatives (ENASARCO)', 'Nationale Fürsorgestelle für Handelsvertreter (ENASARCO)', 'Organisme national d\'assistance des agents commerciaux (ENASARCO)'],
            'TC08' => ['Ente nazionale previdenza e assistenza consulenti del lavoro (ENPACL)', 'National pension body for labour consultants (ENPACL)', 'Nationale Vorsorgestelle der Arbeitsberater (ENPACL)', 'Organisme national de prévoyance des conseillers du travail (ENPACL)'],
            'TC09' => ['Ente nazionale previdenza e assistenza medici (ENPAM)', 'National pension body for physicians (ENPAM)', 'Nationale Vorsorgestelle der Ärzte (ENPAM)', 'Organisme national de prévoyance des médecins (ENPAM)'],
            'TC10' => ['Ente nazionale previdenza e assistenza farmacisti (ENPAF)', 'National pension body for pharmacists (ENPAF)', 'Nationale Vorsorgestelle der Apotheker (ENPAF)', 'Organisme national de prévoyance des pharmaciens (ENPAF)'],
            'TC11' => ['Ente nazionale previdenza e assistenza veterinari (ENPAV)', 'National pension body for veterinarians (ENPAV)', 'Nationale Vorsorgestelle der Tierärzte (ENPAV)', 'Organisme national de prévoyance des vétérinaires (ENPAV)'],
            'TC12' => ['Ente nazionale previdenza e assistenza per gli impiegati dell\'agricoltura (ENPAIA)', 'National pension body for agricultural employees (ENPAIA)', 'Nationale Vorsorgestelle der Landwirtschaftsangestellten (ENPAIA)', 'Organisme national de prévoyance des employés agricoles (ENPAIA)'],
            'TC13' => ['Fondo previdenza impiegati imprese di spedizione e agenzie marittime', 'Pension fund for employees of forwarding companies and shipping agencies', 'Vorsorgefonds der Angestellten von Speditions- und Schifffahrtsagenturen', 'Fonds de prévoyance des employés des entreprises de transit et agences maritimes'],
            'TC14' => ['Istituto nazionale previdenza giornalisti italiani (INPGI)', 'National pension institute for Italian journalists (INPGI)', 'Nationales Vorsorgeinstitut der italienischen Journalisten (INPGI)', 'Institut national de prévoyance des journalistes italiens (INPGI)'],
            'TC15' => ['Opera nazionale assistenza orfani sanitari italiani (ONAOSI)', 'National assistance body for orphans of Italian health workers (ONAOSI)', 'Nationale Fürsorgestelle für Waisen italienischer Gesundheitsberufe (ONAOSI)', 'Œuvre nationale d\'assistance aux orphelins de la santé italienne (ONAOSI)'],
            'TC16' => ['Cassa autonoma assistenza integrativa giornalisti italiani (CASAGIT)', 'Autonomous supplementary assistance fund for Italian journalists (CASAGIT)', 'Autonome Zusatzfürsorgekasse der italienischen Journalisten (CASAGIT)', 'Caisse autonome d\'assistance complémentaire des journalistes italiens (CASAGIT)'],
            'TC17' => ['Ente previdenza periti industriali e periti industriali laureati (EPPI)', 'Pension body for industrial experts and graduate industrial experts (EPPI)', 'Vorsorgestelle der Industrieexperten (EPPI)', 'Organisme de prévoyance des experts industriels (EPPI)'],
            'TC18' => ['Ente previdenza e assistenza pluricategoriale (EPAP)', 'Multi-category pension and assistance body (EPAP)', 'Mehrkategorien-Vorsorge- und Fürsorgestelle (EPAP)', 'Organisme pluricatégoriel de prévoyance et d\'assistance (EPAP)'],
            'TC19' => ['Ente nazionale previdenza e assistenza biologi (ENPAB)', 'National pension and assistance body for biologists (ENPAB)', 'Nationale Vorsorge- und Fürsorgestelle der Biologen (ENPAB)', 'Organisme national de prévoyance et d\'assistance des biologistes (ENPAB)'],
            'TC20' => ['Ente nazionale previdenza e assistenza della professione infermieristica (ENPAPI)', 'National pension and assistance body for nurses (ENPAPI)', 'Nationale Vorsorge- und Fürsorgestelle der Pflegefachpersonen (ENPAPI)', 'Organisme national de prévoyance et d\'assistance des infirmiers (ENPAPI)'],
            'TC21' => ['Ente nazionale previdenza e assistenza psicologi (ENPAP)', 'National pension and assistance body for psychologists (ENPAP)', 'Nationale Vorsorge- und Fürsorgestelle der Psychologen (ENPAP)', 'Organisme national de prévoyance et d\'assistance des psychologues (ENPAP)'],
            'TC22' => ['INPS', 'INPS', 'INPS', 'INPS'],
        ];

        $entries = [];

        foreach ($regimes as $code => $texts) {
            $entries['supplier_master.regime.'.$code] = $texts;
        }

        foreach ($reasons as $code => $texts) {
            $entries['supplier_master.reasonCode.'.$code] = $texts;
        }

        foreach ($funds as $code => $texts) {
            $entries['supplier_master.pensionFund.'.$code] = $texts;
        }

        return $entries;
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
            default => 1,
        };

        return array_map(static fn (array $texts): string => $texts[$index], self::definitions());
    }
}
