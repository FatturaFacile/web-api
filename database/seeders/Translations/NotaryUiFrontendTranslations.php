<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the notary offices vertical (Mod 361): navigation and page titles, the notary desk, the tax and fee simulator, the deed dossiers with
 * parties, assets, instructional checklist, anti money laundering, MUI fulfilment and billing, the repertory register with the monthly archive return and
 * the dedicated account and price escrow ledger.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal acronyms (MUI, SDI, PEC, AVS, UIF, MROS, SOS, APE, CDU, EGRID, ZEFIX, UID, TUI, QR-Bill, IBAN, P/IVA, CF) stay untranslated.
 * Placeholders are written {name}. The enumeration labels (NOTARY.V.*), the tax and fee codes (NOTARY.TAX.*), the AML factors (NOTARY.AML.*) and the API
 * codes (NOTARY.MSG.* and NOTARY.ERR.*) are in NotaryCatalogTranslations and are not repeated here.
 */
final class NotaryUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::general(),
            self::fields(),
            self::dashboard(),
            self::simulator(),
            self::dossier(),
            self::tabs(),
            self::mui(),
            self::repertory(),
            self::ledger(),
            self::messages(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.NOTARY' => ['Studio notarile', 'Notary office', 'Notariat', 'Étude notariale'],
            'NAV.NOTARY_DASHBOARD' => ['Scrivania del notaio', 'Notary desk', 'Notariatsschreibtisch', 'Bureau du notaire'],
            'NAV.NOTARY_SIMULATOR' => ['Simulatore imposte e preventivo', 'Tax and quote simulator', 'Steuer- und Offertsimulator', 'Simulateur d’impôts et de devis'],
            'NAV.NOTARY_DOSSIERS' => ['Fascicoli degli atti', 'Deed dossiers', 'Urkundendossiers', 'Dossiers d’actes'],
            'NAV.NOTARY_DOSSIER' => ['Fascicolo dell’atto', 'Deed dossier', 'Urkundendossier', 'Dossier de l’acte'],
            'NAV.NOTARY_REPERTORY' => ['Repertorio e archivio', 'Repertory and archive', 'Repertorium und Archiv', 'Répertoire et archives'],
            'NAV.NOTARY_LEDGER' => ['Conto dedicato e deposito prezzo', 'Dedicated account and price escrow', 'Zweckkonto und Kaufpreishinterlegung', 'Compte dédié et dépôt du prix'],
            'PAGE_TITLE.NOTARY_DASHBOARD' => ['Scrivania del notaio', 'Notary desk', 'Notariatsschreibtisch', 'Bureau du notaire'],
            'PAGE_TITLE.NOTARY_SIMULATOR' => ['Simulatore imposte dell’atto e preventivo', 'Deed tax and quote simulator', 'Simulator für Urkundensteuern und Offerte', 'Simulateur d’impôts de l’acte et de devis'],
            'PAGE_TITLE.NOTARY_DOSSIERS' => ['Fascicoli degli atti notarili', 'Notarial deed dossiers', 'Notarielle Urkundendossiers', 'Dossiers d’actes notariés'],
            'PAGE_TITLE.NOTARY_DOSSIER' => ['Fascicolo dell’atto notarile', 'Notarial deed dossier', 'Notarielles Urkundendossier', 'Dossier de l’acte notarié'],
            'PAGE_TITLE.NOTARY_REPERTORY' => ['Repertorio atti e archivio notarile', 'Deed repertory and notarial archive', 'Urkundenrepertorium und Notariatsarchiv', 'Répertoire des actes et archives notariales'],
            'PAGE_TITLE.NOTARY_LEDGER' => ['Conto corrente dedicato e deposito prezzo', 'Dedicated account and price escrow', 'Zweckgebundenes Konto und Kaufpreishinterlegung', 'Compte courant dédié et dépôt du prix'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'NOTARY.UI.action.backToList' => ['Torna all’elenco', 'Back to the list', 'Zurück zur Liste', 'Retour à la liste'],
            'NOTARY.UI.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'NOTARY.UI.action.create' => ['Crea', 'Create', 'Erstellen', 'Créer'],
            'NOTARY.UI.action.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'NOTARY.UI.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'NOTARY.UI.action.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'NOTARY.UI.filter.all' => ['Tutti', 'All', 'Alle', 'Tous'],
            'NOTARY.UI.error.unknown' => ['Operazione non riuscita. Riprova.', 'The operation failed. Please try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L’opération a échoué. Veuillez réessayer.'],
            'NOTARY.UI.validation.zefixUid' => ['L’UID ZEFIX deve avere il formato CHE-123.456.789.', 'The ZEFIX UID must have the format CHE-123.456.789.', 'Die ZEFIX-UID muss das Format CHE-123.456.789 haben.', 'L’UID ZEFIX doit avoir le format CHE-123.456.789.'],
            'NOTARY.UI.column.archiveTax' => ['Tassa di archivio 10 %', 'Archive tax 10 %', 'Archivgebühr 10 %', 'Taxe d’archive 10 %'],
            'NOTARY.UI.column.cassa' => ['Cassa Notariato', 'Cassa Notariato', 'Cassa Notariato', 'Cassa Notariato'],
            'NOTARY.UI.column.category' => ['Tipo di atto', 'Kind of deed', 'Urkundenart', 'Type d’acte'],
            'NOTARY.UI.column.collection' => ['N. raccolta', 'Collection no.', 'Sammlungsnr.', 'N° de recueil'],
            'NOTARY.UI.column.date' => ['Data', 'Date', 'Datum', 'Date'],
            'NOTARY.UI.column.daysLeft' => ['Giorni residui', 'Days left', 'Verbleibende Tage', 'Jours restants'],
            'NOTARY.UI.column.declaredValue' => ['Valore dichiarato', 'Declared value', 'Deklarierter Wert', 'Valeur déclarée'],
            'NOTARY.UI.column.dossier' => ['Fascicolo', 'Dossier', 'Dossier', 'Dossier'],
            'NOTARY.UI.column.dueDate' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'NOTARY.UI.column.dueDiligence' => ['Adeguata verifica', 'Due diligence', 'Sorgfaltsprüfung', 'Diligence raisonnable'],
            'NOTARY.UI.column.entries' => ['Atti', 'Entries', 'Einträge', 'Inscriptions'],
            'NOTARY.UI.column.month' => ['Mese', 'Month', 'Monat', 'Mois'],
            'NOTARY.UI.column.parties' => ['Parti', 'Parties', 'Parteien', 'Parties'],
            'NOTARY.UI.column.repertory' => ['Repertorio', 'Repertory', 'Repertorium', 'Répertoire'],
            'NOTARY.UI.column.repertoryFee' => ['Onorario repertoriale', 'Repertory fee', 'Repertoriumshonorar', 'Honoraires de répertoire'],
            'NOTARY.UI.column.repertoryNumber' => ['N. repertorio', 'Repertory no.', 'Repertoriumsnr.', 'N° de répertoire'],
            'NOTARY.UI.column.risk' => ['Rischio', 'Risk', 'Risiko', 'Risque'],
            'NOTARY.UI.column.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'NOTARY.UI.column.stipulation' => ['Stipula', 'Stipulation', 'Beurkundung', 'Signature'],
            'NOTARY.UI.column.year' => ['Anno', 'Year', 'Jahr', 'Année'],
            'NOTARY.UI.empty.amlAlerts' => ['Nessuna adeguata verifica da completare.', 'No due diligence to complete.', 'Keine Sorgfaltsprüfung offen.', 'Aucune diligence à terminer.'],
            'NOTARY.UI.empty.billing' => ['Nessun preventivo o parcella per questo fascicolo.', 'No quote or invoice for this dossier.', 'Keine Offerte oder Rechnung für dieses Dossier.', 'Aucun devis ni facture pour ce dossier.'],
            'NOTARY.UI.empty.dossiers' => ['Nessun fascicolo trovato.', 'No dossier found.', 'Kein Dossier gefunden.', 'Aucun dossier trouvé.'],
            'NOTARY.UI.empty.escrows' => ['Nessun deposito prezzo.', 'No price deposit.', 'Keine Kaufpreishinterlegung.', 'Aucun dépôt du prix.'],
            'NOTARY.UI.empty.ledger' => ['Nessun movimento sul conto dedicato.', 'No movement on the dedicated account.', 'Keine Bewegung auf dem Zweckkonto.', 'Aucun mouvement sur le compte dédié.'],
            'NOTARY.UI.empty.muiAlerts' => ['Nessuna scadenza MUI vicina.', 'No MUI deadline pending.', 'Keine MUI-Frist offen.', 'Aucune échéance MUI en cours.'],
            'NOTARY.UI.empty.repertory' => ['Nessun atto a repertorio.', 'No deed in the repertory.', 'Keine Urkunde im Repertorium.', 'Aucun acte au répertoire.'],
            'NOTARY.UI.empty.upcoming' => ['Nessuna stipula in programma.', 'No stipulation scheduled.', 'Keine Beurkundung geplant.', 'Aucune signature prévue.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'NOTARY.UI.field.acquisitionPrice' => ['Prezzo di acquisto', 'Acquisition price', 'Anschaffungspreis', 'Prix d’acquisition'],
            'NOTARY.UI.field.appurtenanceCategory' => ['Categoria della pertinenza', 'Appurtenance category', 'Kategorie des Zubehörs', 'Catégorie de la dépendance'],
            'NOTARY.UI.field.appurtenanceIncome' => ['Rendita catastale della pertinenza', 'Appurtenance cadastral income', 'Katastralertrag des Zubehörs', 'Revenu cadastral de la dépendance'],
            'NOTARY.UI.field.cadastralCategory' => ['Categoria catastale', 'Cadastral category', 'Katasterkategorie', 'Catégorie cadastrale'],
            'NOTARY.UI.field.cadastralIncome' => ['Rendita catastale', 'Cadastral income', 'Katastralertrag', 'Revenu cadastral'],
            'NOTARY.UI.field.canton' => ['Cantone', 'Canton', 'Kanton', 'Canton'],
            'NOTARY.UI.field.category' => ['Tipo di atto', 'Kind of deed', 'Urkundenart', 'Type d’acte'],
            'NOTARY.UI.field.client' => ['Cliente', 'Client', 'Kunde', 'Client'],
            'NOTARY.UI.field.declaredValue' => ['Valore dichiarato', 'Declared value', 'Deklarierter Wert', 'Valeur déclarée'],
            'NOTARY.UI.field.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'NOTARY.UI.field.holdingYears' => ['Anni di possesso', 'Years of ownership', 'Besitzdauer in Jahren', 'Années de détention'],
            'NOTARY.UI.field.investments' => ['Investimenti a valore aggiunto', 'Value-adding investments', 'Wertvermehrende Investitionen', 'Investissements créateurs de valeur'],
            'NOTARY.UI.field.jurisdiction' => ['Giurisdizione', 'Jurisdiction', 'Rechtsraum', 'Juridiction'],
            'NOTARY.UI.field.mortgageAmount' => ['Importo del mutuo', 'Mortgage amount', 'Hypothekarbetrag', 'Montant de l’hypothèque'],
            'NOTARY.UI.field.notaryCode' => ['Matricola / codice notaio', 'Notary registry code', 'Notariatsnummer', 'Code du notaire'],
            'NOTARY.UI.field.notaryName' => ['Notaio rogante', 'Stipulating notary', 'Beurkundender Notar', 'Notaire instrumentant'],
            'NOTARY.UI.field.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'NOTARY.UI.field.previousHomeTax' => ['Imposta pagata sulla prima casa venduta', 'Tax paid on the first home sold', 'Auf die verkaufte Erstwohnung bezahlte Steuer', 'Impôt payé sur la première résidence vendue'],
            'NOTARY.UI.field.prezzoValore' => ['Prezzo-valore (base imponibile catastale)', 'Prezzo-valore (cadastral tax base)', 'Prezzo-valore (katastrale Steuerbasis)', 'Prezzo-valore (base imposable cadastrale)'],
            'NOTARY.UI.field.price' => ['Prezzo', 'Price', 'Preis', 'Prix'],
            'NOTARY.UI.field.scenario' => ['Regime fiscale', 'Tax scenario', 'Steuerszenario', 'Régime fiscal'],
            'NOTARY.UI.field.withholdingAgent' => ['Cliente sostituto d’imposta (ritenuta 20 %)', 'Client is a withholding agent (20 % withholding)', 'Kunde ist Quellensteuerpflichtiger (20 % Einbehalt)', 'Client agent de retenue (retenue de 20 %)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dashboard(): array
    {
        return [
            'NOTARY.UI.dashboard.subtitle' => ['Fascicoli, repertorio, conto dedicato e scadenze dello studio.', 'Dossiers, repertory, dedicated account and deadlines of the office.', 'Dossiers, Repertorium, Zweckkonto und Fristen des Notariats.', 'Dossiers, répertoire, compte dédié et échéances de l’étude.'],
            'NOTARY.UI.dashboard.newDossier' => ['Nuovo fascicolo', 'New dossier', 'Neues Dossier', 'Nouveau dossier'],
            'NOTARY.UI.dashboard.upcoming' => ['Prossime stipule', 'Upcoming stipulations', 'Bevorstehende Beurkundungen', 'Prochaines signatures'],
            'NOTARY.UI.dashboard.muiDeadlines' => ['Scadenze MUI', 'MUI deadlines', 'MUI-Fristen', 'Échéances MUI'],
            'NOTARY.UI.dashboard.amlAlerts' => ['Antiriciclaggio: controlli mancanti', 'Anti money laundering: missing checks', 'Geldwäscherei: fehlende Prüfungen', 'Blanchiment: contrôles manquants'],
            'NOTARY.UI.dashboard.amlMissing' => ['{count} fascicoli con adeguata verifica da completare.', '{count} dossiers with the due diligence still to complete.', '{count} Dossiers mit offener Sorgfaltsprüfung.', '{count} dossiers avec diligence à terminer.'],
            'NOTARY.UI.kpi.activeDossiers' => ['Fascicoli attivi', 'Active dossiers', 'Aktive Dossiers', 'Dossiers actifs'],
            'NOTARY.UI.kpi.dedicatedBalance' => ['Giacenza conto dedicato L. 147/2013', 'Dedicated account L. 147/2013 balance', 'Saldo Zweckkonto L. 147/2013', 'Solde du compte dédié L. 147/2013'],
            'NOTARY.UI.kpi.monthlyRepertory' => ['Atti a repertorio del mese', 'Repertory entries of the month', 'Repertoriumseinträge des Monats', 'Inscriptions du mois au répertoire'],
            'NOTARY.UI.kpi.pendingMui' => ['Adempimenti MUI da completare', 'MUI filings to complete', 'Offene MUI-Abwicklungen', 'Formalités MUI à terminer'],
            'NOTARY.UI.kpi.unreleasedEscrows' => ['Depositi prezzo non svincolati', 'Unreleased price escrows', 'Nicht freigegebene Hinterlegungen', 'Dépôts du prix non libérés'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function simulator(): array
    {
        return [
            'NOTARY.UI.simulator.subtitle' => ['Imposte anticipate, onorari, cassa, IVA e ritenuta di un atto, in tempo reale.', 'Advanced taxes, fees, Cassa, VAT and withholding of a deed, in real time.', 'Vorgeschossene Steuern, Honorare, Cassa, MWST und Einbehalt einer Urkunde in Echtzeit.', 'Impôts avancés, honoraires, Cassa, TVA et retenue d’un acte, en temps réel.'],
            'NOTARY.UI.simulator.inputs' => ['Dati dell’atto', 'Deed data', 'Urkundendaten', 'Données de l’acte'],
            'NOTARY.UI.simulator.breakdown' => ['Dettaglio', 'Breakdown', 'Aufstellung', 'Détail'],
            'NOTARY.UI.simulator.referenceNote' => ['Aliquote, moltiplicatori e importi fissi sono valori di riferimento: il notaio li verifica prima di liquidare.', 'Rates, multipliers and fixed amounts are reference values: the notary checks them before liquidating.', 'Sätze, Multiplikatoren und Fixbeträge sind Referenzwerte: Der Notar prüft sie vor der Abrechnung.', 'Les taux, multiplicateurs et montants fixes sont des valeurs de référence : le notaire les vérifie avant la liquidation.'],
            'NOTARY.UI.simulator.convert' => ['Trasforma in preventivo o fascicolo', 'Turn into a quote or a dossier', 'In Offerte oder Dossier umwandeln', 'Transformer en devis ou en dossier'],
            'NOTARY.UI.simulator.toQuote' => ['Crea preventivo notarile', 'Create notarial quote', 'Notariatsofferte erstellen', 'Créer le devis notarial'],
            'NOTARY.UI.simulator.toDossier' => ['Crea fascicolo atto', 'Create deed dossier', 'Urkundendossier erstellen', 'Créer le dossier de l’acte'],
            'NOTARY.UI.simulator.empty' => ['Inserisci i dati dell’atto per vedere il calcolo.', 'Enter the deed data to see the calculation.', 'Urkundendaten eingeben, um die Berechnung zu sehen.', 'Saisissez les données de l’acte pour voir le calcul.'],
            'NOTARY.UI.simulator.anticipated' => ['Anticipazioni escluse IVA (art. 15 D.P.R. 633/72)', 'Anticipated expenses outside VAT (art. 15 D.P.R. 633/72)', 'Auslagen ausserhalb der MWST (Art. 15 D.P.R. 633/72)', 'Débours hors TVA (art. 15 D.P.R. 633/72)'],
            'NOTARY.UI.simulator.anticipatedTotal' => ['Totale anticipazioni', 'Total anticipated expenses', 'Total Auslagen', 'Total des débours'],
            'NOTARY.UI.simulator.professional' => ['Compenso professionale', 'Professional fees', 'Honorar', 'Honoraires'],
            'NOTARY.UI.simulator.repertoryFee' => ['Onorario repertoriale', 'Repertory fee', 'Repertoriumshonorar', 'Honoraires de répertoire'],
            'NOTARY.UI.simulator.cassa' => ['Contributo Cassa Nazionale del Notariato', 'Cassa Nazionale del Notariato contribution', 'Beitrag an die Cassa Nazionale del Notariato', 'Contribution à la Cassa Nazionale del Notariato'],
            'NOTARY.UI.simulator.vat' => ['IVA', 'VAT', 'MWST', 'TVA'],
            'NOTARY.UI.simulator.grandTotal' => ['Totale generale', 'Grand total', 'Gesamttotal', 'Total général'],
            'NOTARY.UI.simulator.withholding' => ['Ritenuta d’acconto 20 %', 'Withholding tax 20 %', 'Quellensteuer 20 %', 'Retenue à la source 20 %'],
            'NOTARY.UI.simulator.payable' => ['Netto a pagare', 'Net payable', 'Nettobetrag', 'Net à payer'],
            'NOTARY.UI.simulator.taxableBase' => ['Base imponibile', 'Taxable base', 'Steuerbasis', 'Base imposable'],
            'NOTARY.UI.simulator.cadastralValue' => ['Valore catastale rivalutato', 'Revalued cadastral value', 'Aufgewerteter Katasterwert', 'Valeur cadastrale réévaluée'],
            'NOTARY.UI.simulator.gain' => ['Utile immobiliare', 'Real estate gain', 'Grundstückgewinn', 'Gain immobilier'],
            'NOTARY.UI.simulator.gainRate' => ['Aliquota sull’utile (stima)', 'Gain tax rate (estimate)', 'Gewinnsteuersatz (Schätzung)', 'Taux sur le gain (estimation)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dossier(): array
    {
        return [
            'NOTARY.UI.dossiers.subtitle' => ['Fascicoli istruttori degli atti: comparenti, beni, adempimenti e fatturazione.', 'Instructional dossiers of the deeds: parties, assets, filings and billing.', 'Vorbereitungsdossiers der Urkunden: Parteien, Objekte, Abwicklung und Fakturierung.', 'Dossiers d’instruction des actes : parties, biens, formalités et facturation.'],
            'NOTARY.UI.dossiers.new' => ['Nuovo fascicolo', 'New dossier', 'Neues Dossier', 'Nouveau dossier'],
            'NOTARY.UI.detail.subtitle' => ['Dati, comparenti, beni, checklist, antiriciclaggio, MUI e parcella dell’atto.', 'Data, parties, assets, checklist, anti money laundering, MUI and bill of the deed.', 'Daten, Parteien, Objekte, Checkliste, Geldwäscherei, MUI und Rechnung der Urkunde.', 'Données, parties, biens, liste de contrôle, blanchiment, MUI et facture de l’acte.'],
            'NOTARY.UI.detail.moveTo' => ['Porta a', 'Move to', 'Verschieben nach', 'Passer à'],
            'NOTARY.UI.detail.collected' => ['Atto in raccolta', 'Collected deed', 'Sammelurkunde', 'Acte en recueil'],
            'NOTARY.UI.detail.stipulate' => ['Stipula l’atto e iscrivi a repertorio', 'Stipulate the deed and enter it in the repertory', 'Urkunde beurkunden und ins Repertorium eintragen', 'Signer l’acte et l’inscrire au répertoire'],
            'NOTARY.UI.dossier.frozen' => ['L’atto è stipulato: si possono modificare solo le note.', 'The deed is stipulated: only the notes can be changed.', 'Die Urkunde ist beurkundet: Nur die Notizen können geändert werden.', 'L’acte est signé : seules les notes peuvent être modifiées.'],
            'NOTARY.UI.parties.title' => ['Comparenti', 'Appearing parties', 'Erschienene Parteien', 'Parties comparantes'],
            'NOTARY.UI.parties.add' => ['Aggiungi comparente', 'Add party', 'Partei hinzufügen', 'Ajouter une partie'],
            'NOTARY.UI.parties.role' => ['Ruolo', 'Role', 'Rolle', 'Rôle'],
            'NOTARY.UI.parties.name' => ['Nome o ragione sociale', 'Name or company name', 'Name oder Firma', 'Nom ou raison sociale'],
            'NOTARY.UI.parties.fiscalCode' => ['Codice fiscale', 'Fiscal code', 'Steuernummer', 'Code fiscal'],
            'NOTARY.UI.parties.uid' => ['UID / IDI', 'UID / IDI', 'UID / IDI', 'UID / IDI'],
            'NOTARY.UI.parties.company' => ['Società', 'Company', 'Gesellschaft', 'Société'],
            'NOTARY.UI.parties.civilStatus' => ['Stato civile', 'Civil status', 'Zivilstand', 'État civil'],
            'NOTARY.UI.parties.regime' => ['Regime patrimoniale', 'Marital property regime', 'Güterstand', 'Régime matrimonial'],
            'NOTARY.UI.parties.pep' => ['PEP', 'PEP', 'PEP', 'PEP'],
            'NOTARY.UI.assets.title' => ['Beni dell’atto', 'Assets of the deed', 'Objekte der Urkunde', 'Biens de l’acte'],
            'NOTARY.UI.assets.add' => ['Aggiungi bene', 'Add asset', 'Objekt hinzufügen', 'Ajouter un bien'],
            'NOTARY.UI.assets.type' => ['Tipo', 'Type', 'Art', 'Type'],
            'NOTARY.UI.assets.foglio' => ['Foglio', 'Sheet (Foglio)', 'Blatt (Foglio)', 'Feuille (Foglio)'],
            'NOTARY.UI.assets.particella' => ['Particella', 'Parcel (Particella)', 'Parzelle (Particella)', 'Parcelle (Particella)'],
            'NOTARY.UI.assets.subalterno' => ['Subalterno', 'Sub-unit (Subalterno)', 'Subalterno', 'Subalterne'],
            'NOTARY.UI.assets.grundbuch' => ['Foglio del registro fondiario', 'Land registry folio', 'Grundbuchblatt', 'Feuillet du registre foncier'],
            'NOTARY.UI.assets.appurtenance' => ['Pertinenza', 'Appurtenance', 'Zubehör', 'Dépendance'],
            'NOTARY.UI.assets.declaredPrice' => ['Prezzo dichiarato', 'Declared price', 'Deklarierter Preis', 'Prix déclaré'],
            'NOTARY.UI.assets.cadastralValue' => ['Valore catastale', 'Cadastral value', 'Katasterwert', 'Valeur cadastrale'],
            'NOTARY.UI.assets.declaredVsCadastral' => ['Prezzo dichiarato / valore catastale', 'Declared price / cadastral value', 'Deklarierter Preis / Katasterwert', 'Prix déclaré / valeur cadastrale'],
            'NOTARY.UI.checklist.title' => ['Checklist istruttoria', 'Instructional checklist', 'Vorbereitungs-Checkliste', 'Liste de contrôle d’instruction'],
            'NOTARY.UI.checklist.openItems' => ['{count} voci ancora da verificare', '{count} items still to verify', '{count} Punkte noch zu prüfen', '{count} éléments encore à vérifier'],
            'NOTARY.UI.checklist.add' => ['Aggiungi pagamento tracciato', 'Add traced payment', 'Verfolgbare Zahlung hinzufügen', 'Ajouter un paiement tracé'],
            'NOTARY.UI.checklist.addRequired' => ['Aggiungi i documenti obbligatori', 'Add the required documents', 'Pflichtdokumente hinzufügen', 'Ajouter les documents obligatoires'],
            'NOTARY.UI.checklist.item' => ['Voce', 'Item', 'Punkt', 'Élément'],
            'NOTARY.UI.checklist.reference' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'NOTARY.UI.checklist.date' => ['Data del documento', 'Document date', 'Dokumentdatum', 'Date du document'],
            'NOTARY.UI.checklist.instrument' => ['Mezzo di pagamento', 'Payment instrument', 'Zahlungsmittel', 'Moyen de paiement'],
            'NOTARY.UI.checklist.serial' => ['Numero di serie', 'Serial number', 'Seriennummer', 'Numéro de série'],
            'NOTARY.UI.checklist.bank' => ['Banca', 'Bank', 'Bank', 'Banque'],
            'NOTARY.UI.checklist.amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'NOTARY.UI.aml.title' => ['Antiriciclaggio e adeguata verifica', 'Anti money laundering and due diligence', 'Geldwäscherei und Sorgfaltsprüfung', 'Blanchiment et diligence raisonnable'],
            'NOTARY.UI.aml.reasons' => ['Fattori di rischio', 'Risk factors', 'Risikofaktoren', 'Facteurs de risque'],
            'NOTARY.UI.aml.enhancedBanner' => ['Rischio alto: serve l’adeguata verifica rafforzata prima di procedere.', 'High risk: enhanced due diligence is required before going on.', 'Hohes Risiko: Vor dem Weiterfahren ist eine verstärkte Sorgfaltsprüfung nötig.', 'Risque élevé : une diligence renforcée est requise avant de poursuivre.'],
            'NOTARY.UI.aml.identityVerified' => ['Identità verificata', 'Identity verified', 'Identität geprüft', 'Identité vérifiée'],
            'NOTARY.UI.aml.pep' => ['Persona politicamente esposta (PEP)', 'Politically exposed person (PEP)', 'Politisch exponierte Person (PEP)', 'Personne politiquement exposée (PEP)'],
            'NOTARY.UI.aml.highRiskCountry' => ['Paese ad alto rischio', 'High-risk country', 'Hochrisikoland', 'Pays à haut risque'],
            'NOTARY.UI.aml.complexStructure' => ['Struttura complessa', 'Complex structure', 'Komplexe Struktur', 'Structure complexe'],
            'NOTARY.UI.aml.cashAmount' => ['Pagamenti in contanti', 'Cash payments', 'Barzahlungen', 'Paiements en espèces'],
            'NOTARY.UI.aml.beneficialOwners' => ['Titolare effettivo', 'Beneficial owners', 'Wirtschaftlich Berechtigte', 'Bénéficiaires effectifs'],
            'NOTARY.UI.aml.addOwner' => ['Aggiungi titolare effettivo', 'Add beneficial owner', 'Wirtschaftlich Berechtigten hinzufügen', 'Ajouter un bénéficiaire effectif'],
            'NOTARY.UI.aml.ownership' => ['Quota di controllo %', 'Ownership %', 'Beteiligung %', 'Participation %'],
            'NOTARY.UI.aml.sos' => ['Segnalazione di operazione sospetta', 'Suspicious transaction report', 'Verdachtsmeldung', 'Déclaration de soupçon'],
            'NOTARY.UI.aml.sosFlag' => ['Segnala come sospetta (SOS)', 'Flag as suspicious (SOS)', 'Als verdächtig melden (SOS)', 'Signaler comme suspect (SOS)'],
            'NOTARY.UI.aml.sosNote' => ['Motivazione della segnalazione', 'Reason of the report', 'Begründung der Meldung', 'Motif de la déclaration'],
            'NOTARY.UI.aml.sosChannel' => ['Destinatario', 'Recipient', 'Empfänger', 'Destinataire'],
            'NOTARY.UI.aml.assess' => ['Valuta e salva', 'Assess and save', 'Beurteilen und speichern', 'Évaluer et enregistrer'],
            'NOTARY.UI.billing.title' => ['Preventivo e parcella art. 15', 'Quote and art. 15 invoice', 'Offerte und Rechnung Art. 15', 'Devis et facture art. 15'],
            'NOTARY.UI.billing.clientMissing' => ['Indica il cliente nei dati generali per emettere la parcella.', 'Set the client in the general data to issue the invoice.', 'Kunde in den allgemeinen Daten erfassen, um die Rechnung zu erstellen.', 'Indiquez le client dans les données générales pour émettre la facture.'],
            'NOTARY.UI.billing.createQuote' => ['Crea preventivo', 'Create quote', 'Offerte erstellen', 'Créer le devis'],
            'NOTARY.UI.billing.createInvoice' => ['Emetti parcella (FatturaPA / QR-Bill)', 'Issue invoice (FatturaPA / QR-Bill)', 'Rechnung ausstellen (FatturaPA / QR-Bill)', 'Émettre la facture (FatturaPA / QR-Bill)'],
            'NOTARY.UI.billing.invoiced' => ['Fatturata', 'Invoiced', 'Fakturiert', 'Facturé'],
            'NOTARY.UI.billing.channelFatturaPa' => ['FatturaPA', 'FatturaPA', 'FatturaPA', 'FatturaPA'],
            'NOTARY.UI.billing.channelQrBill' => ['QR-Bill', 'QR-Bill', 'QR-Rechnung', 'QR-facture'],
            'NOTARY.UI.billing.art15' => ['Art. 15', 'Art. 15', 'Art. 15', 'Art. 15'],
            'NOTARY.UI.billing.vat' => ['IVA', 'VAT', 'MWST', 'TVA'],
            'NOTARY.UI.billing.anticipatedTotal' => ['Anticipazioni (escluse IVA)', 'Anticipated expenses (outside VAT)', 'Auslagen (ausserhalb MWST)', 'Débours (hors TVA)'],
            'NOTARY.UI.billing.taxableTotal' => ['Imponibile (onorari e Cassa)', 'Taxable amount (fees and Cassa)', 'Steuerbarer Betrag (Honorar und Cassa)', 'Montant imposable (honoraires et Cassa)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function tabs(): array
    {
        return [
            'NOTARY.UI.tab.general' => ['Dati generali e comparenti', 'General data and parties', 'Allgemeine Daten und Parteien', 'Données générales et parties'],
            'NOTARY.UI.tab.assets' => ['Beni e dati catastali / fondiari', 'Assets and cadastral / land registry data', 'Objekte und Kataster- / Grundbuchdaten', 'Biens et données cadastrales / foncières'],
            'NOTARY.UI.tab.checklist' => ['Checklist istruttoria', 'Instructional checklist', 'Vorbereitungs-Checkliste', 'Liste de contrôle'],
            'NOTARY.UI.tab.aml' => ['Antiriciclaggio', 'Anti money laundering', 'Geldwäscherei', 'Blanchiment'],
            'NOTARY.UI.tab.mui' => ['Liquidazione imposte e MUI', 'Tax liquidation and MUI', 'Steuerabrechnung und MUI', 'Liquidation des impôts et MUI'],
            'NOTARY.UI.tab.billing' => ['Preventivo e parcella', 'Quote and invoice', 'Offerte und Rechnung', 'Devis et facture'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function mui(): array
    {
        return [
            'NOTARY.UI.mui.title' => ['Adempimento unico telematico (MUI) e registri fondiari', 'Electronic single filing (MUI) and land registers', 'Elektronische Sammelabwicklung (MUI) und Grundbuch', 'Formalité unique électronique (MUI) et registres fonciers'],
            'NOTARY.UI.mui.notStipulated' => ['La liquidazione e il MUI si generano dopo la stipula.', 'The liquidation and the MUI are generated after the stipulation.', 'Abrechnung und MUI werden nach der Beurkundung erzeugt.', 'La liquidation et le MUI sont générés après la signature.'],
            'NOTARY.UI.mui.tax' => ['Imposta', 'Tax', 'Steuer', 'Impôt'],
            'NOTARY.UI.mui.amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'NOTARY.UI.mui.total' => ['Totale imposte', 'Total taxes', 'Total Steuern', 'Total des impôts'],
            'NOTARY.UI.mui.generate' => ['Genera liquidazione e XML', 'Generate liquidation and XML', 'Abrechnung und XML erzeugen', 'Générer la liquidation et le XML'],
            'NOTARY.UI.mui.regenerate' => ['Rigenera liquidazione e XML', 'Regenerate liquidation and XML', 'Abrechnung und XML neu erzeugen', 'Régénérer la liquidation et le XML'],
            'NOTARY.UI.mui.downloadXml' => ['Scarica XML', 'Download XML', 'XML herunterladen', 'Télécharger le XML'],
            'NOTARY.UI.mui.transmit' => ['Segna come trasmesso', 'Mark as transmitted', 'Als übermittelt markieren', 'Marquer comme transmis'],
            'NOTARY.UI.mui.registerTitle' => ['Estremi di registrazione', 'Registration details', 'Registrierungsdaten', 'Références d’enregistrement'],
            'NOTARY.UI.mui.registrationNumber' => ['Numero di registrazione', 'Registration number', 'Registrierungsnummer', 'Numéro d’enregistrement'],
            'NOTARY.UI.mui.registrationDate' => ['Data di registrazione', 'Registration date', 'Registrierungsdatum', 'Date d’enregistrement'],
            'NOTARY.UI.mui.register' => ['Registra', 'Register', 'Registrieren', 'Enregistrer'],
            'NOTARY.UI.mui.transcribeTitle' => ['Trascrizione in Conservatoria', 'Transcription at the land registry office', 'Eintragung im Grundbuchamt', 'Transcription à la conservation'],
            'NOTARY.UI.mui.transcriptionNote' => ['Nota di trascrizione', 'Transcription note', 'Eintragungsnotiz', 'Note de transcription'],
            'NOTARY.UI.mui.transcriptionDate' => ['Data di trascrizione', 'Transcription date', 'Eintragungsdatum', 'Date de transcription'],
            'NOTARY.UI.mui.conservatoria' => ['Conservatoria / Ufficio', 'Land registry office', 'Grundbuchamt', 'Bureau de la conservation'],
            'NOTARY.UI.mui.cleanTranscription' => ['Trascrizione priva di formalità pregiudizievoli', 'Transcription free of prejudicial formalities', 'Eintragung ohne nachteilige Formalitäten', 'Transcription sans formalités préjudiciables'],
            'NOTARY.UI.mui.clean' => ['Senza formalità pregiudizievoli', 'No prejudicial formalities', 'Ohne nachteilige Formalitäten', 'Sans formalités préjudiciables'],
            'NOTARY.UI.mui.encumbered' => ['Con formalità pregiudizievoli', 'With prejudicial formalities', 'Mit nachteiligen Formalitäten', 'Avec formalités préjudiciables'],
            'NOTARY.UI.mui.transcribe' => ['Registra la trascrizione', 'Record the transcription', 'Eintragung erfassen', 'Enregistrer la transcription'],
            'NOTARY.UI.mui.volturaTitle' => ['Voltura catastale', 'Cadastral transfer', 'Katasterumschreibung', 'Mutation cadastrale'],
            'NOTARY.UI.mui.voltura' => ['Riferimento della voltura', 'Cadastral transfer reference', 'Referenz der Umschreibung', 'Référence de la mutation'],
            'NOTARY.UI.mui.rejectTitle' => ['Scarto dell’amministrazione', 'Rejection by the authority', 'Zurückweisung durch die Behörde', 'Rejet par l’administration'],
            'NOTARY.UI.mui.rejectReason' => ['Motivo dello scarto', 'Reason for the rejection', 'Grund der Zurückweisung', 'Motif du rejet'],
            'NOTARY.UI.mui.reject' => ['Registra lo scarto', 'Record the rejection', 'Zurückweisung erfassen', 'Enregistrer le rejet'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function repertory(): array
    {
        return [
            'NOTARY.UI.repertory.subtitle' => ['Registro immutabile degli atti, senza salti di numerazione, per serie.', 'Immutable register of the deeds, gap-free numbering, per series.', 'Unveränderliches Urkundenregister mit lückenloser Nummerierung je Serie.', 'Registre immuable des actes, numérotation sans lacune, par série.'],
            'NOTARY.UI.repertory.monthlyReturn' => ['Prospetto mensile dell’archivio notarile', 'Monthly return to the notarial archive', 'Monatsmeldung an das Notariatsarchiv', 'Relevé mensuel des archives notariales'],
            'NOTARY.UI.repertory.generateReturn' => ['Genera il prospetto', 'Generate the return', 'Meldung erzeugen', 'Générer le relevé'],
            'NOTARY.UI.repertory.export' => ['Esporta CSV', 'Export CSV', 'CSV exportieren', 'Exporter en CSV'],
            'NOTARY.UI.repertory.totals' => ['Totali della pagina', 'Totals of the page', 'Totale der Seite', 'Totaux de la page'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function ledger(): array
    {
        return [
            'NOTARY.UI.ledger.subtitle' => ['Conto dedicato L. 147/2013: anticipazioni tributi, deposito prezzo, quadratura e svincoli.', 'Dedicated account L. 147/2013: tax advances, price escrow, reconciliation and releases.', 'Zweckkonto L. 147/2013: Steuervorschüsse, Kaufpreishinterlegung, Abstimmung und Freigaben.', 'Compte dédié L. 147/2013 : avances d’impôts, dépôt du prix, rapprochement et libérations.'],
            'NOTARY.UI.ledger.registerPayment' => ['Registra versamento', 'Register payment', 'Einzahlung erfassen', 'Enregistrer un versement'],
            'NOTARY.UI.ledger.matchDebit' => ['Abbina addebito MUI', 'Match MUI debit', 'MUI-Belastung zuordnen', 'Rapprocher le débit MUI'],
            'NOTARY.UI.ledger.accrueInterest' => ['Registra interessi maturati', 'Register accrued interest', 'Aufgelaufene Zinsen erfassen', 'Enregistrer les intérêts courus'],
            'NOTARY.UI.ledger.remitInterest' => ['Versa interessi allo Stato (Fondo PMI)', 'Remit interest to the State (Fondo PMI)', 'Zinsen an den Staat abführen (Fondo PMI)', 'Reverser les intérêts à l’État (Fondo PMI)'],
            'NOTARY.UI.ledger.accountBalance' => ['Saldo del conto dedicato', 'Dedicated account balance', 'Saldo des Zweckkontos', 'Solde du compte dédié'],
            'NOTARY.UI.ledger.sumOfDossiers' => ['Somma dei fascicoli', 'Sum of the dossiers', 'Summe der Dossiers', 'Somme des dossiers'],
            'NOTARY.UI.ledger.difference' => ['Differenza', 'Difference', 'Differenz', 'Différence'],
            'NOTARY.UI.ledger.reconciled' => ['Quadra al centesimo', 'Reconciled to the cent', 'Auf den Rappen genau abgestimmt', 'Rapproché au centime'],
            'NOTARY.UI.ledger.notReconciled' => ['Non quadra', 'Not reconciled', 'Nicht abgestimmt', 'Non rapproché'],
            'NOTARY.UI.ledger.perDossier' => ['Prospetto di quadratura per fascicolo', 'Reconciliation statement per dossier', 'Abstimmung je Dossier', 'Relevé de rapprochement par dossier'],
            'NOTARY.UI.ledger.perClient' => ['Giacenze per cliente', 'Held balances per client', 'Gehaltene Beträge je Kunde', 'Soldes détenus par client'],
            'NOTARY.UI.ledger.taxReceived' => ['Tributi incassati', 'Taxes received', 'Erhaltene Steuern', 'Impôts reçus'],
            'NOTARY.UI.ledger.taxDebited' => ['Tributi addebitati', 'Taxes debited', 'Belastete Steuern', 'Impôts débités'],
            'NOTARY.UI.ledger.taxHeld' => ['Tributi giacenti', 'Taxes held', 'Gehaltene Steuern', 'Impôts détenus'],
            'NOTARY.UI.ledger.muiToDebit' => ['MUI da addebitare', 'MUI still to debit', 'MUI noch zu belasten', 'MUI restant à débiter'],
            'NOTARY.UI.ledger.shortfall' => ['Mancano', 'Short by', 'Es fehlen', 'Il manque'],
            'NOTARY.UI.ledger.escrowHeld' => ['Deposito prezzo giacente', 'Price escrow held', 'Gehaltene Hinterlegung', 'Dépôt du prix détenu'],
            'NOTARY.UI.ledger.interestHeld' => ['Interessi giacenti', 'Interest held', 'Gehaltene Zinsen', 'Intérêts détenus'],
            'NOTARY.UI.ledger.heldTotal' => ['Totale giacente', 'Total held', 'Total gehalten', 'Total détenu'],
            'NOTARY.UI.ledger.escrows' => ['Depositi prezzo e svincolo', 'Price deposits and release', 'Kaufpreishinterlegungen und Freigabe', 'Dépôts du prix et libération'],
            'NOTARY.UI.ledger.beneficiary' => ['Beneficiario (venditore)', 'Beneficiary (seller)', 'Begünstigter (Verkäufer)', 'Bénéficiaire (vendeur)'],
            'NOTARY.UI.ledger.interestAccrued' => ['Interessi maturati', 'Accrued interest', 'Aufgelaufene Zinsen', 'Intérêts courus'],
            'NOTARY.UI.ledger.verifiedAt' => ['Trascrizione verificata il', 'Transcription verified on', 'Eintragung geprüft am', 'Transcription vérifiée le'],
            'NOTARY.UI.ledger.release' => ['Svincola il deposito', 'Release the deposit', 'Hinterlegung freigeben', 'Libérer le dépôt'],
            'NOTARY.UI.ledger.releaseBlocked' => ['Bloccato fino alla trascrizione senza formalità pregiudizievoli.', 'Blocked until the transcription is free of prejudicial formalities.', 'Gesperrt bis zur Eintragung ohne nachteilige Formalitäten.', 'Bloqué jusqu’à la transcription sans formalités préjudiciables.'],
            'NOTARY.UI.ledger.movements' => ['Movimenti', 'Movements', 'Bewegungen', 'Mouvements'],
            'NOTARY.UI.ledger.movementType' => ['Tipo di movimento', 'Movement type', 'Bewegungsart', 'Type de mouvement'],
            'NOTARY.UI.ledger.bucket' => ['Destinazione', 'Purpose', 'Zweck', 'Destination'],
            'NOTARY.UI.ledger.account' => ['Conto', 'Account', 'Konto', 'Compte'],
            'NOTARY.UI.ledger.reference' => ['Riferimento bancario', 'Bank reference', 'Bankreferenz', 'Référence bancaire'],
            'NOTARY.UI.ledger.counterparty' => ['Ordinante', 'Payer', 'Auftraggeber', 'Donneur d’ordre'],
            'NOTARY.UI.ledger.valueDate' => ['Data valuta', 'Value date', 'Valutadatum', 'Date de valeur'],
            'NOTARY.UI.ledger.amountReceived' => ['Importo incassato', 'Amount received', 'Erhaltener Betrag', 'Montant reçu'],
            'NOTARY.UI.ledger.taxAdvance' => ['Anticipazione tributi (conto dedicato)', 'Tax advances (dedicated account)', 'Steuervorschüsse (Zweckkonto)', 'Avances d’impôts (compte dédié)'],
            'NOTARY.UI.ledger.priceEscrow' => ['Deposito prezzo (conto dedicato)', 'Price escrow (dedicated account)', 'Kaufpreishinterlegung (Zweckkonto)', 'Dépôt du prix (compte dédié)'],
            'NOTARY.UI.ledger.feesAndVat' => ['Competenze e IVA (conto ordinario)', 'Fees and VAT (ordinary account)', 'Honorare und MWST (ordentliches Konto)', 'Honoraires et TVA (compte ordinaire)'],
            'NOTARY.UI.ledger.fillRemainder' => ['Assegna il resto alle competenze', 'Put the remainder on the fees', 'Rest auf die Honorare buchen', 'Affecter le solde aux honoraires'],
            'NOTARY.UI.ledger.splitOk' => ['La ripartizione quadra al centesimo', 'The split adds up to the cent', 'Die Aufteilung stimmt auf den Rappen', 'La répartition correspond au centime'],
            'NOTARY.UI.ledger.splitMismatch' => ['La ripartizione non quadra con l’importo', 'The split does not match the amount', 'Die Aufteilung stimmt nicht mit dem Betrag überein', 'La répartition ne correspond pas au montant'],
            'NOTARY.UI.ledger.submission' => ['Adempimento MUI', 'MUI submission', 'MUI-Abwicklung', 'Formalité MUI'],
            'NOTARY.UI.ledger.debitAmount' => ['Importo addebitato', 'Amount debited', 'Belasteter Betrag', 'Montant débité'],
            'NOTARY.UI.ledger.interestAmount' => ['Importo degli interessi', 'Interest amount', 'Zinsbetrag', 'Montant des intérêts'],
            'NOTARY.UI.ledger.dialog.payment' => ['Registra versamento del cliente', 'Register a client payment', 'Einzahlung des Kunden erfassen', 'Enregistrer un versement du client'],
            'NOTARY.UI.ledger.dialog.debit' => ['Abbina l’addebito telematico MUI', 'Match the MUI electronic debit', 'Elektronische MUI-Belastung zuordnen', 'Rapprocher le débit électronique MUI'],
            'NOTARY.UI.ledger.dialog.release' => ['Svincolo del deposito prezzo', 'Release of the price deposit', 'Freigabe der Kaufpreishinterlegung', 'Libération du dépôt du prix'],
            'NOTARY.UI.ledger.dialog.interest' => ['Interessi maturati sul conto dedicato', 'Interest accrued on the dedicated account', 'Auf dem Zweckkonto aufgelaufene Zinsen', 'Intérêts courus sur le compte dédié'],
            'NOTARY.UI.ledger.dialog.remit' => ['Versamento degli interessi allo Stato', 'Remittance of the interest to the State', 'Abführung der Zinsen an den Staat', 'Reversement des intérêts à l’État'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'NOTARY.UI.msg.saved' => ['Fascicolo salvato.', 'Dossier saved.', 'Dossier gespeichert.', 'Dossier enregistré.'],
            'NOTARY.UI.msg.dossierCreated' => ['Fascicolo creato.', 'Dossier created.', 'Dossier erstellt.', 'Dossier créé.'],
            'NOTARY.UI.msg.quoteCreated' => ['Preventivo notarile creato.', 'Notarial quote created.', 'Notariatsofferte erstellt.', 'Devis notarial créé.'],
            'NOTARY.UI.msg.invoiceCreated' => ['Parcella notarile creata.', 'Notarial invoice created.', 'Notariatsrechnung erstellt.', 'Facture notariale créée.'],
            'NOTARY.UI.msg.partiesSaved' => ['Comparenti salvati.', 'Parties saved.', 'Parteien gespeichert.', 'Parties enregistrées.'],
            'NOTARY.UI.msg.assetsSaved' => ['Beni salvati.', 'Assets saved.', 'Objekte gespeichert.', 'Biens enregistrés.'],
            'NOTARY.UI.msg.checklistSaved' => ['Checklist salvata.', 'Checklist saved.', 'Checkliste gespeichert.', 'Liste de contrôle enregistrée.'],
            'NOTARY.UI.msg.amlSaved' => ['Valutazione antiriciclaggio salvata.', 'Anti money laundering assessment saved.', 'Geldwäscherei-Beurteilung gespeichert.', 'Évaluation anti-blanchiment enregistrée.'],
            'NOTARY.UI.msg.moved' => ['Fascicolo portato al nuovo stato.', 'Dossier moved to the new state.', 'Dossier in den neuen Status versetzt.', 'Dossier passé au nouvel état.'],
            'NOTARY.UI.msg.stipulated' => ['Atto stipulato e iscritto a repertorio.', 'Deed stipulated and entered in the repertory.', 'Urkunde beurkundet und im Repertorium eingetragen.', 'Acte signé et inscrit au répertoire.'],
            'NOTARY.UI.msg.muiGenerated' => ['Liquidazione e XML generati.', 'Liquidation and XML generated.', 'Abrechnung und XML erzeugt.', 'Liquidation et XML générés.'],
            'NOTARY.UI.msg.muiTransmitted' => ['Adempimento segnato come trasmesso.', 'Submission marked as transmitted.', 'Abwicklung als übermittelt markiert.', 'Formalité marquée comme transmise.'],
            'NOTARY.UI.msg.muiRegistered' => ['Estremi di registrazione salvati.', 'Registration details saved.', 'Registrierungsdaten gespeichert.', 'Références d’enregistrement enregistrées.'],
            'NOTARY.UI.msg.muiTranscribed' => ['Trascrizione registrata.', 'Transcription recorded.', 'Eintragung erfasst.', 'Transcription enregistrée.'],
            'NOTARY.UI.msg.muiRejected' => ['Scarto registrato.', 'Rejection recorded.', 'Zurückweisung erfasst.', 'Rejet enregistré.'],
            'NOTARY.UI.msg.muiVoltura' => ['Voltura catastale salvata.', 'Cadastral transfer saved.', 'Katasterumschreibung gespeichert.', 'Mutation cadastrale enregistrée.'],
            'NOTARY.UI.msg.returnGenerated' => ['Prospetto mensile generato.', 'Monthly return generated.', 'Monatsmeldung erzeugt.', 'Relevé mensuel généré.'],
            'NOTARY.UI.msg.paymentRegistered' => ['Versamento registrato e ripartito.', 'Payment registered and split.', 'Einzahlung erfasst und aufgeteilt.', 'Versement enregistré et réparti.'],
            'NOTARY.UI.msg.debitMatched' => ['Addebito MUI abbinato.', 'MUI debit matched.', 'MUI-Belastung zugeordnet.', 'Débit MUI rapproché.'],
            'NOTARY.UI.msg.escrowReleased' => ['Deposito prezzo svincolato.', 'Price deposit released.', 'Kaufpreishinterlegung freigegeben.', 'Dépôt du prix libéré.'],
            'NOTARY.UI.msg.interestAccrued' => ['Interessi maturati registrati.', 'Accrued interest registered.', 'Aufgelaufene Zinsen erfasst.', 'Intérêts courus enregistrés.'],
            'NOTARY.UI.msg.interestRemitted' => ['Interessi versati allo Stato.', 'Interest remitted to the State.', 'Zinsen an den Staat abgeführt.', 'Intérêts reversés à l’État.'],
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
