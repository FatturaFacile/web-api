<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of Master Data Management (Mod 145, Issue #391): the "Create from official registry" search bar of the customer and supplier forms (ZEFIX / UID-Register
 * for Switzerland, Registro Imprese / INI-PEC for Italy, VIES for the European Union), the duplicate alert and the pre-save warning, the side-by-side merge wizard
 * and the Deduplication Center with the merge audit log.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal acronyms (ZEFIX, UID, VIES, REA, SDI, PEC, INI-PEC, IBAN, P/IVA, CF, AVS) stay untranslated. Placeholders are written {name}.
 * The API codes (mdm.messages.* and mdm.errors.*) are served by the backend language files and are not repeated here.
 */
final class MasterDataManagementFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::registry(),
            self::registryValues(),
            self::duplicates(),
            self::wizard(),
            self::center(),
            self::fields(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.MDM' => ['Dati anagrafici (MDM)', 'Master data (MDM)', 'Stammdaten (MDM)', 'Données de référence (MDM)'],
            'NAV.MDM_DEDUP' => ['Centro deduplica', 'Deduplication center', 'Duplikat-Zentrum', 'Centre de déduplication'],
            'PAGE_TITLE.MDM_DEDUP' => ['Centro deduplica e storico delle unioni', 'Deduplication center and merge history', 'Duplikat-Zentrum und Zusammenführungsverlauf', 'Centre de déduplication et historique des fusions'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function registry(): array
    {
        return [
            'MDM.UI.registry.title' => ['Crea da Registro Ufficiale CH/IT/UE', 'Create from official registry CH/IT/EU', 'Aus offiziellem Register CH/IT/EU erstellen', 'Créer depuis le registre officiel CH/IT/UE'],
            'MDM.UI.registry.subtitle' => ['Cerca per UID, partita IVA, codice fiscale o ragione sociale e compila l’anagrafica con i dati certificati.', 'Search by UID, VAT number, tax code or company name and fill the record with the certified data.', 'Suchen Sie nach UID, MWST-Nummer, Steuercode oder Firmenname und füllen Sie den Datensatz mit den beglaubigten Daten.', 'Recherchez par UID, numéro de TVA, code fiscal ou raison sociale et remplissez la fiche avec les données certifiées.'],
            'MDM.UI.registry.placeholder' => ['CHE-123.456.789, IT01234567890, codice fiscale o ragione sociale', 'CHE-123.456.789, IT01234567890, tax code or company name', 'CHE-123.456.789, IT01234567890, Steuercode oder Firmenname', 'CHE-123.456.789, IT01234567890, code fiscal ou raison sociale'],
            'MDM.UI.registry.scope.label' => ['Registro', 'Registry', 'Register', 'Registre'],
            'MDM.UI.registry.scope.auto' => ['Automatico', 'Auto', 'Automatisch', 'Automatique'],
            'MDM.UI.registry.scope.ch' => ['CH (ZEFIX / UID)', 'CH (ZEFIX / UID)', 'CH (ZEFIX / UID)', 'CH (ZEFIX / UID)'],
            'MDM.UI.registry.scope.it' => ['IT (Registro Imprese / SDI / PEC)', 'IT (Business Register / SDI / PEC)', 'IT (Handelsregister / SDI / PEC)', 'IT (Registre des entreprises / SDI / PEC)'],
            'MDM.UI.registry.scope.eu' => ['UE (VIES)', 'EU (VIES)', 'EU (VIES)', 'UE (VIES)'],
            'MDM.UI.registry.minChars' => ['Digita almeno 3 caratteri per cercare nei registri ufficiali.', 'Type at least 3 characters to search the official registries.', 'Geben Sie mindestens 3 Zeichen ein, um in den offiziellen Registern zu suchen.', 'Saisissez au moins 3 caractères pour rechercher dans les registres officiels.'],
            'MDM.UI.registry.searching' => ['Ricerca nei registri ufficiali…', 'Searching the official registries…', 'Suche in den offiziellen Registern…', 'Recherche dans les registres officiels…'],
            'MDM.UI.registry.noResults' => ['Nessuna azienda trovata nei registri ufficiali.', 'No company found in the official registries.', 'Kein Unternehmen in den offiziellen Registern gefunden.', 'Aucune entreprise trouvée dans les registres officiels.'],
            'MDM.UI.registry.error' => ['La ricerca nei registri non è riuscita. Riprova tra poco.', 'The registry search failed. Try again shortly.', 'Die Registersuche ist fehlgeschlagen. Versuchen Sie es in Kürze erneut.', 'La recherche dans les registres a échoué. Réessayez dans un instant.'],
            'MDM.UI.registry.warning.unavailable' => ['Il registro {registry} non risponde: i risultati potrebbero essere incompleti.', 'The {registry} registry is not answering: the results may be incomplete.', 'Das Register {registry} antwortet nicht: Die Ergebnisse könnten unvollständig sein.', 'Le registre {registry} ne répond pas : les résultats peuvent être incomplets.'],
            'MDM.UI.registry.warning.circuitOpen' => ['Il registro {registry} è temporaneamente sospeso dopo errori ripetuti.', 'The {registry} registry is temporarily suspended after repeated errors.', 'Das Register {registry} ist nach wiederholten Fehlern vorübergehend ausgesetzt.', 'Le registre {registry} est temporairement suspendu après des erreurs répétées.'],
            'MDM.UI.registry.fromCache' => ['Risultato in cache', 'Cached result', 'Zwischengespeichertes Ergebnis', 'Résultat en cache'],
            'MDM.UI.registry.noName' => ['(denominazione non fornita dal registro)', '(name not provided by the registry)', '(Name vom Register nicht angegeben)', '(dénomination non fournie par le registre)'],
            'MDM.UI.registry.useResult' => ['Compila la scheda', 'Fill the form', 'Formular ausfüllen', 'Remplir la fiche'],
            'MDM.UI.registry.autofilled' => ['Compilati {count} campi dai dati certificati del registro {source}.', 'Filled {count} fields from the certified {source} registry data.', '{count} Felder aus den beglaubigten Daten des Registers {source} ausgefüllt.', '{count} champs remplis avec les données certifiées du registre {source}.'],
            'MDM.UI.registry.fromRegistry' => ['Da registro ufficiale', 'From official registry', 'Aus offiziellem Register', 'Depuis le registre officiel'],
            'MDM.UI.registry.verifiedAt' => ['Verificato il {date}', 'Verified on {date}', 'Geprüft am {date}', 'Vérifié le {date}'],
            'MDM.UI.registry.source.SwissZefixUidBfs' => ['ZEFIX / UID-Register', 'ZEFIX / UID Register', 'ZEFIX / UID-Register', 'ZEFIX / Registre IDE'],
            'MDM.UI.registry.source.ItalianBusinessRegisterCciaa' => ['Registro Imprese', 'Italian Business Register', 'Italienisches Handelsregister', 'Registre des entreprises italien'],
            'MDM.UI.registry.source.EuViesVat' => ['VIES', 'VIES', 'VIES', 'VIES'],
            'MDM.UI.registry.registryName.ch' => ['ZEFIX / UID', 'ZEFIX / UID', 'ZEFIX / UID', 'ZEFIX / IDE'],
            'MDM.UI.registry.registryName.it' => ['Registro Imprese / VIES', 'Business Register / VIES', 'Handelsregister / VIES', 'Registre des entreprises / VIES'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function registryValues(): array
    {
        return [
            'MDM.UI.legalForm.SA_AG' => ['SA / AG', 'SA / AG', 'AG / SA', 'SA / AG'],
            'MDM.UI.legalForm.Sagl_GmbH' => ['Sagl / GmbH', 'Sagl / GmbH', 'GmbH / Sagl', 'Sàrl / GmbH'],
            'MDM.UI.legalForm.SRL' => ['S.r.l.', 'S.r.l.', 'S.r.l.', 'S.r.l.'],
            'MDM.UI.legalForm.SPA' => ['S.p.A.', 'S.p.A.', 'S.p.A.', 'S.p.A.'],
            'MDM.UI.legalForm.DittaIndividuale' => ['Ditta individuale', 'Sole proprietorship', 'Einzelunternehmen', 'Entreprise individuelle'],
            'MDM.UI.legalForm.Other' => ['Altra forma giuridica', 'Other legal form', 'Andere Rechtsform', 'Autre forme juridique'],
            'MDM.UI.vatStatus.Active' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'MDM.UI.vatStatus.Inactive' => ['Inattiva', 'Inactive', 'Inaktiv', 'Inactive'],
            'MDM.UI.vatStatus.Liquidation' => ['In liquidazione', 'In liquidation', 'In Liquidation', 'En liquidation'],
            'MDM.UI.vatStatus.Ceased' => ['Cessata', 'Ceased', 'Gelöscht', 'Radiée'],
            'MDM.UI.vatStatus.Unknown' => ['Stato sconosciuto', 'Unknown status', 'Status unbekannt', 'Statut inconnu'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function duplicates(): array
    {
        return [
            'MDM.UI.duplicates.checking' => ['Controllo dei duplicati…', 'Checking for duplicates…', 'Duplikatprüfung…', 'Contrôle des doublons…'],
            'MDM.UI.duplicates.alertTitle' => ['Possibile anagrafica duplicata', 'Possible duplicate record', 'Möglicher doppelter Datensatz', 'Fiche en double possible'],
            'MDM.UI.duplicates.alertDescription' => ['Trovate {count} anagrafiche simili a quella che stai inserendo.', 'Found {count} records similar to the one you are entering.', '{count} ähnliche Datensätze zu dem gefunden, den Sie erfassen.', '{count} fiches similaires à celle que vous saisissez ont été trouvées.'],
            'MDM.UI.duplicates.score' => ['Somiglianza {score}%', 'Similarity {score}%', 'Ähnlichkeit {score}%', 'Similarité {score}%'],
            'MDM.UI.duplicates.reason.ExactVatMatch' => ['Stessa partita IVA / UID', 'Exact VAT / UID match', 'Gleiche MWST-Nummer / UID', 'Même numéro de TVA / IDE'],
            'MDM.UI.duplicates.reason.ExactTaxCodeMatch' => ['Stesso codice fiscale', 'Same tax code', 'Gleicher Steuercode', 'Même code fiscal'],
            'MDM.UI.duplicates.reason.FuzzyNameTrigram' => ['Ragione sociale simile', 'Similar legal name', 'Ähnlicher Firmenname', 'Raison sociale similaire'],
            'MDM.UI.duplicates.reason.PhoneticMatch' => ['Suono simile del nome', 'Name sounds alike', 'Name klingt ähnlich', 'Nom à la sonorité proche'],
            'MDM.UI.duplicates.reason.SameIban' => ['Stesso IBAN', 'Same IBAN', 'Gleiche IBAN', 'Même IBAN'],
            'MDM.UI.duplicates.reason.SamePhoneOrDomain' => ['Stesso telefono o dominio email', 'Same phone or email domain', 'Gleiche Telefonnummer oder E-Mail-Domain', 'Même téléphone ou domaine e-mail'],
            'MDM.UI.duplicates.action.openMerge' => ['Apri la procedura di unione', 'Open the side-by-side merge wizard', 'Zusammenführungs-Assistent öffnen', 'Ouvrir l’assistant de fusion'],
            'MDM.UI.duplicates.action.view' => ['Vedi anagrafica esistente', 'View existing partner', 'Bestehenden Partner anzeigen', 'Voir la fiche existante'],
            'MDM.UI.duplicates.action.ignore' => ['Ignora e salva comunque', 'Ignore and save anyway', 'Ignorieren und trotzdem speichern', 'Ignorer et enregistrer quand même'],
            'MDM.UI.duplicates.action.cancel' => ['Torna alla modifica', 'Back to editing', 'Zurück zur Bearbeitung', 'Retour à la modification'],
            'MDM.UI.duplicates.modal.title' => ['Esistono anagrafiche simili', 'Similar records exist', 'Es gibt ähnliche Datensätze', 'Des fiches similaires existent'],
            'MDM.UI.duplicates.modal.message' => ['Prima di salvare, controlla se si tratta della stessa azienda: un duplicato divide fatture, ordini e saldi su due anagrafiche.', 'Before saving, check whether this is the same company: a duplicate splits invoices, orders and balances across two records.', 'Prüfen Sie vor dem Speichern, ob es sich um dasselbe Unternehmen handelt: Ein Duplikat teilt Rechnungen, Aufträge und Salden auf zwei Datensätze auf.', 'Avant d’enregistrer, vérifiez s’il s’agit de la même entreprise : un doublon répartit factures, commandes et soldes sur deux fiches.'],
            'MDM.UI.duplicates.modal.keepBothRecorded' => ['La decisione “mantieni entrambe” è stata registrata.', 'The “keep both” decision was recorded.', 'Die Entscheidung „beide behalten“ wurde erfasst.', 'La décision « conserver les deux » a été enregistrée.'],
            'MDM.UI.duplicates.checkFailed' => ['Il controllo dei duplicati non è riuscito: puoi salvare, ma verifica a mano.', 'The duplicate check failed: you can save, but check by hand.', 'Die Duplikatprüfung ist fehlgeschlagen: Sie können speichern, prüfen Sie aber manuell.', 'Le contrôle des doublons a échoué : vous pouvez enregistrer, mais vérifiez à la main.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function wizard(): array
    {
        return [
            'MDM.UI.wizard.title' => ['Unione guidata delle anagrafiche', 'Master data merge wizard', 'Assistent zur Zusammenführung von Stammdaten', 'Assistant de fusion des données de référence'],
            'MDM.UI.wizard.step.select' => ['Anagrafica principale', 'Select the master record', 'Führenden Datensatz wählen', 'Choisir la fiche principale'],
            'MDM.UI.wizard.step.resolve' => ['Risoluzione dei conflitti', 'Resolve conflicts', 'Konflikte lösen', 'Résoudre les conflits'],
            'MDM.UI.wizard.step.confirm' => ['Conferma e riepilogo', 'Confirm and summary', 'Bestätigen und Zusammenfassung', 'Confirmer et récapitulatif'],
            'MDM.UI.wizard.select.help' => ['Scegli quale anagrafica sopravvive: le altre vengono assorbite e i loro documenti passano a quella scelta.', 'Choose which record survives: the others are absorbed and their documents move to the chosen one.', 'Wählen Sie, welcher Datensatz bestehen bleibt: Die anderen werden übernommen und ihre Belege wandern zum gewählten.', 'Choisissez la fiche conservée : les autres sont absorbées et leurs documents passent à la fiche choisie.'],
            'MDM.UI.wizard.select.survivor' => ['Anagrafica che sopravvive', 'Surviving record', 'Bestehender Datensatz', 'Fiche conservée'],
            'MDM.UI.wizard.select.absorbed' => ['Verrà assorbita', 'Will be absorbed', 'Wird übernommen', 'Sera absorbée'],
            'MDM.UI.wizard.select.makeSurvivor' => ['Usa come principale', 'Use as master', 'Als führend verwenden', 'Utiliser comme principale'],
            'MDM.UI.wizard.linked.title' => ['Documenti collegati che verranno spostati', 'Linked documents that will be moved', 'Verknüpfte Belege, die verschoben werden', 'Documents liés qui seront déplacés'],
            'MDM.UI.wizard.linked.invoices' => ['Fatture e note di credito', 'Invoices and credit notes', 'Rechnungen und Gutschriften', 'Factures et notes de crédit'],
            'MDM.UI.wizard.linked.orders' => ['Ordini e offerte', 'Orders and quotes', 'Aufträge und Offerten', 'Commandes et offres'],
            'MDM.UI.wizard.linked.ledger' => ['Scritture contabili', 'Ledger entries', 'Buchungen', 'Écritures comptables'],
            'MDM.UI.wizard.linked.contacts' => ['Persone di contatto', 'Contact persons', 'Kontaktpersonen', 'Personnes de contact'],
            'MDM.UI.wizard.linked.addresses' => ['Indirizzi', 'Addresses', 'Adressen', 'Adresses'],
            'MDM.UI.wizard.linked.other' => ['Altri collegamenti', 'Other links', 'Weitere Verknüpfungen', 'Autres liens'],
            'MDM.UI.wizard.resolve.help' => ['Per ogni campo che differisce scegli il valore da conservare. I campi vuoti del principale vengono completati in automatico.', 'For each field that differs, choose the value to keep. Empty fields of the master are completed automatically.', 'Wählen Sie für jedes abweichende Feld den beizubehaltenden Wert. Leere Felder des führenden Datensatzes werden automatisch ergänzt.', 'Pour chaque champ qui diffère, choisissez la valeur à conserver. Les champs vides de la fiche principale sont complétés automatiquement.'],
            'MDM.UI.wizard.resolve.field' => ['Campo', 'Field', 'Feld', 'Champ'],
            'MDM.UI.wizard.resolve.takeAllLeft' => ['Prendi tutto da sinistra', 'Take all left', 'Alle links übernehmen', 'Tout prendre à gauche'],
            'MDM.UI.wizard.resolve.takeAllRight' => ['Prendi tutto da destra', 'Take all right', 'Alle rechts übernehmen', 'Tout prendre à droite'],
            'MDM.UI.wizard.resolve.onlyDifferences' => ['Solo i campi diversi', 'Only differing fields', 'Nur abweichende Felder', 'Seuls les champs différents'],
            'MDM.UI.wizard.resolve.identical' => ['Identico', 'Identical', 'Identisch', 'Identique'],
            'MDM.UI.wizard.resolve.empty' => ['(vuoto)', '(empty)', '(leer)', '(vide)'],
            'MDM.UI.wizard.resolve.noConflicts' => ['Nessun conflitto: le anagrafiche non hanno valori diversi.', 'No conflicts: the records have no differing values.', 'Keine Konflikte: Die Datensätze haben keine abweichenden Werte.', 'Aucun conflit : les fiches n’ont pas de valeurs différentes.'],
            'MDM.UI.wizard.resolve.ibanMasked' => ['L’IBAN è mostrato mascherato.', 'The IBAN is shown masked.', 'Die IBAN wird maskiert angezeigt.', 'L’IBAN est affiché masqué.'],
            'MDM.UI.wizard.confirm.warning' => ['L’unione è atomica e definitiva: sposta tutta la storia contabile e documentale sull’anagrafica principale e archivia le altre. Tutto viene registrato nel registro di audit.', 'The merge is atomic and final: it moves all accounting and document history to the master record and archives the others. Everything is recorded in the audit log.', 'Die Zusammenführung ist atomar und endgültig: Sie verschiebt die gesamte Buchhaltungs- und Belegshistorie auf den führenden Datensatz und archiviert die anderen. Alles wird im Audit-Protokoll erfasst.', 'La fusion est atomique et définitive : elle déplace tout l’historique comptable et documentaire vers la fiche principale et archive les autres. Tout est consigné dans le journal d’audit.'],
            'MDM.UI.wizard.confirm.summary' => ['Riepilogo', 'Summary', 'Zusammenfassung', 'Récapitulatif'],
            'MDM.UI.wizard.confirm.keeps' => ['Anagrafica principale: {name}', 'Master record: {name}', 'Führender Datensatz: {name}', 'Fiche principale : {name}'],
            'MDM.UI.wizard.confirm.absorbs' => ['Verranno assorbite: {names}', 'To be absorbed: {names}', 'Werden übernommen: {names}', 'Seront absorbées : {names}'],
            'MDM.UI.wizard.confirm.fieldsChosen' => ['{count} campi scelti dall’altra anagrafica', '{count} fields taken from the other record', '{count} Felder vom anderen Datensatz übernommen', '{count} champs repris de l’autre fiche'],
            'MDM.UI.wizard.confirm.acknowledge' => ['Ho verificato e voglio unire le anagrafiche', 'I have checked and want to merge the records', 'Ich habe geprüft und möchte die Datensätze zusammenführen', 'J’ai vérifié et je veux fusionner les fiches'],
            'MDM.UI.wizard.action.next' => ['Avanti', 'Next', 'Weiter', 'Suivant'],
            'MDM.UI.wizard.action.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'MDM.UI.wizard.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'MDM.UI.wizard.action.execute' => ['Esegui l’unione', 'Run the merge', 'Zusammenführung ausführen', 'Exécuter la fusion'],
            'MDM.UI.wizard.action.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'MDM.UI.wizard.result.title' => ['Unione completata', 'Merge completed', 'Zusammenführung abgeschlossen', 'Fusion terminée'],
            'MDM.UI.wizard.result.summary' => ['{count} anagrafiche assorbite: {invoices} fatture, {orders} ordini e {ledger} scritture contabili spostati.', '{count} records absorbed: {invoices} invoices, {orders} orders and {ledger} ledger entries moved.', '{count} Datensätze übernommen: {invoices} Rechnungen, {orders} Aufträge und {ledger} Buchungen verschoben.', '{count} fiches absorbées : {invoices} factures, {orders} commandes et {ledger} écritures déplacées.'],
            'MDM.UI.wizard.result.retained' => ['Alcuni documenti già emessi restano intestati all’anagrafica originale perché non modificabili.', 'Some documents already issued stay with the original record because they cannot be changed.', 'Einige bereits ausgestellte Belege bleiben beim ursprünglichen Datensatz, da sie nicht änderbar sind.', 'Certains documents déjà émis restent attachés à la fiche d’origine car ils ne sont pas modifiables.'],
            'MDM.UI.wizard.error' => ['L’unione non è riuscita e non è stato modificato nulla.', 'The merge failed and nothing was changed.', 'Die Zusammenführung ist fehlgeschlagen, es wurde nichts geändert.', 'La fusion a échoué et rien n’a été modifié.'],
            'MDM.UI.wizard.loading' => ['Caricamento delle anagrafiche…', 'Loading the records…', 'Datensätze werden geladen…', 'Chargement des fiches…'],
            'MDM.UI.wizard.minPartners' => ['Servono almeno due anagrafiche per l’unione.', 'At least two records are needed to merge.', 'Für die Zusammenführung sind mindestens zwei Datensätze nötig.', 'Au moins deux fiches sont nécessaires pour fusionner.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function center(): array
    {
        return [
            'MDM.UI.center.title' => ['Centro deduplica', 'Deduplication center', 'Duplikat-Zentrum', 'Centre de déduplication'],
            'MDM.UI.center.subtitle' => ['Rivedi i duplicati trovati dalla scansione e consulta lo storico delle unioni.', 'Review the duplicates found by the scan and inspect the merge history.', 'Prüfen Sie die vom Scan gefundenen Duplikate und sehen Sie den Zusammenführungsverlauf ein.', 'Examinez les doublons trouvés par l’analyse et consultez l’historique des fusions.'],
            'MDM.UI.center.tab.candidates' => ['Duplicati da rivedere', 'Duplicates to review', 'Zu prüfende Duplikate', 'Doublons à examiner'],
            'MDM.UI.center.tab.audits' => ['Storico delle unioni', 'Merge history', 'Zusammenführungsverlauf', 'Historique des fusions'],
            'MDM.UI.center.batch.start' => ['Avvia scansione e arricchimento', 'Start scan and enrichment', 'Scan und Anreicherung starten', 'Lancer l’analyse et l’enrichissement'],
            'MDM.UI.center.batch.help' => ['Verifica le anagrafiche sui registri ufficiali e cerca i duplicati in background.', 'Checks the records against the official registries and looks for duplicates in the background.', 'Prüft die Datensätze gegen die offiziellen Register und sucht im Hintergrund nach Duplikaten.', 'Vérifie les fiches auprès des registres officiels et recherche les doublons en arrière-plan.'],
            'MDM.UI.center.batch.confirm' => ['Avviare la scansione di tutte le anagrafiche?', 'Start the scan of all records?', 'Den Scan aller Datensätze starten?', 'Lancer l’analyse de toutes les fiches ?'],
            'MDM.UI.center.batch.queued' => ['Scansione avviata: i risultati compariranno nell’elenco.', 'Scan started: the results will appear in the list.', 'Scan gestartet: Die Ergebnisse erscheinen in der Liste.', 'Analyse lancée : les résultats apparaîtront dans la liste.'],
            'MDM.UI.center.filter.state' => ['Stato', 'State', 'Status', 'Statut'],
            'MDM.UI.center.filter.source' => ['Origine', 'Source', 'Herkunft', 'Origine'],
            'MDM.UI.center.filter.minScore' => ['Somiglianza minima', 'Minimum similarity', 'Minimale Ähnlichkeit', 'Similarité minimale'],
            'MDM.UI.center.filter.all' => ['Tutti', 'All', 'Alle', 'Tous'],
            'MDM.UI.center.source.batch_scan' => ['Scansione', 'Batch scan', 'Batch-Scan', 'Analyse par lot'],
            'MDM.UI.center.source.pre_save' => ['Prima del salvataggio', 'Before save', 'Vor dem Speichern', 'Avant l’enregistrement'],
            'MDM.UI.center.state.Pending' => ['Da rivedere', 'Pending', 'Offen', 'En attente'],
            'MDM.UI.center.state.Merge' => ['Unite', 'Merged', 'Zusammengeführt', 'Fusionnées'],
            'MDM.UI.center.state.KeepBoth' => ['Mantenute entrambe', 'Kept both', 'Beide behalten', 'Les deux conservées'],
            'MDM.UI.center.state.Discard' => ['Scartato', 'Discarded', 'Verworfen', 'Écarté'],
            'MDM.UI.center.column.partners' => ['Anagrafiche', 'Records', 'Datensätze', 'Fiches'],
            'MDM.UI.center.column.score' => ['Somiglianza', 'Similarity', 'Ähnlichkeit', 'Similarité'],
            'MDM.UI.center.column.reasons' => ['Motivi', 'Reasons', 'Gründe', 'Motifs'],
            'MDM.UI.center.column.state' => ['Stato', 'State', 'Status', 'Statut'],
            'MDM.UI.center.column.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'MDM.UI.center.column.date' => ['Data', 'Date', 'Datum', 'Date'],
            'MDM.UI.center.column.survivor' => ['Principale', 'Master', 'Führend', 'Principale'],
            'MDM.UI.center.column.absorbed' => ['Assorbita', 'Absorbed', 'Übernommen', 'Absorbée'],
            'MDM.UI.center.column.moved' => ['Documenti spostati', 'Documents moved', 'Verschobene Belege', 'Documents déplacés'],
            'MDM.UI.center.column.executedBy' => ['Eseguita da', 'Executed by', 'Ausgeführt von', 'Exécutée par'],
            'MDM.UI.center.action.merge' => ['Unisci…', 'Merge…', 'Zusammenführen…', 'Fusionner…'],
            'MDM.UI.center.action.keepBoth' => ['Mantieni entrambe', 'Keep both', 'Beide behalten', 'Conserver les deux'],
            'MDM.UI.center.action.discard' => ['Scarta', 'Discard', 'Verwerfen', 'Écarter'],
            'MDM.UI.center.action.details' => ['Dettagli', 'Details', 'Details', 'Détails'],
            'MDM.UI.center.action.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'MDM.UI.center.resolved' => ['Decisione registrata.', 'Decision recorded.', 'Entscheidung erfasst.', 'Décision enregistrée.'],
            'MDM.UI.center.empty.candidates' => ['Nessun duplicato da rivedere.', 'No duplicates to review.', 'Keine Duplikate zu prüfen.', 'Aucun doublon à examiner.'],
            'MDM.UI.center.empty.audits' => ['Nessuna unione eseguita finora.', 'No merge has been performed yet.', 'Bisher wurde keine Zusammenführung ausgeführt.', 'Aucune fusion n’a encore été effectuée.'],
            'MDM.UI.center.loadError' => ['Impossibile caricare i dati.', 'The data could not be loaded.', 'Die Daten konnten nicht geladen werden.', 'Impossible de charger les données.'],
            'MDM.UI.center.audit.title' => ['Dettaglio dell’unione', 'Merge details', 'Details der Zusammenführung', 'Détail de la fusion'],
            'MDM.UI.center.audit.resolutions' => ['Scelta dei campi', 'Field choices', 'Feldauswahl', 'Choix des champs'],
            'MDM.UI.center.audit.winner.survivor' => ['Mantenuto dal principale', 'Kept from the master', 'Vom führenden Datensatz behalten', 'Conservé de la fiche principale'],
            'MDM.UI.center.audit.winner.absorbed' => ['Preso dall’anagrafica assorbita', 'Taken from the absorbed record', 'Vom übernommenen Datensatz übernommen', 'Repris de la fiche absorbée'],
            'MDM.UI.center.audit.winner.filled' => ['Completato (era vuoto)', 'Filled in (was empty)', 'Ergänzt (war leer)', 'Complété (était vide)'],
            'MDM.UI.center.audit.snapshot' => ['Copia dell’anagrafica assorbita', 'Snapshot of the absorbed record', 'Kopie des übernommenen Datensatzes', 'Copie de la fiche absorbée'],
            'MDM.UI.center.audit.previous' => ['Valore precedente', 'Previous value', 'Vorheriger Wert', 'Valeur précédente'],
            'MDM.UI.center.audit.new' => ['Nuovo valore', 'New value', 'Neuer Wert', 'Nouvelle valeur'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'MDM.UI.field.company_name' => ['Ragione sociale', 'Legal name', 'Firmenname', 'Raison sociale'],
            'MDM.UI.field.first_name' => ['Nome', 'First name', 'Vorname', 'Prénom'],
            'MDM.UI.field.last_name' => ['Cognome', 'Last name', 'Nachname', 'Nom'],
            'MDM.UI.field.legal_type' => ['Tipo giuridico', 'Legal type', 'Rechtlicher Typ', 'Type juridique'],
            'MDM.UI.field.legal_form' => ['Forma giuridica', 'Legal form', 'Rechtsform', 'Forme juridique'],
            'MDM.UI.field.country' => ['Paese', 'Country', 'Land', 'Pays'],
            'MDM.UI.field.vat_number' => ['Partita IVA / numero IVA', 'VAT number', 'MWST-Nummer', 'Numéro de TVA'],
            'MDM.UI.field.uid_number' => ['UID', 'UID', 'UID', 'IDE'],
            'MDM.UI.field.fiscal_code' => ['Codice fiscale', 'Tax code', 'Steuercode', 'Code fiscal'],
            'MDM.UI.field.eori_number' => ['Numero EORI', 'EORI number', 'EORI-Nummer', 'Numéro EORI'],
            'MDM.UI.field.sdi_code' => ['Codice destinatario SDI', 'SDI recipient code', 'SDI-Empfängercode', 'Code destinataire SDI'],
            'MDM.UI.field.pec' => ['PEC', 'PEC', 'PEC', 'PEC'],
            'MDM.UI.field.email' => ['Email', 'Email', 'E-Mail', 'E-mail'],
            'MDM.UI.field.phone' => ['Telefono', 'Phone', 'Telefon', 'Téléphone'],
            'MDM.UI.field.iban' => ['IBAN', 'IBAN', 'IBAN', 'IBAN'],
            'MDM.UI.field.qr_iban' => ['QR-IBAN', 'QR-IBAN', 'QR-IBAN', 'QR-IBAN'],
            'MDM.UI.field.payment_terms_days' => ['Giorni di pagamento', 'Payment terms (days)', 'Zahlungsfrist (Tage)', 'Délai de paiement (jours)'],
            'MDM.UI.field.payment_term_id' => ['Condizione di pagamento', 'Payment term', 'Zahlungsbedingung', 'Condition de paiement'],
            'MDM.UI.field.price_list_id' => ['Listino', 'Price list', 'Preisliste', 'Liste de prix'],
            'MDM.UI.field.document_language' => ['Lingua dei documenti', 'Document language', 'Belegsprache', 'Langue des documents'],
            'MDM.UI.field.default_incoterm' => ['Incoterm predefinito', 'Default incoterm', 'Standard-Incoterm', 'Incoterm par défaut'],
            'MDM.UI.field.rea_number_province' => ['REA (numero e provincia)', 'REA (number and province)', 'REA (Nummer und Provinz)', 'REA (numéro et province)'],
            'MDM.UI.field.share_capital' => ['Capitale sociale', 'Share capital', 'Aktienkapital', 'Capital social'],
            'MDM.UI.field.vat_active_status' => ['Stato dell’azienda', 'Company status', 'Firmenstatus', 'Statut de l’entreprise'],
            'MDM.UI.field.registry_source' => ['Fonte del registro', 'Registry source', 'Registerquelle', 'Source du registre'],
            'MDM.UI.field.registry_last_verified_at' => ['Ultima verifica sul registro', 'Last registry verification', 'Letzte Registerprüfung', 'Dernière vérification au registre'],
            'MDM.UI.field.address' => ['Sede legale', 'Registered office', 'Sitz', 'Siège social'],
            'MDM.UI.field.street' => ['Via', 'Street', 'Strasse', 'Rue'],
            'MDM.UI.field.house_number' => ['Civico', 'House number', 'Hausnummer', 'Numéro'],
            'MDM.UI.field.postal_code' => ['CAP / NPA', 'Postal code', 'PLZ', 'Code postal'],
            'MDM.UI.field.city' => ['Città', 'City', 'Ort', 'Ville'],
            'MDM.UI.field.region' => ['Provincia / Cantone', 'Province / Canton', 'Provinz / Kanton', 'Province / Canton'],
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
