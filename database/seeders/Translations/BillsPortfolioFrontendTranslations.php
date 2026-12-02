<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the bills of exchange and checks portfolio (Mod 229): vault with the KPI cards, registration with the live stamp duty calculator,
 * endorsement, renewal, collection and payment, bank presentation lists with the castelletto, recalls, unpaid returns and protests, configuration,
 * plus the codes the API reports (instrument types, statuses, events, list types, error codes).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and banking acronyms (SBF, IVA, IBAN, BIC, ABI, CAB, IID, Prima Nota, Ri.Ba.) stay untranslated where they name an Italian institution.
 */
final class BillsPortfolioFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::labels(),
            self::actions(),
            self::screens(),
            self::messages(),
            self::enums(),
            self::errors(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.BILLS_PORTFOLIO' => ['Portafoglio effetti', 'Bills and checks portfolio', 'Wechsel- und Checkportefeuille', 'Portefeuille d’effets'],
            'NAV.BILLS_PORTFOLIO_VAULT' => ['Cassaforte effetti', 'Portfolio vault', 'Wertpapier-Tresor', 'Coffre des effets'],
            'NAV.BILLS_PORTFOLIO_LISTS' => ['Distinte bancarie', 'Bank lists', 'Bankeinreichungen', 'Bordereaux bancaires'],
            'NAV.BILLS_PORTFOLIO_PROTESTS' => ['Richiami, insoluti e protesti', 'Recalls, unpaid and protests', 'Rückrufe, Rückläufer und Proteste', 'Rappels, impayés et protêts'],
            'NAV.BILLS_PORTFOLIO_SETTINGS' => ['Impostazioni portafoglio', 'Portfolio settings', 'Portefeuille-Einstellungen', 'Paramètres du portefeuille'],
            'PAGE_TITLE.BILLS_PORTFOLIO_VAULT' => ['Portafoglio effetti e assegni', 'Bills of exchange and checks portfolio', 'Wechsel- und Checkportefeuille', 'Portefeuille d’effets de commerce et de chèques'],
            'PAGE_TITLE.BILLS_PORTFOLIO_LISTS' => ['Distinte di presentazione in banca', 'Bank presentation lists', 'Bankeinreichungslisten', 'Bordereaux de présentation en banque'],
            'PAGE_TITLE.BILLS_PORTFOLIO_PROTESTS' => ['Richiami, insoluti e protesti', 'Recalls, unpaid returns and protests', 'Rückrufe, Rückläufer und Proteste', 'Rappels, impayés et protêts'],
            'PAGE_TITLE.BILLS_PORTFOLIO_SETTINGS' => ['Castelletto, bollo e conti del portafoglio', 'Castelletto, stamp duty and portfolio accounts', 'Kreditlimite, Stempelsteuer und Konten des Portefeuilles', 'Plafond, droit de timbre et comptes du portefeuille'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function labels(): array
    {
        return [
            'portfolio.field.account' => ['Conto', 'Account', 'Konto', 'Compte'],
            'portfolio.field.accountCode' => ['Codice conto', 'Account code', 'Kontonummer', 'Code du compte'],
            'portfolio.field.accountName' => ['Nome del conto', 'Account name', 'Kontobezeichnung', 'Nom du compte'],
            'portfolio.field.accountType' => ['Tipo di conto', 'Account type', 'Kontoart', 'Type de compte'],
            'portfolio.field.advancePercentage' => ['Anticipo %', 'Advance %', 'Vorschuss %', 'Avance %'],
            'portfolio.field.amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'portfolio.field.averageDays' => ['Giorni banca medi', 'Average bank days', 'Durchschnittliche Bankentage', 'Jours de banque moyens'],
            'portfolio.field.bank' => ['Banca', 'Bank', 'Bank', 'Banque'],
            'portfolio.field.bankFees' => ['Spese bancarie', 'Bank fees', 'Bankspesen', 'Frais bancaires'],
            'portfolio.field.caseNumber' => ['Pratica', 'Case', 'Fall', 'Dossier'],
            'portfolio.field.commission' => ['Commissioni', 'Commission', 'Kommission', 'Commission'],
            'portfolio.field.commissionFixed' => ['Commissione fissa per effetto', 'Fixed commission per effect', 'Fixkommission pro Papier', 'Commission fixe par effet'],
            'portfolio.field.commissionPercentage' => ['Commissione %', 'Commission %', 'Kommission %', 'Commission %'],
            'portfolio.field.country' => ['Paese', 'Country', 'Land', 'Pays'],
            'portfolio.field.covered' => ['Coperto', 'Covered', 'Gedeckt', 'Couvert'],
            'portfolio.field.credit' => ['Avere', 'Credit', 'Haben', 'Crédit'],
            'portfolio.field.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'portfolio.field.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'portfolio.field.date' => ['Data', 'Date', 'Datum', 'Date'],
            'portfolio.field.debit' => ['Dare', 'Debit', 'Soll', 'Débit'],
            'portfolio.field.defaultInterest' => ['Interessi di mora', 'Default interest', 'Verzugszinsen', 'Intérêts de retard'],
            'portfolio.field.deferralDays' => ['Giorni di dilazione', 'Deferral days', 'Stundungstage', 'Jours de report'],
            'portfolio.field.discountRate' => ['Tasso di sconto %', 'Discount rate %', 'Diskontsatz %', 'Taux d’escompte %'],
            'portfolio.field.document' => ['Documento', 'Document', 'Beleg', 'Document'],
            'portfolio.field.domicileBank' => ['Banca domiciliataria', 'Domicile bank', 'Domizilbank', 'Banque domiciliataire'],
            'portfolio.field.drawee' => ['Trassato / debitore', 'Drawee / debtor', 'Bezogener / Schuldner', 'Tiré / débiteur'],
            'portfolio.field.drawer' => ['Traente / emittente', 'Drawer / issuer', 'Aussteller', 'Tireur / émetteur'],
            'portfolio.field.dueDate' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'portfolio.field.dueFrom' => ['Scadenza dal', 'Due from', 'Fällig ab', 'Échéance du'],
            'portfolio.field.dueTo' => ['Scadenza al', 'Due to', 'Fällig bis', 'Échéance au'],
            'portfolio.field.effect' => ['Effetto', 'Effect', 'Wertpapier', 'Effet'],
            'portfolio.field.effects' => ['Effetti', 'Effects', 'Wertpapiere', 'Effets'],
            'portfolio.field.endorsedAt' => ['Data di girata', 'Endorsement date', 'Indossamentsdatum', 'Date d’endossement'],
            'portfolio.field.endorsedTo' => ['Girato a', 'Endorsed to', 'Indossiert an', 'Endossé à'],
            'portfolio.field.eventDate' => ['Data evento', 'Event date', 'Ereignisdatum', 'Date de l’événement'],
            'portfolio.field.exposure' => ['Esposizione banca', 'Bank exposure', 'Bankengagement', 'Exposition bancaire'],
            'portfolio.field.interest' => ['Interessi', 'Interest', 'Zinsen', 'Intérêts'],
            'portfolio.field.interestRate' => ['Tasso di interesse %', 'Interest rate %', 'Zinssatz %', 'Taux d’intérêt %'],
            'portfolio.field.invoice' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'portfolio.field.issueDate' => ['Data di emissione', 'Issue date', 'Ausstellungsdatum', 'Date d’émission'],
            'portfolio.field.kind' => ['Tipo di pratica', 'Case type', 'Fallart', 'Type de dossier'],
            'portfolio.field.legalReference' => ['Riferimento normativo', 'Legal reference', 'Rechtsgrundlage', 'Référence légale'],
            'portfolio.field.listNumber' => ['Numero distinta', 'List number', 'Listennummer', 'Numéro de bordereau'],
            'portfolio.field.listType' => ['Tipo di distinta', 'List type', 'Listenart', 'Type de bordereau'],
            'portfolio.field.net' => ['Netto ricavo', 'Net proceeds', 'Nettoerlös', 'Produit net'],
            'portfolio.field.newDueDate' => ['Nuova scadenza', 'New due date', 'Neue Fälligkeit', 'Nouvelle échéance'],
            'portfolio.field.newEffectNumber' => ['Numero del nuovo effetto', 'New effect number', 'Nummer des neuen Wertpapiers', 'Numéro du nouvel effet'],
            'portfolio.field.nominal' => ['Valore nominale', 'Nominal amount', 'Nennwert', 'Valeur nominale'],
            'portfolio.field.normalBalance' => ['Saldo normale', 'Normal balance', 'Normalsaldo', 'Solde normal'],
            'portfolio.field.notary' => ['Notaio / ufficiale di protesto', 'Notary / protest officer', 'Notar / Protestbeamter', 'Notaire / officier de protêt'],
            'portfolio.field.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'portfolio.field.number' => ['Numero effetto', 'Effect number', 'Wertpapiernummer', 'Numéro de l’effet'],
            'portfolio.field.offset' => ['Compensazione', 'Offset', 'Verrechnung', 'Compensation'],
            'portfolio.field.openAmount' => ['Residuo', 'Open amount', 'Offener Betrag', 'Solde ouvert'],
            'portfolio.field.partialPayment' => ['Pagamento in conto', 'Payment on account', 'Anzahlung', 'Acompte'],
            'portfolio.field.party' => ['Controparte', 'Counterparty', 'Gegenpartei', 'Contrepartie'],
            'portfolio.field.payee' => ['Beneficiario', 'Payee', 'Begünstigter', 'Bénéficiaire'],
            'portfolio.field.paymentPlace' => ['Luogo di pagamento', 'Place of payment', 'Zahlungsort', 'Lieu de paiement'],
            'portfolio.field.presentationDate' => ['Data di presentazione', 'Presentation date', 'Einreichungsdatum', 'Date de présentation'],
            'portfolio.field.protestFees' => ['Spese di protesto', 'Protest fees', 'Protestkosten', 'Frais de protêt'],
            'portfolio.field.protocol' => ['Protocollo', 'Protocol', 'Protokoll', 'Protocole'],
            'portfolio.field.reason' => ['Motivazione', 'Reason', 'Begründung', 'Motif'],
            'portfolio.field.reasonCode' => ['Codice causale', 'Reason code', 'Ursachencode', 'Code du motif'],
            'portfolio.field.renewalInterest' => ['Interessi di rinnovo', 'Renewal interest', 'Erneuerungszinsen', 'Intérêts de renouvellement'],
            'portfolio.field.receivedOn' => ['Ricevuto il', 'Received on', 'Erhalten am', 'Reçu le'],
            'portfolio.field.recharged' => ['Riaddebitato', 'Recharged', 'Weiterbelastet', 'Refacturé'],
            'portfolio.field.recovery' => ['Recupero', 'Recovery', 'Einbringung', 'Recouvrement'],
            'portfolio.field.role' => ['Ruolo contabile', 'Posting role', 'Buchungsrolle', 'Rôle comptable'],
            'portfolio.field.roundingUnit' => ['Unità di arrotondamento', 'Rounding unit', 'Rundungseinheit', 'Unité d’arrondi'],
            'portfolio.field.scans' => ['Scansioni', 'Scans', 'Scans', 'Scans'],
            'portfolio.field.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'portfolio.field.settledAt' => ['Data di regolamento', 'Settlement date', 'Erledigungsdatum', 'Date de règlement'],
            'portfolio.field.stampDeclared' => ['Bollo assolto', 'Stamp duty paid', 'Entrichtete Stempelsteuer', 'Droit de timbre acquitté'],
            'portfolio.field.stampExpected' => ['Bollo dovuto', 'Stamp duty due', 'Geschuldete Stempelsteuer', 'Droit de timbre dû'],
            'portfolio.field.stampRate' => ['Aliquota bollo ‰', 'Stamp duty rate ‰', 'Stempelsatz ‰', 'Taux du timbre ‰'],
            'portfolio.field.stampStatus' => ['Stato del bollo', 'Stamp duty status', 'Stempelstatus', 'État du timbre'],
            'portfolio.field.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'portfolio.field.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'portfolio.field.type' => ['Tipo di effetto', 'Instrument type', 'Papierart', 'Type d’effet'],
            'portfolio.field.validFrom' => ['Valido dal', 'Valid from', 'Gültig ab', 'Valable dès'],
            'portfolio.field.validTo' => ['Valido fino al', 'Valid until', 'Gültig bis', 'Valable jusqu’au'],
            'portfolio.field.valueDate' => ['Data valuta', 'Value date', 'Valutadatum', 'Date de valeur'],
            'portfolio.field.valueDays' => ['Giorni valuta', 'Value days', 'Valutatage', 'Jours de valeur'],
            'portfolio.kpi.inVault' => ['In cassaforte', 'In the vault', 'Im Tresor', 'Au coffre'],
            'portfolio.kpi.endorsed' => ['Girati a fornitori', 'Endorsed to suppliers', 'An Lieferanten indossiert', 'Endossés à des fournisseurs'],
            'portfolio.kpi.presented' => ['Presentati in banca', 'Presented to the bank', 'Bei der Bank eingereicht', 'Présentés à la banque'],
            'portfolio.kpi.deposited' => ['Assegni versati', 'Deposited checks', 'Eingereichte Checks', 'Chèques remis'],
            'portfolio.kpi.maturing' => ['In scadenza a 30 giorni', 'Maturing in 30 days', 'Fällig in 30 Tagen', 'Échéant sous 30 jours'],
            'portfolio.kpi.dishonored' => ['Insoluti e protestati', 'Unpaid and protested', 'Rückläufer und Proteste', 'Impayés et protestés'],
            'portfolio.kpi.payable' => ['Cambiali passive', 'Payable bills', 'Eigene Wechsel', 'Effets à payer'],
            'portfolio.kpi.castelletto' => ['Castelletto disponibile', 'Castelletto available', 'Verfügbares Kreditlimit', 'Plafond disponible'],
            'portfolio.kpi.ceiling' => ['Fido', 'Ceiling', 'Limite', 'Plafond'],
            'portfolio.kpi.used' => ['Utilizzato', 'Used', 'Beansprucht', 'Utilisé'],
            'portfolio.kpi.effects' => ['effetti', 'effects', 'Wertpapiere', 'effets'],
            'portfolio.kpi.stampIrregular' => ['Bolli irregolari', 'Irregular stamp duty', 'Unregelmässige Stempelsteuer', 'Timbres irréguliers'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function actions(): array
    {
        return [
            'portfolio.action.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'portfolio.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'portfolio.action.collect' => ['Incassa', 'Collect', 'Einziehen', 'Encaisser'],
            'portfolio.action.csv' => ['Esporta CSV', 'Export CSV', 'CSV exportieren', 'Exporter en CSV'],
            'portfolio.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'portfolio.action.depositChecks' => ['Versa assegni', 'Deposit checks', 'Checks einreichen', 'Remettre des chèques'],
            'portfolio.action.details' => ['Dettaglio', 'Details', 'Details', 'Détail'],
            'portfolio.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'portfolio.action.endorse' => ['Gira a fornitore', 'Endorse to supplier', 'An Lieferanten indossieren', 'Endosser à un fournisseur'],
            'portfolio.action.manage' => ['Gestisci', 'Manage', 'Verwalten', 'Gérer'],
            'portfolio.action.menu' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'portfolio.action.newCase' => ['Nuova pratica', 'New case', 'Neuer Fall', 'Nouveau dossier'],
            'portfolio.action.newList' => ['Nuova distinta', 'New list', 'Neue Liste', 'Nouveau bordereau'],
            'portfolio.action.newRule' => ['Nuova regola', 'New rule', 'Neue Regel', 'Nouvelle règle'],
            'portfolio.action.next' => ['Avanti', 'Next', 'Weiter', 'Suivant'],
            'portfolio.action.override' => ['Sovrascrivi per l’azienda', 'Override for the company', 'Für das Unternehmen überschreiben', 'Remplacer pour l’entreprise'],
            'portfolio.action.pay' => ['Paga', 'Pay', 'Bezahlen', 'Payer'],
            'portfolio.action.pdf' => ['Stampa PDF', 'Print PDF', 'PDF drucken', 'Imprimer en PDF'],
            'portfolio.action.presentToBank' => ['Presenta in banca', 'Present to the bank', 'Bei der Bank einreichen', 'Présenter à la banque'],
            'portfolio.action.preview' => ['Anteprima', 'Preview', 'Vorschau', 'Aperçu'],
            'portfolio.action.print' => ['Stampa il modulo', 'Print the form', 'Formular drucken', 'Imprimer le formulaire'],
            'portfolio.action.recharge' => ['Riaddebita al cliente', 'Recharge to the customer', 'Dem Kunden weiterbelasten', 'Refacturer au client'],
            'portfolio.action.recordCredit' => ['Registra accredito banca', 'Record the bank credit', 'Bankgutschrift erfassen', 'Enregistrer le crédit bancaire'],
            'portfolio.action.register' => ['Registra effetto', 'Register effect', 'Wertpapier erfassen', 'Enregistrer un effet'],
            'portfolio.action.registerCase' => ['Registra pratica', 'Register case', 'Fall erfassen', 'Enregistrer le dossier'],
            'portfolio.action.renew' => ['Rinnova', 'Renew', 'Erneuern', 'Renouveler'],
            'portfolio.action.return' => ['Richiamo / insoluto / protesto', 'Recall / unpaid / protest', 'Rückruf / Rückläufer / Protest', 'Rappel / impayé / protêt'],
            'portfolio.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'portfolio.action.saveDraft' => ['Salva come bozza', 'Save as draft', 'Als Entwurf speichern', 'Enregistrer comme brouillon'],
            'portfolio.action.scans' => ['Scansioni', 'Scans', 'Scans', 'Scans'],
            'portfolio.action.settle' => ['Regola', 'Settle', 'Erledigen', 'Régler'],
            'portfolio.action.settleList' => ['Regola a scadenza', 'Settle at maturity', 'Bei Fälligkeit erledigen', 'Régler à l’échéance'],
            'portfolio.action.simulate' => ['Simula condizioni', 'Simulate the terms', 'Konditionen simulieren', 'Simuler les conditions'],
            'portfolio.action.uploadBack' => ['Carica il retro', 'Upload the back', 'Rückseite hochladen', 'Téléverser le verso'],
            'portfolio.action.uploadFront' => ['Carica il fronte', 'Upload the front', 'Vorderseite hochladen', 'Téléverser le recto'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function screens(): array
    {
        return [
            'portfolio.vault.empty' => ['Nessun effetto corrisponde ai filtri.', 'No effect matches the filters.', 'Kein Wertpapier entspricht den Filtern.', 'Aucun effet ne correspond aux filtres.'],
            'portfolio.lists.empty' => ['Nessuna distinta presente.', 'No lists yet.', 'Noch keine Listen vorhanden.', 'Aucun bordereau pour le moment.'],
            'portfolio.lists.builderTitle' => ['Nuova distinta di presentazione', 'New presentation list', 'Neue Einreichungsliste', 'Nouveau bordereau de présentation'],
            'portfolio.lists.depositTitle' => ['Versamento assegni', 'Check deposit', 'Check-Einreichung', 'Remise de chèques'],
            'portfolio.lists.confirmDelete' => ['Eliminare la bozza della distinta?', 'Delete the draft list?', 'Den Listenentwurf löschen?', 'Supprimer le brouillon du bordereau ?'],
            'portfolio.lists.noEffects' => ['Nessun effetto in portafoglio può entrare in questa distinta.', 'No effect in the vault can join this list.', 'Kein Wertpapier im Tresor kann in diese Liste aufgenommen werden.', 'Aucun effet du coffre ne peut rejoindre ce bordereau.'],
            'portfolio.lists.selected' => ['Selezionati', 'Selected', 'Ausgewählt', 'Sélectionnés'],
            'portfolio.lists.stepBank' => ['Banca e castelletto', 'Bank and castelletto', 'Bank und Kreditlimit', 'Banque et plafond'],
            'portfolio.lists.stepEffects' => ['Effetti', 'Effects', 'Wertpapiere', 'Effets'],
            'portfolio.lists.stepTerms' => ['Condizioni', 'Terms', 'Konditionen', 'Conditions'],
            'portfolio.lists.stepConfirm' => ['Conferma', 'Confirm', 'Bestätigen', 'Confirmer'],
            'portfolio.protests.open' => ['Pratiche aperte', 'Open cases', 'Offene Fälle', 'Dossiers ouverts'],
            'portfolio.protests.cases' => ['pratiche', 'cases', 'Fälle', 'dossiers'],
            'portfolio.protests.empty' => ['Nessuna pratica registrata.', 'No cases registered.', 'Keine Fälle erfasst.', 'Aucun dossier enregistré.'],
            'portfolio.protests.newTitle' => ['Nuova pratica di richiamo, insoluto o protesto', 'New recall, unpaid or protest case', 'Neuer Fall: Rückruf, Rückläufer oder Protest', 'Nouveau dossier de rappel, impayé ou protêt'],
            'portfolio.protests.feesOutsideVat' => ['Le spese di protesto sono fuori campo IVA (Art. 15 DPR 633/72).', 'Protest fees are outside the scope of VAT (Art. 15 DPR 633/72).', 'Die Protestkosten liegen ausserhalb des Anwendungsbereichs der MWST (Art. 15 DPR 633/72).', 'Les frais de protêt sont hors champ de la TVA (Art. 15 DPR 633/72).'],
            'portfolio.protests.reopened' => ['Rate riaperte a scadenzario', 'Installments reopened in the schedule', 'Im Fälligkeitsplan wieder geöffnete Raten', 'Échéances rouvertes à l’échéancier'],
            'portfolio.protests.castellettoReleased' => ['Castelletto liberato', 'Castelletto released', 'Freigegebenes Kreditlimit', 'Plafond libéré'],
            'portfolio.protests.supplierReopened' => ['Le partite del fornitore estinte con la girata vengono riaperte.', 'The supplier items settled by the endorsement are reopened.', 'Die durch das Indossament getilgten Lieferantenposten werden wieder geöffnet.', 'Les postes du fournisseur soldés par l’endossement sont rouverts.'],
            'portfolio.protests.creditBlock' => ['Il cliente verrà bloccato per nuovi ordini a credito.', 'The customer will be blocked for new credit orders.', 'Der Kunde wird für neue Kreditaufträge gesperrt.', 'Le client sera bloqué pour les nouvelles commandes à crédit.'],
            'portfolio.protests.creditBlocked' => ['Cliente bloccato', 'Customer blocked', 'Kunde gesperrt', 'Client bloqué'],
            'portfolio.protests.confirmRegister' => ['Registrare la pratica? La scrittura contabile verrà generata.', 'Register the case? The ledger entry will be posted.', 'Den Fall erfassen? Die Buchung wird erstellt.', 'Enregistrer le dossier ? L’écriture comptable sera générée.'],
            'portfolio.settings.castelletto' => ['Castelletto', 'Castelletto', 'Kreditlimite', 'Plafonds'],
            'portfolio.settings.stamp' => ['Bollo cambiario', 'Bill stamp duty', 'Wechselstempel', 'Timbre des effets'],
            'portfolio.settings.accounts' => ['Conti contabili', 'Ledger accounts', 'Buchungskonten', 'Comptes comptables'],
            'portfolio.settings.global' => ['Globale', 'Global', 'Global', 'Globale'],
            'portfolio.settings.active' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'portfolio.settings.inactive' => ['Non attiva', 'Inactive', 'Inaktiv', 'Inactive'],
            'portfolio.register.title' => ['Registra un effetto', 'Register an effect', 'Wertpapier erfassen', 'Enregistrer un effet'],
            'portfolio.register.domicile' => ['Domiciliazione', 'Domicile', 'Domizil', 'Domiciliation'],
            'portfolio.register.parties' => ['Parti', 'Parties', 'Parteien', 'Parties'],
            'portfolio.register.installments' => ['Rate fatture coperte', 'Invoice installments covered', 'Gedeckte Rechnungsraten', 'Échéances de factures couvertes'],
            'portfolio.register.supplierItems' => ['Partite fornitore coperte', 'Supplier items covered', 'Gedeckte Lieferantenposten', 'Postes fournisseur couverts'],
            'portfolio.register.noInstallments' => ['Il cliente non ha rate aperte da coprire.', 'The customer has no open installments to cover.', 'Der Kunde hat keine offenen Raten zur Deckung.', 'Le client n’a aucune échéance ouverte à couvrir.'],
            'portfolio.register.noSupplierItems' => ['Il fornitore non ha partite aperte da coprire.', 'The supplier has no open items to cover.', 'Der Lieferant hat keine offenen Posten zur Deckung.', 'Le fournisseur n’a aucun poste ouvert à couvrir.'],
            'portfolio.register.coveredTotal' => ['Totale coperto', 'Total covered', 'Gedeckter Gesamtbetrag', 'Total couvert'],
            'portfolio.register.scans' => ['Scansioni fronte e retro', 'Front and back scans', 'Scans Vorder- und Rückseite', 'Scans recto et verso'],
            'portfolio.register.stampShortfall' => ['Bollo insufficiente: mancano {amount}.', 'Stamp duty insufficient: {amount} short.', 'Stempelsteuer ungenügend: es fehlen {amount}.', 'Droit de timbre insuffisant : il manque {amount}.'],
            'portfolio.detail.renewals' => ['Rinnovi', 'Renewals', 'Erneuerungen', 'Renouvellements'],
            'portfolio.detail.scans' => ['Scansioni', 'Scans', 'Scans', 'Scans'],
            'portfolio.detail.noScans' => ['Nessuna scansione caricata.', 'No scans uploaded.', 'Keine Scans hochgeladen.', 'Aucun scan téléversé.'],
            'portfolio.detail.allocations' => ['Coperture e compensazioni', 'Coverage and offsets', 'Deckungen und Verrechnungen', 'Couvertures et compensations'],
            'portfolio.detail.cases' => ['Pratiche', 'Cases', 'Fälle', 'Dossiers'],
            'portfolio.detail.trail' => ['Storico del ciclo di vita', 'Lifecycle trail', 'Verlauf des Lebenszyklus', 'Historique du cycle de vie'],
            'portfolio.detail.start' => ['Inizio', 'Start', 'Beginn', 'Début'],
            'portfolio.detail.primaNota' => ['Prima Nota', 'Journal entry', 'Journalbuchung', 'Écriture comptable'],
            'portfolio.endorse.title' => ['Girata a fornitore', 'Endorsement to a supplier', 'Indossament an einen Lieferanten', 'Endossement à un fournisseur'],
            'portfolio.endorse.hint' => ['L’effetto passa al fornitore a estinzione delle sue partite aperte; il rischio resta in evidenza fino all’incasso.', 'The effect passes to the supplier in settlement of the open items; the contingent liability stays on record until collection.', 'Das Wertpapier geht zur Tilgung der offenen Posten an den Lieferanten; das Eventualrisiko bleibt bis zum Einzug bestehen.', 'L’effet passe au fournisseur en règlement de ses postes ouverts ; le risque reste enregistré jusqu’à l’encaissement.'],
            'portfolio.endorse.items' => ['Partite del fornitore da estinguere', 'Supplier items to settle', 'Zu tilgende Lieferantenposten', 'Postes du fournisseur à solder'],
            'portfolio.endorse.offsetTotal' => ['Totale compensato', 'Total offset', 'Verrechneter Gesamtbetrag', 'Total compensé'],
            'portfolio.renew.title' => ['Rinnovo dell’effetto', 'Renewal of the effect', 'Erneuerung des Wertpapiers', 'Renouvellement de l’effet'],
            'portfolio.renew.hint' => ['Il rinnovo, totale o parziale, differisce la scadenza: gli interessi di dilazione maturano sul residuo e sono ricavi esenti IVA (Art. 10 DPR 633/72).', 'A total or partial renewal defers the maturity: the deferral interest accrues on the residual and is income exempt from VAT (Art. 10 DPR 633/72).', 'Eine vollständige oder teilweise Erneuerung verschiebt die Fälligkeit: Die Stundungszinsen fallen auf den Restbetrag an und sind von der MWST befreit (Art. 10 DPR 633/72).', 'Le renouvellement, total ou partiel, reporte l’échéance : les intérêts de report courent sur le solde et sont un produit exonéré de TVA (Art. 10 DPR 633/72).'],
            'portfolio.renew.balance' => ['Saldo da rinnovare', 'Balance to renew', 'Zu erneuernder Saldo', 'Solde à renouveler'],
            'portfolio.renew.charges' => ['Spese addebitate', 'Charges', 'Belastete Spesen', 'Frais facturés'],
            'portfolio.renew.payment' => ['Pagamento in conto', 'Payment on account', 'Anzahlung', 'Acompte'],
            'portfolio.renew.residual' => ['Residuo', 'Residual', 'Restbetrag', 'Solde résiduel'],
            'portfolio.renew.days' => ['Giorni di dilazione', 'Deferral days', 'Stundungstage', 'Jours de report'],
            'portfolio.renew.interest' => ['Interessi di dilazione', 'Deferral interest', 'Stundungszinsen', 'Intérêts de report'],
            'portfolio.renew.newBill' => ['Nuovo effetto', 'New effect', 'Neues Wertpapier', 'Nouvel effet'],
            'portfolio.settle.titleCollect' => ['Incasso dell’effetto', 'Collection of the effect', 'Einzug des Wertpapiers', 'Encaissement de l’effet'],
            'portfolio.settle.titlePay' => ['Pagamento della cambiale passiva', 'Payment of the payable bill', 'Zahlung des eigenen Wechsels', 'Paiement de l’effet à payer'],
            'portfolio.settle.hint.IN_PORTAFOGLIO' => ['L’effetto viene incassato allo sportello o sul conto: il credito verso il cliente si chiude.', 'The effect is collected at the counter or on the account: the receivable from the customer is closed.', 'Das Wertpapier wird am Schalter oder auf dem Konto eingezogen: die Kundenforderung wird geschlossen.', 'L’effet est encaissé au guichet ou sur le compte : la créance sur le client est soldée.'],
            'portfolio.settle.hint.GIRATO_A_FORNITORE' => ['Il fornitore ha incassato l’effetto: il rischio per girata si chiude.', 'The supplier collected the effect: the endorsement risk is closed.', 'Der Lieferant hat das Wertpapier eingezogen: das Indossamentsrisiko wird geschlossen.', 'Le fournisseur a encaissé l’effet : le risque d’endossement est clos.'],
            'portfolio.settle.hint.INSOLUTO' => ['Importo ricevuto dopo l’insoluto: il credito riaperto viene chiuso.', 'Money received after the unpaid return: the reopened receivable is closed.', 'Nach dem Rückläufer eingegangener Betrag: die wieder geöffnete Forderung wird geschlossen.', 'Somme reçue après l’impayé : la créance rouverte est soldée.'],
            'portfolio.settle.hint.PROTESTATO' => ['Importo ricevuto dopo il protesto: il credito riaperto viene chiuso.', 'Money received after the protest: the reopened receivable is closed.', 'Nach dem Protest eingegangener Betrag: die wieder geöffnete Forderung wird geschlossen.', 'Somme reçue après le protêt : la créance rouverte est soldée.'],
            'portfolio.settle.hint.PAGATO' => ['L’effetto è già stato pagato.', 'The effect has already been paid.', 'Das Wertpapier wurde bereits bezahlt.', 'L’effet a déjà été payé.'],
            'portfolio.settle.hint.INCASSATO' => ['L’effetto è già stato incassato.', 'The effect has already been collected.', 'Das Wertpapier wurde bereits eingezogen.', 'L’effet a déjà été encaissé.'],
            'portfolio.settle.hint.RINNOVATO' => ['L’effetto è stato rinnovato: si regola il nuovo effetto.', 'The effect was renewed: settle the new effect.', 'Das Wertpapier wurde erneuert: das neue Wertpapier wird erledigt.', 'L’effet a été renouvelé : on règle le nouvel effet.'],
            'portfolio.settle.hint.RICHIAMATO' => ['L’effetto è stato richiamato dalla banca.', 'The effect was recalled from the bank.', 'Das Wertpapier wurde von der Bank zurückgerufen.', 'L’effet a été rappelé de la banque.'],
            'portfolio.settle.hint.PRESENTATO_ALLO_SCONTO' => ['L’effetto è in una distinta di sconto: si regola dalla distinta.', 'The effect is in a discount list: settle it from the list.', 'Das Wertpapier liegt in einer Diskontliste: Erledigung über die Liste.', 'L’effet est dans un bordereau d’escompte : réglez-le depuis le bordereau.'],
            'portfolio.settle.hint.PRESENTATO_AL_SBF' => ['L’effetto è in una distinta SBF: si regola dalla distinta.', 'The effect is in an SBF list: settle it from the list.', 'Das Wertpapier liegt in einer SBF-Liste: Erledigung über die Liste.', 'L’effet est dans un bordereau SBF : réglez-le depuis le bordereau.'],
            'portfolio.settle.hint.PRESENTATO_AL_DOPO_INCASSO' => ['L’effetto è in una distinta dopo incasso: si regola dalla distinta.', 'The effect is in an after-collection list: settle it from the list.', 'Das Wertpapier liegt in einer Inkassoliste: Erledigung über die Liste.', 'L’effet est dans un bordereau après encaissement : réglez-le depuis le bordereau.'],
            'portfolio.settle.hint.VERSATO_IN_BANCA' => ['L’assegno è stato versato in banca: si regola dalla distinta di versamento.', 'The check was deposited at the bank: settle it from the deposit list.', 'Der Check wurde bei der Bank eingereicht: Erledigung über die Einreichungsliste.', 'Le chèque a été remis à la banque : réglez-le depuis le bordereau de remise.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'portfolio.message.accountSaved' => ['Conto salvato.', 'Account saved.', 'Konto gespeichert.', 'Compte enregistré.'],
            'portfolio.message.caseRegistered' => ['Pratica registrata.', 'Case registered.', 'Fall erfasst.', 'Dossier enregistré.'],
            'portfolio.message.ceilingSaved' => ['Fido salvato.', 'Ceiling saved.', 'Limite gespeichert.', 'Plafond enregistré.'],
            'portfolio.message.checksDeposited' => ['Assegni versati in banca.', 'Checks deposited at the bank.', 'Checks bei der Bank eingereicht.', 'Chèques remis à la banque.'],
            'portfolio.message.downloaded' => ['File scaricato.', 'File downloaded.', 'Datei heruntergeladen.', 'Fichier téléchargé.'],
            'portfolio.message.endorsed' => ['Effetto girato al fornitore.', 'Effect endorsed to the supplier.', 'Wertpapier an den Lieferanten indossiert.', 'Effet endossé au fournisseur.'],
            'portfolio.message.listCredited' => ['Accredito registrato.', 'Credit recorded.', 'Gutschrift erfasst.', 'Crédit enregistré.'],
            'portfolio.message.listDeleted' => ['Bozza eliminata.', 'Draft deleted.', 'Entwurf gelöscht.', 'Brouillon supprimé.'],
            'portfolio.message.listPresented' => ['Distinta presentata in banca.', 'List presented to the bank.', 'Liste bei der Bank eingereicht.', 'Bordereau présenté à la banque.'],
            'portfolio.message.listQuoted' => ['Simulazione eseguita.', 'Simulation done.', 'Simulation durchgeführt.', 'Simulation effectuée.'],
            'portfolio.message.listSaved' => ['Bozza della distinta salvata.', 'List draft saved.', 'Listenentwurf gespeichert.', 'Brouillon du bordereau enregistré.'],
            'portfolio.message.listSettled' => ['Distinta regolata a scadenza.', 'List settled at maturity.', 'Liste bei Fälligkeit erledigt.', 'Bordereau réglé à l’échéance.'],
            'portfolio.message.printed' => ['Modulo generato.', 'Form generated.', 'Formular erstellt.', 'Formulaire généré.'],
            'portfolio.message.recharged' => ['Spese riaddebitate al cliente.', 'Charges recharged to the customer.', 'Spesen dem Kunden weiterbelastet.', 'Frais refacturés au client.'],
            'portfolio.message.recoverySaved' => ['Stato di recupero aggiornato.', 'Recovery status updated.', 'Einbringungsstatus aktualisiert.', 'Statut de recouvrement mis à jour.'],
            'portfolio.message.registered' => ['Effetto registrato.', 'Effect registered.', 'Wertpapier erfasst.', 'Effet enregistré.'],
            'portfolio.message.renewed' => ['Effetto rinnovato.', 'Effect renewed.', 'Wertpapier erneuert.', 'Effet renouvelé.'],
            'portfolio.message.ruleSaved' => ['Regola salvata.', 'Rule saved.', 'Regel gespeichert.', 'Règle enregistrée.'],
            'portfolio.message.scanSaved' => ['Scansione salvata.', 'Scan saved.', 'Scan gespeichert.', 'Scan enregistré.'],
            'portfolio.message.settled' => ['Operazione registrata.', 'Operation recorded.', 'Vorgang erfasst.', 'Opération enregistrée.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enums(): array
    {
        return [
            'portfolio.effectType.ASSEGNO_BANCARIO' => ['Assegno bancario', 'Bank check', 'Bankcheck', 'Chèque bancaire'],
            'portfolio.effectType.ASSEGNO_CIRCOLARE' => ['Assegno circolare', 'Cashier’s check', 'Bankcheck (Cashier’s Check)', 'Chèque de banque'],
            'portfolio.effectType.PAGHERO' => ['Pagherò (vaglia cambiario)', 'Promissory note (pagherò)', 'Eigenwechsel (Pagherò)', 'Billet à ordre (pagherò)'],
            'portfolio.effectType.TRATTA_ACCETTATA' => ['Tratta accettata', 'Accepted draft', 'Akzeptierter Wechsel', 'Traite acceptée'],
            'portfolio.effectType.CAMBIALE_PASSIVA' => ['Cambiale passiva', 'Payable bill', 'Eigener Wechsel (Schuldwechsel)', 'Effet à payer'],
            'portfolio.direction.ATTIVO' => ['Attivo (da incassare)', 'Receivable', 'Aktiv (einzuziehen)', 'Actif (à encaisser)'],
            'portfolio.direction.PASSIVO' => ['Passivo (da pagare)', 'Payable', 'Passiv (zu zahlen)', 'Passif (à payer)'],
            'portfolio.status.IN_PORTAFOGLIO' => ['In portafoglio', 'In portfolio', 'Im Portefeuille', 'En portefeuille'],
            'portfolio.status.GIRATO_A_FORNITORE' => ['Girato a fornitore', 'Endorsed to supplier', 'An Lieferanten indossiert', 'Endossé à un fournisseur'],
            'portfolio.status.PRESENTATO_ALLO_SCONTO' => ['Presentato allo sconto', 'Presented for discount', 'Zum Diskont eingereicht', 'Présenté à l’escompte'],
            'portfolio.status.PRESENTATO_AL_SBF' => ['Presentato al SBF', 'Presented for SBF', 'Für SBF eingereicht', 'Présenté au SBF'],
            'portfolio.status.PRESENTATO_AL_DOPO_INCASSO' => ['Presentato al dopo incasso', 'Presented after collection', 'Zum Inkasso eingereicht', 'Présenté après encaissement'],
            'portfolio.status.VERSATO_IN_BANCA' => ['Versato in banca', 'Deposited at the bank', 'Bei der Bank eingereicht', 'Remis à la banque'],
            'portfolio.status.RINNOVATO' => ['Rinnovato', 'Renewed', 'Erneuert', 'Renouvelé'],
            'portfolio.status.INCASSATO' => ['Incassato', 'Collected', 'Eingezogen', 'Encaissé'],
            'portfolio.status.PAGATO' => ['Pagato', 'Paid', 'Bezahlt', 'Payé'],
            'portfolio.status.RICHIAMATO' => ['Richiamato', 'Recalled', 'Zurückgerufen', 'Rappelé'],
            'portfolio.status.INSOLUTO' => ['Insoluto', 'Unpaid', 'Rückläufer', 'Impayé'],
            'portfolio.status.PROTESTATO' => ['Protestato', 'Protested', 'Protestiert', 'Protesté'],
            'portfolio.stamp.REGOLARE' => ['Bollo regolare', 'Stamp duty regular', 'Stempelsteuer in Ordnung', 'Timbre régulier'],
            'portfolio.stamp.INSUFFICIENTE' => ['Bollo insufficiente', 'Stamp duty insufficient', 'Stempelsteuer ungenügend', 'Timbre insuffisant'],
            'portfolio.stamp.NON_DOVUTO' => ['Bollo non dovuto', 'No stamp duty due', 'Keine Stempelsteuer geschuldet', 'Aucun timbre dû'],
            'portfolio.side.FRONT' => ['Fronte', 'Front', 'Vorderseite', 'Recto'],
            'portfolio.side.BACK' => ['Retro', 'Back', 'Rückseite', 'Verso'],
            'portfolio.allocation.COVERS_RECEIVABLE' => ['Copre una rata cliente', 'Covers a customer installment', 'Deckt eine Kundenrate', 'Couvre une échéance client'],
            'portfolio.allocation.COVERS_PAYABLE' => ['Copre una partita fornitore', 'Covers a supplier item', 'Deckt einen Lieferantenposten', 'Couvre un poste fournisseur'],
            'portfolio.allocation.ENDORSEMENT_OFFSET' => ['Compensazione per girata', 'Endorsement offset', 'Verrechnung durch Indossament', 'Compensation par endossement'],
            'portfolio.allocation.covered' => ['Coperto', 'Covered', 'Gedeckt', 'Couvert'],
            'portfolio.allocation.released' => ['Liberato', 'Released', 'Freigegeben', 'Libéré'],
            'portfolio.event.REGISTERED' => ['Registrato', 'Registered', 'Erfasst', 'Enregistré'],
            'portfolio.event.ENDORSED' => ['Girato', 'Endorsed', 'Indossiert', 'Endossé'],
            'portfolio.event.PRESENTED' => ['Presentato in banca', 'Presented to the bank', 'Bei der Bank eingereicht', 'Présenté à la banque'],
            'portfolio.event.BANK_CREDIT' => ['Accredito banca', 'Bank credit', 'Bankgutschrift', 'Crédit bancaire'],
            'portfolio.event.COLLECTED' => ['Incassato', 'Collected', 'Eingezogen', 'Encaissé'],
            'portfolio.event.PAID' => ['Pagato', 'Paid', 'Bezahlt', 'Payé'],
            'portfolio.event.RENEWED' => ['Rinnovato', 'Renewed', 'Erneuert', 'Renouvelé'],
            'portfolio.event.RECALLED' => ['Richiamato', 'Recalled', 'Zurückgerufen', 'Rappelé'],
            'portfolio.event.UNPAID' => ['Insoluto', 'Unpaid', 'Rückläufer', 'Impayé'],
            'portfolio.event.PROTESTED' => ['Protestato', 'Protested', 'Protestiert', 'Protesté'],
            'portfolio.listType.DISTINTA_SCONTO' => ['Distinta di sconto', 'Discount list', 'Diskontliste', 'Bordereau d’escompte'],
            'portfolio.listType.DISTINTA_SBF' => ['Distinta SBF (salvo buon fine)', 'SBF list (subject to collection)', 'SBF-Liste (Eingang vorbehalten)', 'Bordereau SBF (sauf bonne fin)'],
            'portfolio.listType.DISTINTA_DOPO_INCASSO' => ['Distinta dopo incasso', 'After-collection list', 'Inkassoliste', 'Bordereau après encaissement'],
            'portfolio.listType.DISTINTA_VERSAMENTO_ASSEGNI' => ['Distinta di versamento assegni', 'Check deposit list', 'Check-Einreichungsliste', 'Bordereau de remise de chèques'],
            'portfolio.listStatus.BOZZA' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'portfolio.listStatus.PRESENTATA' => ['Presentata', 'Presented', 'Eingereicht', 'Présentée'],
            'portfolio.listStatus.ACCREDITATA' => ['Accreditata', 'Credited', 'Gutgeschrieben', 'Créditée'],
            'portfolio.listStatus.CHIUSA' => ['Chiusa', 'Closed', 'Abgeschlossen', 'Clôturée'],
            'portfolio.itemStatus.OPEN' => ['Aperto', 'Open', 'Offen', 'Ouvert'],
            'portfolio.itemStatus.SETTLED' => ['Regolato', 'Settled', 'Erledigt', 'Réglé'],
            'portfolio.itemStatus.RETURNED' => ['Rientrato', 'Returned', 'Zurückgekommen', 'Retourné'],
            'portfolio.dossierKind.RICHIAMO' => ['Richiamo', 'Recall', 'Rückruf', 'Rappel'],
            'portfolio.dossierKind.INSOLUTO' => ['Insoluto', 'Unpaid return', 'Rückläufer', 'Impayé'],
            'portfolio.dossierKind.PROTESTATO' => ['Protesto', 'Protest', 'Protest', 'Protêt'],
            'portfolio.kind.RICHIAMO' => ['Richiamo', 'Recall', 'Rückruf', 'Rappel'],
            'portfolio.kind.INSOLUTO' => ['Insoluto', 'Unpaid return', 'Rückläufer', 'Impayé'],
            'portfolio.kind.PROTESTATO' => ['Protesto', 'Protest', 'Protest', 'Protêt'],
            'portfolio.recovery.APERTO' => ['Aperto', 'Open', 'Offen', 'Ouvert'],
            'portfolio.recovery.RIADDEBITATO' => ['Riaddebitato', 'Recharged', 'Weiterbelastet', 'Refacturé'],
            'portfolio.recovery.IN_RECUPERO_LEGALE' => ['In recupero legale', 'In legal recovery', 'In rechtlicher Einbringung', 'En recouvrement judiciaire'],
            'portfolio.recovery.CHIUSO' => ['Chiuso', 'Closed', 'Abgeschlossen', 'Clôturé'],
            'portfolio.accountType.asset' => ['Attività', 'Asset', 'Aktiv', 'Actif'],
            'portfolio.accountType.liability' => ['Passività', 'Liability', 'Passiv', 'Passif'],
            'portfolio.accountType.expense' => ['Costo', 'Expense', 'Aufwand', 'Charge'],
            'portfolio.accountType.revenue' => ['Ricavo', 'Revenue', 'Ertrag', 'Produit'],
            'portfolio.normalBalance.debit' => ['Dare', 'Debit', 'Soll', 'Débit'],
            'portfolio.normalBalance.credit' => ['Avere', 'Credit', 'Haben', 'Crédit'],
            'portfolio.role.bills_in_portfolio' => ['Effetti in portafoglio', 'Bills in portfolio', 'Wechsel im Portefeuille', 'Effets en portefeuille'],
            'portfolio.role.checks_on_hand' => ['Assegni in cassa', 'Checks on hand', 'Checks in der Kasse', 'Chèques en caisse'],
            'portfolio.role.bills_sbf' => ['Effetti presentati SBF', 'Bills presented SBF', 'Wechsel SBF eingereicht', 'Effets présentés SBF'],
            'portfolio.role.bills_after_collection' => ['Effetti dopo incasso', 'Bills after collection', 'Wechsel zum Inkasso', 'Effets après encaissement'],
            'portfolio.role.checks_deposited' => ['Assegni versati', 'Checks deposited', 'Eingereichte Checks', 'Chèques remis'],
            'portfolio.role.payable_bills' => ['Cambiali passive', 'Payable bills', 'Schuldwechsel', 'Effets à payer'],
            'portfolio.role.sbf_advances' => ['Anticipi SBF', 'SBF advances', 'SBF-Vorschüsse', 'Avances SBF'],
            'portfolio.role.discount_interest' => ['Interessi di sconto', 'Discount interest', 'Diskontzinsen', 'Intérêts d’escompte'],
            'portfolio.role.bank_fees' => ['Spese e commissioni bancarie', 'Bank fees and commissions', 'Bankspesen und Kommissionen', 'Frais et commissions bancaires'],
            'portfolio.role.deferral_cost' => ['Interessi passivi di dilazione', 'Deferral interest expense', 'Stundungszinsaufwand', 'Charges d’intérêts de report'],
            'portfolio.role.deferral_income' => ['Interessi attivi di dilazione', 'Deferral interest income', 'Stundungszinsertrag', 'Produits d’intérêts de report'],
            'portfolio.role.default_interest_income' => ['Interessi di mora attivi', 'Default interest income', 'Verzugszinsertrag', 'Produits d’intérêts de retard'],
            'portfolio.role.risk_discounted' => ['Rischio effetti scontati', 'Discounted bills risk', 'Risiko diskontierter Wechsel', 'Risque des effets escomptés'],
            'portfolio.role.risk_discounted_counter' => ['Rischi effetti scontati (contropartita)', 'Discounted bills risk (counterpart)', 'Risiko diskontierter Wechsel (Gegenkonto)', 'Risque des effets escomptés (contrepartie)'],
            'portfolio.role.risk_endorsed' => ['Rischio effetti girati', 'Endorsed bills risk', 'Risiko indossierter Wechsel', 'Risque des effets endossés'],
            'portfolio.role.risk_endorsed_counter' => ['Rischi effetti girati (contropartita)', 'Endorsed bills risk (counterpart)', 'Risiko indossierter Wechsel (Gegenkonto)', 'Risque des effets endossés (contrepartie)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'portfolio.error.generic' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L’opération a échoué.'],
            'portfolio.error.illegal_transition' => ['Lo stato dell’effetto non consente questa operazione.', 'The status of the effect does not allow this operation.', 'Der Status des Wertpapiers erlaubt diesen Vorgang nicht.', 'Le statut de l’effet n’autorise pas cette opération.'],
            'portfolio.error.lifecycle_event_immutable' => ['Lo storico del ciclo di vita non è modificabile.', 'The lifecycle trail cannot be changed.', 'Der Verlauf des Lebenszyklus kann nicht geändert werden.', 'L’historique du cycle de vie n’est pas modifiable.'],
            'portfolio.error.fiscal_period' => ['Il periodo fiscale della data indicata è chiuso.', 'The fiscal period of that date is closed.', 'Die Steuerperiode des angegebenen Datums ist geschlossen.', 'La période fiscale de cette date est clôturée.'],
            'portfolio.error.unbalanced_entry' => ['La scrittura contabile non quadra.', 'The ledger entry is not balanced.', 'Die Buchung ist nicht ausgeglichen.', 'L’écriture comptable n’est pas équilibrée.'],
            'portfolio.error.unknown_account_role' => ['Ruolo contabile sconosciuto.', 'Unknown posting role.', 'Unbekannte Buchungsrolle.', 'Rôle comptable inconnu.'],
            'portfolio.error.stamp_rule_not_found' => ['Regola del bollo non trovata.', 'Stamp duty rule not found.', 'Stempelregel nicht gefunden.', 'Règle du timbre introuvable.'],
            'portfolio.error.global_rule_read_only' => ['Le regole globali sono in sola lettura: creare una regola aziendale.', 'Global rules are read-only: create a company rule.', 'Globale Regeln sind schreibgeschützt: eine Unternehmensregel erstellen.', 'Les règles globales sont en lecture seule : créez une règle d’entreprise.'],
            'portfolio.error.bank_account_not_found' => ['Conto bancario non trovato.', 'Bank account not found.', 'Bankkonto nicht gefunden.', 'Compte bancaire introuvable.'],
            'portfolio.error.effect_not_found' => ['Effetto non trovato.', 'Effect not found.', 'Wertpapier nicht gefunden.', 'Effet introuvable.'],
            'portfolio.error.effect_not_editable' => ['L’effetto non è più modificabile.', 'The effect can no longer be edited.', 'Das Wertpapier kann nicht mehr bearbeitet werden.', 'L’effet n’est plus modifiable.'],
            'portfolio.error.attachment_not_found' => ['Scansione non trovata.', 'Scan not found.', 'Scan nicht gefunden.', 'Scan introuvable.'],
            'portfolio.error.customer_required' => ['Indicare il cliente.', 'The customer is required.', 'Der Kunde ist erforderlich.', 'Le client est obligatoire.'],
            'portfolio.error.supplier_required' => ['Indicare il fornitore.', 'The supplier is required.', 'Der Lieferant ist erforderlich.', 'Le fournisseur est obligatoire.'],
            'portfolio.error.duplicate_effect_number' => ['Esiste già un effetto con questo numero.', 'An effect with this number already exists.', 'Ein Wertpapier mit dieser Nummer existiert bereits.', 'Un effet portant ce numéro existe déjà.'],
            'portfolio.error.duplicate_allocation' => ['La stessa rata o partita è indicata più volte.', 'The same installment or item is listed more than once.', 'Dieselbe Rate oder derselbe Posten ist mehrfach aufgeführt.', 'La même échéance ou le même poste est indiqué plusieurs fois.'],
            'portfolio.error.installment_not_open' => ['La rata non è aperta.', 'The installment is not open.', 'Die Rate ist nicht offen.', 'L’échéance n’est pas ouverte.'],
            'portfolio.error.installment_customer_mismatch' => ['La rata appartiene a un altro cliente.', 'The installment belongs to another customer.', 'Die Rate gehört einem anderen Kunden.', 'L’échéance appartient à un autre client.'],
            'portfolio.error.installment_currency_mismatch' => ['La valuta della rata è diversa da quella dell’effetto.', 'The installment currency differs from the effect currency.', 'Die Währung der Rate weicht von der des Wertpapiers ab.', 'La devise de l’échéance diffère de celle de l’effet.'],
            'portfolio.error.allocation_exceeds_open' => ['L’importo coperto supera il residuo aperto.', 'The covered amount exceeds the open amount.', 'Der gedeckte Betrag übersteigt den offenen Betrag.', 'Le montant couvert dépasse le solde ouvert.'],
            'portfolio.error.allocation_exceeds_effect' => ['L’importo coperto supera l’importo dell’effetto.', 'The covered amount exceeds the effect amount.', 'Der gedeckte Betrag übersteigt den Betrag des Wertpapiers.', 'Le montant couvert dépasse le montant de l’effet.'],
            'portfolio.error.open_item_not_found' => ['Partita fornitore non trovata.', 'Supplier item not found.', 'Lieferantenposten nicht gefunden.', 'Poste fournisseur introuvable.'],
            'portfolio.error.open_item_supplier_mismatch' => ['La partita appartiene a un altro fornitore.', 'The item belongs to another supplier.', 'Der Posten gehört einem anderen Lieferanten.', 'Le poste appartient à un autre fournisseur.'],
            'portfolio.error.open_item_not_payable' => ['La partita non è pagabile.', 'The item is not payable.', 'Der Posten ist nicht zahlbar.', 'Le poste n’est pas payable.'],
            'portfolio.error.only_receivable_effects' => ['L’operazione riguarda solo gli effetti attivi.', 'The operation applies to receivable effects only.', 'Der Vorgang betrifft nur aktive Wertpapiere.', 'L’opération ne concerne que les effets à encaisser.'],
            'portfolio.error.endorsement_amount_mismatch' => ['Il totale delle partite estinte deve coincidere con l’importo dell’effetto.', 'The total of the settled items must match the effect amount.', 'Die Summe der getilgten Posten muss dem Betrag des Wertpapiers entsprechen.', 'Le total des postes soldés doit correspondre au montant de l’effet.'],
            'portfolio.error.settle_through_list' => ['L’effetto è in una distinta: si regola dalla distinta.', 'The effect is in a list: settle it from the list.', 'Das Wertpapier liegt in einer Liste: Erledigung über die Liste.', 'L’effet est dans un bordereau : réglez-le depuis le bordereau.'],
            'portfolio.error.payment_exceeds_balance' => ['Il pagamento supera il saldo da rinnovare.', 'The payment exceeds the balance to renew.', 'Die Zahlung übersteigt den zu erneuernden Saldo.', 'Le paiement dépasse le solde à renouveler.'],
            'portfolio.error.renewal_nothing_left' => ['Nulla da rinnovare: il pagamento copre l’intero saldo.', 'Nothing to renew: the payment covers the whole balance.', 'Nichts zu erneuern: die Zahlung deckt den gesamten Saldo.', 'Rien à renouveler : le paiement couvre tout le solde.'],
            'portfolio.error.bank_account_required' => ['Indicare il conto bancario.', 'The bank account is required.', 'Das Bankkonto ist erforderlich.', 'Le compte bancaire est obligatoire.'],
            'portfolio.error.ceiling_below_utilization' => ['Il fido non può essere inferiore all’utilizzo corrente.', 'The ceiling cannot be lower than the current utilisation.', 'Das Limit darf nicht unter der aktuellen Beanspruchung liegen.', 'Le plafond ne peut pas être inférieur à l’utilisation actuelle.'],
            'portfolio.error.castelletto_exceeded' => ['La distinta supera il castelletto disponibile della banca.', 'The list exceeds the available castelletto of the bank.', 'Die Liste übersteigt das verfügbare Kreditlimit der Bank.', 'Le bordereau dépasse le plafond disponible de la banque.'],
            'portfolio.error.list_not_found' => ['Distinta non trovata.', 'List not found.', 'Liste nicht gefunden.', 'Bordereau introuvable.'],
            'portfolio.error.list_not_draft' => ['Solo una distinta in bozza può essere presentata o eliminata.', 'Only a draft list can be presented or deleted.', 'Nur eine Liste im Entwurf kann eingereicht oder gelöscht werden.', 'Seul un bordereau en brouillon peut être présenté ou supprimé.'],
            'portfolio.error.list_not_presented' => ['La distinta non è stata presentata.', 'The list has not been presented.', 'Die Liste wurde nicht eingereicht.', 'Le bordereau n’a pas été présenté.'],
            'portfolio.error.credit_not_applicable' => ['L’accredito non si applica a questo tipo di distinta.', 'The credit does not apply to this list type.', 'Die Gutschrift gilt nicht für diese Listenart.', 'Le crédit ne s’applique pas à ce type de bordereau.'],
            'portfolio.error.value_date_not_reached' => ['La data valuta non è ancora trascorsa.', 'The value date has not been reached yet.', 'Das Valutadatum ist noch nicht erreicht.', 'La date de valeur n’est pas encore atteinte.'],
            'portfolio.error.nothing_to_settle' => ['Nessun effetto da regolare.', 'Nothing to settle.', 'Nichts zu erledigen.', 'Rien à régler.'],
            'portfolio.error.effect_not_with_bank' => ['L’effetto non è presso la banca.', 'The effect is not with the bank.', 'Das Wertpapier liegt nicht bei der Bank.', 'L’effet n’est pas auprès de la banque.'],
            'portfolio.error.effect_not_in_portfolio' => ['L’effetto non è in portafoglio.', 'The effect is not in the vault.', 'Das Wertpapier liegt nicht im Portefeuille.', 'L’effet n’est pas en portefeuille.'],
            'portfolio.error.effect_type_not_accepted' => ['Questo tipo di effetto non può entrare nella distinta.', 'This effect type cannot join the list.', 'Diese Papierart kann nicht in die Liste aufgenommen werden.', 'Ce type d’effet ne peut pas rejoindre le bordereau.'],
            'portfolio.error.effect_in_other_list' => ['L’effetto è già in un’altra distinta.', 'The effect is already in another list.', 'Das Wertpapier liegt bereits in einer anderen Liste.', 'L’effet figure déjà dans un autre bordereau.'],
            'portfolio.error.effect_already_matured' => ['L’effetto è già scaduto alla data di presentazione.', 'The effect has already matured on the presentation date.', 'Das Wertpapier ist am Einreichungsdatum bereits fällig.', 'L’effet est déjà échu à la date de présentation.'],
            'portfolio.error.mixed_currency' => ['Una distinta non può mescolare valute diverse.', 'A list cannot mix currencies.', 'Eine Liste kann keine Währungen mischen.', 'Un bordereau ne peut pas mélanger plusieurs devises.'],
            'portfolio.error.dossier_not_found' => ['Pratica non trovata.', 'Case not found.', 'Fall nicht gefunden.', 'Dossier introuvable.'],
            'portfolio.error.recall_has_no_protest_costs' => ['Un richiamo non comporta spese di protesto, di banca o interessi di mora.', 'A recall carries no protest fees, bank fees or default interest.', 'Ein Rückruf verursacht keine Protestkosten, Bankspesen oder Verzugszinsen.', 'Un rappel n’entraîne ni frais de protêt, ni frais bancaires, ni intérêts de retard.'],
            'portfolio.error.protest_fees_require_protest' => ['Le spese di protesto e il notaio richiedono un protesto.', 'Protest fees and the notary require a protest.', 'Protestkosten und Notar setzen einen Protest voraus.', 'Les frais de protêt et le notaire supposent un protêt.'],
            'portfolio.error.recovery_transition_not_allowed' => ['Questo passaggio dello stato di recupero non è consentito.', 'This recovery status change is not allowed.', 'Dieser Wechsel des Einbringungsstatus ist nicht erlaubt.', 'Ce changement de statut de recouvrement n’est pas autorisé.'],
            'portfolio.error.nothing_to_recharge' => ['Nessuna spesa da riaddebitare.', 'No charges to recharge.', 'Keine Spesen weiterzubelasten.', 'Aucun frais à refacturer.'],
            'portfolio.error.print_only_bills' => ['Il modulo si stampa solo per cambiali e pagherò.', 'Only bills and promissory notes have a printable form.', 'Nur Wechsel und Eigenwechsel haben ein druckbares Formular.', 'Seuls les effets de commerce et billets à ordre ont un formulaire imprimable.'],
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
