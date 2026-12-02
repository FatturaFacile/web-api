<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the debt and leasing module (Mod 147): net financial position (PFN) dashboard, loans and mortgages (IT / CH, SARON), leasing
 * (OIC 12 / IFRS 16 / FER 13), bank guarantees with facilities and alerts, reference rates, the Art. 96 TUIR widget and the Nota Integrativa,
 * plus the codes the API reports (enumerations, domain errors, legal violations and findings, guarantee alert types).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and financial acronyms (PFN, TEGM, SARON, EURIBOR, OIC 12, IFRS 16, FER 13, ROL, TUIR, TIR, TAEG, ISC) stay untranslated.
 */
final class DebtAndLeasingFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::common(),
            self::pfn(),
            self::loans(),
            self::simulator(),
            self::leasing(),
            self::guarantees(),
            self::rates(),
            self::enums(),
            self::notaColumns(),
            self::errors(),
            self::violations(),
            self::findings(),
            self::alerts(),
        );
    }

    /**
     * @param  array<string, array{0: string, 1: string, 2: string, 3: string}>  $entries
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function prefixed(string $prefix, array $entries): array
    {
        $result = [];

        foreach ($entries as $key => $tuple) {
            $result["{$prefix}.{$key}"] = $tuple;
        }

        return $result;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.DEBT_LEASING' => ['Debiti e leasing', 'Debt and leasing', 'Schulden und Leasing', 'Dettes et leasing'],
            'NAV.DEBT_LEASING_PFN' => ['Posizione finanziaria netta', 'Net financial position', 'Nettofinanzposition', 'Position financière nette'],
            'NAV.DEBT_LEASING_LOANS' => ['Finanziamenti e mutui', 'Loans and mortgages', 'Darlehen und Hypotheken', 'Prêts et hypothèques'],
            'NAV.DEBT_LEASING_LEASING' => ['Contratti di leasing', 'Leasing contracts', 'Leasingverträge', 'Contrats de leasing'],
            'NAV.DEBT_LEASING_GUARANTEES' => ['Garanzie bancarie', 'Bank guarantees', 'Bankgarantien', 'Garanties bancaires'],
            'NAV.DEBT_LEASING_RATES' => ['Tassi di riferimento', 'Reference rates', 'Referenzzinssätze', 'Taux de référence'],
            'PAGE_TITLE.DEBT_LEASING_PFN' => ['Posizione finanziaria netta (PFN)', 'Net financial position (PFN)', 'Nettofinanzposition (PFN)', 'Position financière nette (PFN)'],
            'PAGE_TITLE.DEBT_LEASING_LOANS' => ['Finanziamenti e mutui', 'Loans and mortgages', 'Darlehen und Hypotheken', 'Prêts et hypothèques'],
            'PAGE_TITLE.DEBT_LEASING_LEASING' => ['Contratti di leasing', 'Leasing contracts', 'Leasingverträge', 'Contrats de leasing'],
            'PAGE_TITLE.DEBT_LEASING_GUARANTEES' => ['Garanzie bancarie e castelletto', 'Bank guarantees and facilities', 'Bankgarantien und Kreditlimiten', 'Garanties bancaires et lignes de crédit'],
            'PAGE_TITLE.DEBT_LEASING_RATES' => ['Tassi di riferimento (SARON, EURIBOR, TEGM)', 'Reference rates (SARON, EURIBOR, TEGM)', 'Referenzzinssätze (SARON, EURIBOR, TEGM)', 'Taux de référence (SARON, EURIBOR, TEGM)'],
        ];
    }

    /**
     * Fields, actions, confirmations, messages, empty states and the schedule columns shared by the screens.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function common(): array
    {
        $fields = [
            'accountingMethod' => ['Metodo contabile', 'Accounting method', 'Buchungsmethode', 'Méthode comptable'],
            'actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'amortizationMethod' => ['Metodo di ammortamento', 'Amortization method', 'Amortisationsmethode', 'Méthode d’amortissement'],
            'amortizationMode' => ['Tipo di ammortamento', 'Amortization type', 'Amortisationsart', 'Type d’amortissement'],
            'amortizationMonths' => ['Mesi di ammortamento (2° rango)', 'Amortization months (2nd rank)', 'Amortisationsmonate (2. Rang)', 'Mois d’amortissement (2e rang)'],
            'amortizingAmount' => ['Importo da ammortizzare', 'Amount to amortize', 'Zu amortisierender Betrag', 'Montant à amortir'],
            'ancillaryFees' => ['Spese accessorie per rata', 'Ancillary fees per installment', 'Nebenkosten pro Rate', 'Frais accessoires par échéance'],
            'asOf' => ['Alla data del', 'As of', 'Stichtag', 'À la date du'],
            'assetAccount' => ['Conto del bene acquisito', 'Asset account', 'Konto des Leasingobjekts', 'Compte du bien'],
            'assetValue' => ['Valore del bene', 'Asset value', 'Wert des Leasingobjekts', 'Valeur du bien'],
            'autoRenewal' => ['Rinnovo automatico', 'Automatic renewal', 'Automatische Verlängerung', 'Renouvellement automatique'],
            'bank' => ['Banca', 'Bank', 'Bank', 'Banque'],
            'beneficiary' => ['Beneficiario', 'Beneficiary', 'Begünstigter', 'Bénéficiaire'],
            'borrowerRetirementDate' => ['Data di pensionamento del mutuatario', 'Borrower retirement date', 'Pensionierung des Kreditnehmers', 'Date de retraite de l’emprunteur'],
            'buyout' => ['Prezzo di riscatto finale', 'Final buyout amount', 'Restwert / Kaufoption', 'Valeur de rachat finale'],
            'capRate' => ['Tasso massimo (cap) %', 'Cap rate %', 'Maximalzins (Cap) %', 'Taux plafond (cap) %'],
            'ceiling' => ['Massimale', 'Ceiling', 'Limite', 'Plafond'],
            'code' => ['Codice', 'Code', 'Code', 'Code'],
            'commissionAccount' => ['Conto commissioni', 'Commission account', 'Konto Kommissionen', 'Compte des commissions'],
            'commissionFrequency' => ['Periodicità commissioni', 'Commission billing frequency', 'Abrechnung der Kommission', 'Périodicité des commissions'],
            'commissionRate' => ['Commissione annua %', 'Annual commission %', 'Jahreskommission %', 'Commission annuelle %'],
            'completionDate' => ['Fine lavori prevista', 'Expected project completion', 'Voraussichtliches Projektende', 'Fin de projet prévue'],
            'contractNumber' => ['Numero contratto', 'Contract number', 'Vertragsnummer', 'Numéro de contrat'],
            'currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'dayCount' => ['Base di calcolo dei giorni', 'Day count convention', 'Zinstagemethode', 'Convention de décompte des jours'],
            'description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'disbursementDate' => ['Data di erogazione', 'Disbursement date', 'Auszahlungsdatum', 'Date de versement'],
            'durationMonths' => ['Durata (mesi)', 'Duration (months)', 'Laufzeit (Monate)', 'Durée (mois)'],
            'endDate' => ['Data fine', 'End date', 'Enddatum', 'Date de fin'],
            'expiryDate' => ['Scadenza', 'Expiry date', 'Verfall', 'Échéance'],
            'facility' => ['Castelletto', 'Facility', 'Kreditlimite', 'Ligne de crédit'],
            'feesAccount' => ['Conto spese accessorie', 'Fees expense account', 'Konto Nebenkosten', 'Compte des frais'],
            'firstInstallmentDate' => ['Data prima rata', 'First installment date', 'Datum der ersten Rate', 'Date de la première échéance'],
            'fixedRate' => ['Tasso fisso %', 'Fixed rate %', 'Fester Zinssatz %', 'Taux fixe %'],
            'floorRate' => ['Tasso minimo (floor) %', 'Floor rate %', 'Mindestzins (Floor) %', 'Taux plancher (floor) %'],
            'frequency' => ['Periodicità rate', 'Installment frequency', 'Ratenrhythmus', 'Périodicité des échéances'],
            'guaranteeNumber' => ['Numero garanzia', 'Guarantee number', 'Garantienummer', 'Numéro de garantie'],
            'guaranteedAmount' => ['Importo garantito', 'Guaranteed amount', 'Garantierter Betrag', 'Montant garanti'],
            'installmentAmount' => ['Canone periodico', 'Periodic installment', 'Periodische Rate', 'Loyer périodique'],
            'installmentsCount' => ['Numero di canoni', 'Number of installments', 'Anzahl Raten', 'Nombre d’échéances'],
            'institution' => ['Istituto', 'Institution', 'Institut', 'Établissement'],
            'interestAccount' => ['Conto interessi passivi', 'Interest expense account', 'Konto Zinsaufwand', 'Compte des intérêts'],
            'interestType' => ['Tipo di tasso', 'Interest type', 'Zinsart', 'Type de taux'],
            'issueDate' => ['Data di emissione', 'Issue date', 'Ausstellungsdatum', 'Date d’émission'],
            'issuer' => ['Banca o assicurazione emittente', 'Issuing bank or insurer', 'Ausstellende Bank oder Versicherung', 'Banque ou assureur émetteur'],
            'leaseCostAccount' => ['Conto canoni di leasing', 'Lease cost account', 'Konto Leasingaufwand', 'Compte des loyers'],
            'ledgerAccount' => ['Conto del debito', 'Debt account', 'Konto der Schuld', 'Compte de la dette'],
            'lessor' => ['Società di leasing', 'Lessor', 'Leasinggeber', 'Bailleur'],
            'liabilityAccount' => ['Conto debito di leasing', 'Lease liability account', 'Konto Leasingverbindlichkeit', 'Compte de la dette de leasing'],
            'loanType' => ['Tipo di finanziamento', 'Loan type', 'Darlehensart', 'Type de prêt'],
            'maturityDate' => ['Scadenza finale', 'Maturity date', 'Fälligkeit', 'Échéance finale'],
            'maxicanone' => ['Maxicanone iniziale', 'Initial down payment (maxicanone)', 'Anfangszahlung (Maxicanone)', 'Premier loyer majoré (maxicanone)'],
            'minimumCommission' => ['Commissione minima', 'Minimum commission', 'Mindestkommission', 'Commission minimale'],
            'month' => ['Mese', 'Month', 'Monat', 'Mois'],
            'mortgageRank' => ['Rango ipotecario', 'Mortgage rank', 'Hypothekarischer Rang', 'Rang hypothécaire'],
            'notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'noticeDays' => ['Giorni di preavviso di disdetta', 'Notice period (days)', 'Kündigungsfrist (Tage)', 'Préavis de résiliation (jours)'],
            'outstanding' => ['Debito residuo', 'Outstanding debt', 'Offene Schuld', 'Dette restante'],
            'paymentBankAccount' => ['Conto bancario di addebito', 'Payment bank account', 'Belastetes Bankkonto', 'Compte bancaire de paiement'],
            'penaltyPercent' => ['Penale di estinzione %', 'Early settlement penalty %', 'Vorfälligkeitsentschädigung %', 'Pénalité de remboursement anticipé %'],
            'prepaidAccount' => ['Conto risconti attivi', 'Prepaid expense account', 'Konto aktive Rechnungsabgrenzung', 'Compte des charges constatées d’avance'],
            'principal' => ['Capitale erogato', 'Principal amount', 'Darlehensbetrag', 'Capital emprunté'],
            'purpose' => ['Finalità', 'Purpose', 'Zweck', 'Finalité'],
            'reportingCurrency' => ['Valuta di reporting', 'Reporting currency', 'Berichtswährung', 'Devise de présentation'],
            'residual' => ['Capitale residuo', 'Residual principal', 'Restkapital', 'Capital restant'],
            'saronLookbackDays' => ['Giorni di lookback SARON', 'SARON lookback days', 'SARON-Lookback (Tage)', 'Jours de lookback SARON'],
            'saronObservationShift' => ['Observation shift SARON', 'SARON observation shift', 'SARON-Observation-Shift', 'Observation shift SARON'],
            'search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'spreadBps' => ['Spread (punti base)', 'Spread (basis points)', 'Marge (Basispunkte)', 'Marge (points de base)'],
            'startDate' => ['Data di decorrenza', 'Start date', 'Beginn', 'Date de début'],
            'status' => ['Stato', 'Status', 'Status', 'Statut'],
            'upfrontCosts' => ['Costi iniziali', 'Upfront costs', 'Anfangskosten', 'Coûts initiaux'],
            'usefulLifeMonths' => ['Vita utile (mesi)', 'Useful life (months)', 'Nutzungsdauer (Monate)', 'Durée d’utilité (mois)'],
            'validFrom' => ['Valido dal', 'Valid from', 'Gültig ab', 'Valable dès'],
            'validUntil' => ['Valido fino al', 'Valid until', 'Gültig bis', 'Valable jusqu’au'],
        ];

        $actions = [
            'acknowledge' => ['Presa visione', 'Acknowledge', 'Zur Kenntnis nehmen', 'Prendre acte'],
            'activate' => ['Attiva', 'Activate', 'Aktivieren', 'Activer'],
            'addRow' => ['Aggiungi riga', 'Add row', 'Zeile hinzufügen', 'Ajouter une ligne'],
            'addYear' => ['Aggiungi anno', 'Add year', 'Jahr hinzufügen', 'Ajouter une année'],
            'back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'call' => ['Escussione', 'Call', 'Inanspruchnahme', 'Appel en garantie'],
            'cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'closeLease' => ['Chiudi contratto', 'Close contract', 'Vertrag schliessen', 'Clôturer le contrat'],
            'commissions' => ['Commissioni', 'Commissions', 'Kommissionen', 'Commissions'],
            'computeRol' => ['Calcola deducibilità', 'Compute deductibility', 'Abzugsfähigkeit berechnen', 'Calculer la déductibilité'],
            'confirmCall' => ['Conferma escussione', 'Confirm call', 'Inanspruchnahme bestätigen', 'Confirmer l’appel'],
            'confirmRelease' => ['Conferma svincolo', 'Confirm release', 'Freigabe bestätigen', 'Confirmer la mainlevée'],
            'confirmRenegotiation' => ['Conferma rinegoziazione', 'Confirm renegotiation', 'Neuverhandlung bestätigen', 'Confirmer la renégociation'],
            'confirmSettlement' => ['Conferma estinzione anticipata', 'Confirm early settlement', 'Vorzeitige Rückzahlung bestätigen', 'Confirmer le remboursement anticipé'],
            'delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'exportCsv' => ['Esporta CSV', 'Export CSV', 'CSV exportieren', 'Exporter en CSV'],
            'markPaid' => ['Segna come pagata', 'Mark as paid', 'Als bezahlt markieren', 'Marquer comme payée'],
            'newFacility' => ['Nuovo castelletto', 'New facility', 'Neue Kreditlimite', 'Nouvelle ligne de crédit'],
            'newGuarantee' => ['Nuova garanzia', 'New guarantee', 'Neue Garantie', 'Nouvelle garantie'],
            'newLease' => ['Nuovo contratto di leasing', 'New leasing contract', 'Neuer Leasingvertrag', 'Nouveau contrat de leasing'],
            'newLoan' => ['Nuovo finanziamento', 'New loan', 'Neues Darlehen', 'Nouveau prêt'],
            'next' => ['Avanti', 'Next', 'Weiter', 'Suivant'],
            'open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'openGuarantees' => ['Apri le garanzie bancarie', 'Open the bank guarantees', 'Bankgarantien öffnen', 'Ouvrir les garanties bancaires'],
            'postDeferral' => ['Contabilizza risconto', 'Post deferral', 'Abgrenzung buchen', 'Comptabiliser la charge constatée d’avance'],
            'postNext' => ['Contabilizza prossima rata', 'Post next installment', 'Nächste Rate buchen', 'Comptabiliser la prochaine échéance'],
            'postToLedger' => ['Registra in Prima Nota', 'Post to Prima Nota', 'In Primanota buchen', 'Comptabiliser en journal'],
            'recalculate' => ['Ricalcola piano', 'Recalculate plan', 'Plan neu berechnen', 'Recalculer le plan'],
            'refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'release' => ['Svincolo', 'Release', 'Freigabe', 'Mainlevée'],
            'remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'runCheck' => ['Esegui controllo ora', 'Run check now', 'Prüfung jetzt ausführen', 'Lancer le contrôle maintenant'],
            'save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'saveRates' => ['Salva tassi', 'Save rates', 'Zinssätze speichern', 'Enregistrer les taux'],
            'simulate' => ['Simula', 'Simulate', 'Simulieren', 'Simuler'],
        ];

        $confirms = [
            'closeLease' => ['Chiudere il contratto di leasing?', 'Close the leasing contract?', 'Leasingvertrag schliessen?', 'Clôturer le contrat de leasing ?'],
            'deleteLease' => ['Eliminare il contratto di leasing?', 'Delete the leasing contract?', 'Leasingvertrag löschen?', 'Supprimer le contrat de leasing ?'],
            'deleteLoan' => ['Eliminare la bozza di finanziamento?', 'Delete the draft loan?', 'Darlehensentwurf löschen?', 'Supprimer le brouillon de prêt ?'],
            'deleteRate' => ['Eliminare questo tasso?', 'Delete this rate?', 'Diesen Zinssatz löschen?', 'Supprimer ce taux ?'],
            'renegotiate' => ['Rinegoziare il finanziamento con questi termini? Le rate future vengono ricalcolate.', 'Renegotiate the loan on these terms? The future installments are recalculated.', 'Darlehen zu diesen Bedingungen neu verhandeln? Die künftigen Raten werden neu berechnet.', 'Renégocier le prêt à ces conditions ? Les échéances futures sont recalculées.'],
            'settle' => ['Estinguere il finanziamento in anticipo? L’operazione non è annullabile.', 'Settle the loan early? This cannot be undone.', 'Darlehen vorzeitig zurückzahlen? Dies kann nicht rückgängig gemacht werden.', 'Rembourser le prêt par anticipation ? Cette opération est irréversible.'],
        ];

        $empty = [
            'debt' => ['Nessun debito finanziario alla data scelta.', 'No financial debt at the chosen date.', 'Keine Finanzschulden am gewählten Datum.', 'Aucune dette financière à la date choisie.'],
            'facilities' => ['Nessun castelletto definito.', 'No facility defined.', 'Keine Kreditlimite erfasst.', 'Aucune ligne de crédit définie.'],
            'guarantees' => ['Nessuna garanzia registrata.', 'No guarantee registered.', 'Keine Garantie erfasst.', 'Aucune garantie enregistrée.'],
            'leases' => ['Nessun contratto di leasing.', 'No leasing contract.', 'Kein Leasingvertrag.', 'Aucun contrat de leasing.'],
            'loans' => ['Nessun finanziamento registrato.', 'No loan registered.', 'Kein Darlehen erfasst.', 'Aucun prêt enregistré.'],
            'maxicanone' => ['Nessun piano di risconto disponibile.', 'No deferral plan available.', 'Kein Abgrenzungsplan verfügbar.', 'Aucun plan de report disponible.'],
            'nota' => ['Nessun contratto OIC 12 da riconciliare.', 'No OIC 12 contract to reconcile.', 'Kein OIC-12-Vertrag abzustimmen.', 'Aucun contrat OIC 12 à rapprocher.'],
            'rates' => ['Nessun tasso registrato.', 'No rate recorded.', 'Kein Zinssatz erfasst.', 'Aucun taux enregistré.'],
            'schedule' => ['Il piano di ammortamento non è ancora stato generato.', 'The amortization plan has not been generated yet.', 'Der Amortisationsplan wurde noch nicht erstellt.', 'Le plan d’amortissement n’a pas encore été généré.'],
        ];

        $messages = [
            'alertAcknowledged' => ['Avviso preso in carico.', 'Alert acknowledged.', 'Warnung zur Kenntnis genommen.', 'Alerte prise en compte.'],
            'commissionPosted' => ['Commissione registrata in Prima Nota.', 'Commission posted to the general ledger.', 'Kommission in der Primanota gebucht.', 'Commission comptabilisée en journal.'],
            'deferralPosted' => ['Risconto del maxicanone registrato.', 'Maxicanone deferral posted.', 'Abgrenzung der Maxicanone gebucht.', 'Report du maxicanone comptabilisé.'],
            'facilitySaved' => ['Castelletto salvato.', 'Facility saved.', 'Kreditlimite gespeichert.', 'Ligne de crédit enregistrée.'],
            'guaranteeCalled' => ['Garanzia escussa.', 'Guarantee called.', 'Garantie in Anspruch genommen.', 'Garantie appelée.'],
            'guaranteeReleased' => ['Garanzia svincolata: l’originale è stato restituito e le commissioni si fermano.', 'Guarantee released: the original deed was returned and the commissions stop.', 'Garantie freigegeben: das Original wurde zurückgegeben, die Kommissionen enden.', 'Garantie libérée : l’original a été restitué et les commissions cessent.'],
            'guaranteeSaved' => ['Garanzia salvata.', 'Guarantee saved.', 'Garantie gespeichert.', 'Garantie enregistrée.'],
            'guaranteesChecked' => ['Controllo delle garanzie completato.', 'Guarantee check completed.', 'Garantieprüfung abgeschlossen.', 'Contrôle des garanties terminé.'],
            'installmentPaid' => ['Rata segnata come pagata.', 'Installment marked as paid.', 'Rate als bezahlt markiert.', 'Échéance marquée comme payée.'],
            'installmentPosted' => ['Rata registrata in Prima Nota.', 'Installment posted to the general ledger.', 'Rate in der Primanota gebucht.', 'Échéance comptabilisée en journal.'],
            'leaseClosed' => ['Contratto di leasing chiuso.', 'Leasing contract closed.', 'Leasingvertrag geschlossen.', 'Contrat de leasing clôturé.'],
            'leaseDeleted' => ['Contratto di leasing eliminato.', 'Leasing contract deleted.', 'Leasingvertrag gelöscht.', 'Contrat de leasing supprimé.'],
            'leaseSaved' => ['Contratto di leasing salvato.', 'Leasing contract saved.', 'Leasingvertrag gespeichert.', 'Contrat de leasing enregistré.'],
            'loanActivated' => ['Finanziamento attivato.', 'Loan activated.', 'Darlehen aktiviert.', 'Prêt activé.'],
            'loanDeleted' => ['Finanziamento eliminato.', 'Loan deleted.', 'Darlehen gelöscht.', 'Prêt supprimé.'],
            'loanRenegotiated' => ['Finanziamento rinegoziato: piano ricalcolato.', 'Loan renegotiated: plan recalculated.', 'Darlehen neu verhandelt: Plan neu berechnet.', 'Prêt renégocié : plan recalculé.'],
            'loanSaved' => ['Finanziamento salvato e piano di ammortamento generato.', 'Loan saved and amortization plan generated.', 'Darlehen gespeichert und Amortisationsplan erstellt.', 'Prêt enregistré et plan d’amortissement généré.'],
            'loanSettled' => ['Finanziamento estinto in anticipo.', 'Loan settled early.', 'Darlehen vorzeitig zurückgezahlt.', 'Prêt remboursé par anticipation.'],
            'rateDeleted' => ['Tasso eliminato.', 'Rate deleted.', 'Zinssatz gelöscht.', 'Taux supprimé.'],
            'scheduleGenerated' => ['Piano di ammortamento ricalcolato.', 'Amortization plan recalculated.', 'Amortisationsplan neu berechnet.', 'Plan d’amortissement recalculé.'],
        ];

        $schedule = [
            'days' => ['Giorni', 'Days', 'Tage', 'Jours'],
            'dueDate' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'interest' => ['Quota interessi', 'Interest share', 'Zinsanteil', 'Part d’intérêts'],
            'number' => ['N. rata', 'Installment no.', 'Rate Nr.', 'N° d’échéance'],
            'principal' => ['Quota capitale', 'Principal share', 'Kapitalanteil', 'Part de capital'],
            'rate' => ['Tasso applicato', 'Applied rate', 'Angewandter Zinssatz', 'Taux appliqué'],
            'recalculated' => ['Ricalcolata', 'Recalculated', 'Neu berechnet', 'Recalculée'],
            'residual' => ['Debito residuo', 'Residual debt', 'Restschuld', 'Dette résiduelle'],
            'total' => ['Rata totale', 'Total installment', 'Gesamtrate', 'Échéance totale'],
        ];

        $wizard = [
            'stepContract' => ['Contratto e banca', 'Contract and bank', 'Vertrag und Bank', 'Contrat et banque'],
            'stepTerms' => ['Condizioni finanziarie', 'Financial terms', 'Finanzielle Bedingungen', 'Conditions financières'],
            'stepCosts' => ['Costi e conti', 'Costs and accounts', 'Kosten und Konten', 'Coûts et comptes'],
            'stepReview' => ['Riepilogo', 'Review', 'Zusammenfassung', 'Récapitulatif'],
        ];

        return array_merge(
            self::prefixed('debtLeasing.field', $fields),
            self::prefixed('debtLeasing.action', $actions),
            self::prefixed('debtLeasing.confirm', $confirms),
            self::prefixed('debtLeasing.empty', $empty),
            self::prefixed('debtLeasing.message', $messages),
            self::prefixed('debtLeasing.schedule', $schedule),
            self::prefixed('debtLeasing.wizard', $wizard),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function pfn(): array
    {
        return self::prefixed('debtLeasing.pfn', [
            'subtitle' => ['Debito finanziario lordo, liquidità, costo medio ponderato del debito e scalette di scadenza. Il leasing OIC 12 è fuori bilancio.', 'Gross financial debt, cash, weighted average cost of debt and maturity ladder. OIC 12 leases are off balance sheet.', 'Brutto-Finanzschulden, flüssige Mittel, gewichteter Durchschnittszins und Fälligkeitsleiter. OIC-12-Leasing ist ausserbilanziell.', 'Dette financière brute, trésorerie, coût moyen pondéré de la dette et échéancier. Le leasing OIC 12 est hors bilan.'],
            'grossDebt' => ['Debito finanziario lordo', 'Gross financial debt', 'Brutto-Finanzschulden', 'Dette financière brute'],
            'shortTerm' => ['Breve termine (< 12 mesi)', 'Short term (< 12 months)', 'Kurzfristig (< 12 Monate)', 'Court terme (< 12 mois)'],
            'longTerm' => ['Lungo termine (> 12 mesi)', 'Long term (> 12 months)', 'Langfristig (> 12 Monate)', 'Long terme (> 12 mois)'],
            'leaseLiabilities' => ['Inclusi debiti di leasing: {amount}', 'Includes lease liabilities: {amount}', 'Inklusive Leasingverbindlichkeiten: {amount}', 'Dont dettes de leasing : {amount}'],
            'leaseLiabilitiesShort' => ['Debiti di leasing', 'Lease liabilities', 'Leasingverbindlichkeiten', 'Dettes de leasing'],
            'cash' => ['Cassa e disponibilità liquide', 'Cash and equivalents', 'Flüssige Mittel', 'Trésorerie et équivalents'],
            'netPosition' => ['Posizione finanziaria netta (PFN)', 'Net financial position (PFN)', 'Nettofinanzposition (PFN)', 'Position financière nette (PFN)'],
            'costOfDebt' => ['Costo medio ponderato del debito', 'Weighted average cost of debt', 'Gewichteter Durchschnittszins der Schulden', 'Coût moyen pondéré de la dette'],
            'fixedFloating' => ['Fisso / variabile', 'Fixed / floating', 'Fest / variabel', 'Fixe / variable'],
            'fixedFloatingHint' => ['Quota di debito a tasso fisso e a tasso variabile', 'Share of fixed-rate and floating-rate debt', 'Anteil festverzinslicher und variabler Schulden', 'Part de dette à taux fixe et à taux variable'],
            'guarantees' => ['Garanzie fuori bilancio', 'Off-balance-sheet guarantees', 'Ausserbilanzielle Garantien', 'Garanties hors bilan'],
            'leaseCommitments' => ['Impegni di leasing OIC 12', 'OIC 12 lease commitments', 'Leasingverpflichtungen OIC 12', 'Engagements de leasing OIC 12'],
            'leaseCommitmentsHint' => ['Canoni futuri, non iscritti a debito', 'Future installments, not booked as debt', 'Künftige Raten, nicht als Schuld gebucht', 'Échéances futures, non comptabilisées en dette'],
            'ladder' => ['Scaletta delle scadenze del debito', 'Debt maturity ladder', 'Fälligkeitsleiter der Schulden', 'Échéancier de la dette'],
            'composition' => ['Composizione del debito', 'Debt composition', 'Zusammensetzung der Schulden', 'Composition de la dette'],
            'byCurrency' => ['Per valuta', 'By currency', 'Nach Währung', 'Par devise'],
            'byInstitution' => ['Per istituto', 'By institution', 'Nach Institut', 'Par établissement'],
            'rate' => ['Cambio', 'Exchange rate', 'Wechselkurs', 'Taux de change'],
            'unconverted' => ['Nessun cambio disponibile per {currencies}: gli importi in queste valute non sono inclusi nei totali in {currency}.', 'No exchange rate available for {currencies}: amounts in these currencies are left out of the totals in {currency}.', 'Kein Wechselkurs für {currencies}: Beträge in diesen Währungen fehlen in den Summen in {currency}.', 'Aucun taux de change pour {currencies} : les montants dans ces devises sont exclus des totaux en {currency}.'],
            'guaranteeAlerts' => ['{count} avvisi aperti sulle garanzie bancarie', '{count} open bank guarantee alerts', '{count} offene Warnungen zu Bankgarantien', '{count} alertes ouvertes sur les garanties bancaires'],
        ]) + [
            'debtLeasing.enum.composition.loans' => ['Finanziamenti', 'Loans', 'Darlehen', 'Prêts'],
            'debtLeasing.enum.composition.mortgages' => ['Mutui', 'Mortgages', 'Hypotheken', 'Hypothèques'],
            'debtLeasing.enum.composition.leasing' => ['Leasing', 'Leasing', 'Leasing', 'Leasing'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function loans(): array
    {
        return array_merge(
            self::prefixed('debtLeasing.loan', [
                'subtitle' => ['Finanziamenti chirografari, mutui italiani e ipoteche svizzere (SARON): piano di ammortamento, contabilizzazione e conformità.', 'Italian loans and mortgages and Swiss mortgages (SARON): amortization plan, posting and compliance.', 'Italienische Darlehen und Hypotheken sowie Schweizer Hypotheken (SARON): Amortisationsplan, Buchung und Compliance.', 'Prêts et hypothèques italiens et hypothèques suisses (SARON) : plan d’amortissement, comptabilisation et conformité.'],
                'createTitle' => ['Nuovo finanziamento o mutuo', 'New loan or mortgage', 'Neues Darlehen oder neue Hypothek', 'Nouveau prêt ou nouvelle hypothèque'],
                'editTitle' => ['Modifica finanziamento', 'Edit loan', 'Darlehen bearbeiten', 'Modifier le prêt'],
                'detailTitle' => ['Dettaglio del finanziamento', 'Loan detail', 'Darlehensdetail', 'Détail du prêt'],
                'schedule' => ['Piano di ammortamento', 'Amortization schedule', 'Amortisationsplan', 'Plan d’amortissement'],
                'taegIsc' => ['TAEG / ISC', 'TAEG / ISC', 'TAEG / ISC', 'TAEG / ISC'],
                'usuryShort' => ['Usura', 'Usury', 'Wucher', 'Usure'],
                'violationsFound' => ['Il finanziamento viola le regole della sua giurisdizione', 'The loan breaks the rules of its jurisdiction', 'Das Darlehen verletzt die Regeln seiner Jurisdiktion', 'Le prêt enfreint les règles de sa juridiction'],
            ]),
            self::prefixed('debtLeasing.rol', [
                'title' => ['Deducibilità degli interessi passivi (art. 96 TUIR)', 'Interest deductibility (Art. 96 TUIR)', 'Abzugsfähigkeit der Zinsaufwendungen (Art. 96 TUIR)', 'Déductibilité des intérêts (art. 96 TUIR)'],
                'hint' => ['Gli interessi passivi sono deducibili fino agli interessi attivi più il 30% del ROL; l’eccedenza si riporta in avanti. Senza interessi indicati si usano quelli dei piani.', 'Interest expense is deductible up to interest income plus 30% of the ROL; the excess is carried forward. Without an interest amount, the schedules are used.', 'Zinsaufwand ist bis zum Zinsertrag plus 30% des ROL abzugsfähig; der Überschuss wird vorgetragen. Ohne Angabe gelten die Zinsen der Pläne.', 'Les intérêts sont déductibles jusqu’aux produits financiers plus 30% du ROL ; l’excédent est reporté. Sans montant, les intérêts des plans sont utilisés.'],
                'fiscalYear' => ['Esercizio', 'Fiscal year', 'Geschäftsjahr', 'Exercice'],
                'rol' => ['ROL', 'ROL', 'ROL', 'ROL'],
                'interestExpense' => ['Interessi passivi (opzionale)', 'Interest expense (optional)', 'Zinsaufwand (optional)', 'Intérêts (facultatif)'],
                'openingExcess' => ['Interessi eccedenti iniziali', 'Opening excess interest', 'Anfänglicher Zinsüberschuss', 'Intérêts excédentaires initiaux'],
                'capacity' => ['Capienza (30% ROL)', 'Capacity (30% of ROL)', 'Kapazität (30% ROL)', 'Capacité (30% du ROL)'],
                'deductible' => ['Interessi deducibili', 'Deductible interest', 'Abzugsfähige Zinsen', 'Intérêts déductibles'],
                'carriedForward' => ['Eccedenza riportata', 'Carried forward', 'Vorgetragener Überschuss', 'Excédent reporté'],
            ]),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function simulator(): array
    {
        return self::prefixed('debtLeasing.simulator', [
            'title' => ['Simulatore: aggiornamento tasso, estinzione e rinegoziazione', 'Simulator: rate update, early settlement and renegotiation', 'Simulator: Zinsanpassung, vorzeitige Rückzahlung und Neuverhandlung', 'Simulateur : mise à jour du taux, remboursement anticipé et renégociation'],
            'hint' => ['Nulla viene scritto finché non confermi.', 'Nothing is written until you confirm.', 'Es wird nichts gespeichert, bevor Sie bestätigen.', 'Rien n’est enregistré tant que vous ne confirmez pas.'],
            'targetDate' => ['Data di riferimento', 'Target date', 'Stichtag', 'Date de référence'],
            'rateShiftBps' => ['Variazione del tasso (punti base)', 'Rate shift (basis points)', 'Zinsverschiebung (Basispunkte)', 'Variation du taux (points de base)'],
            'newRate' => ['Nuovo tasso %', 'New rate %', 'Neuer Zinssatz %', 'Nouveau taux %'],
            'remainingInstallments' => ['Rate residue (nuova durata)', 'Remaining installments (new term)', 'Verbleibende Raten (neue Laufzeit)', 'Échéances restantes (nouvelle durée)'],
            'renegotiationCost' => ['Costo di rinegoziazione', 'Renegotiation cost', 'Kosten der Neuverhandlung', 'Coût de la renégociation'],
            'earlyPayoff' => ['Estinzione anticipata', 'Early payoff', 'Vorzeitige Rückzahlung', 'Remboursement anticipé'],
            'residual' => ['Capitale residuo', 'Residual principal', 'Restkapital', 'Capital restant'],
            'accruedInterest' => ['Interessi maturati', 'Accrued interest', 'Aufgelaufene Zinsen', 'Intérêts courus'],
            'penalty' => ['Penale ({percent}%)', 'Penalty ({percent}%)', 'Entschädigung ({percent}%)', 'Pénalité ({percent}%)'],
            'totalPayoff' => ['Totale da pagare', 'Total payoff', 'Gesamtbetrag', 'Total à payer'],
            'interestAvoided' => ['Interessi futuri evitati', 'Future interest avoided', 'Vermiedene künftige Zinsen', 'Intérêts futurs évités'],
            'comparison' => ['Confronto: tasso {from}% → {to}%', 'Comparison: rate {from}% → {to}%', 'Vergleich: Zinssatz {from}% → {to}%', 'Comparaison : taux {from}% → {to}%'],
            'current' => ['Attuale', 'Current', 'Aktuell', 'Actuel'],
            'renegotiated' => ['Rinegoziato', 'Renegotiated', 'Neu verhandelt', 'Renégocié'],
            'nextInstallment' => ['Prossima rata', 'Next installment', 'Nächste Rate', 'Prochaine échéance'],
            'totalInterest' => ['Interessi totali residui', 'Total remaining interest', 'Verbleibende Zinsen gesamt', 'Intérêts restants totaux'],
            'totalPaid' => ['Totale da pagare (costi inclusi)', 'Total to pay (costs included)', 'Gesamtzahlung (inkl. Kosten)', 'Total à payer (coûts inclus)'],
            'installments' => ['Numero di rate', 'Number of installments', 'Anzahl Raten', 'Nombre d’échéances'],
            'breakEven' => ['Il costo di rinegoziazione si recupera in {count} rate.', 'The renegotiation cost is recovered in {count} installments.', 'Die Kosten der Neuverhandlung sind nach {count} Raten amortisiert.', 'Le coût de la renégociation est amorti en {count} échéances.'],
            'noBreakEven' => ['La rinegoziazione non riduce la rata: nessun punto di pareggio.', 'The renegotiation does not lower the installment: no break-even.', 'Die Neuverhandlung senkt die Rate nicht: kein Break-even.', 'La renégociation ne réduit pas l’échéance : pas de seuil de rentabilité.'],
        ]);
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function leasing(): array
    {
        return array_merge(
            self::prefixed('debtLeasing.leasing', [
                'subtitle' => ['Leasing OIC 12 (metodo patrimoniale), IFRS 16 e FER 13: piano, maxicanone, tasso implicito e Nota Integrativa.', 'OIC 12 (patrimonial method), IFRS 16 and FER 13 leases: schedule, maxicanone, implicit rate and Nota Integrativa.', 'Leasing nach OIC 12 (patrimoniale Methode), IFRS 16 und FER 13: Plan, Maxicanone, impliziter Zins und Nota Integrativa.', 'Leasing OIC 12 (méthode patrimoniale), IFRS 16 et FER 13 : plan, maxicanone, taux implicite et Nota Integrativa.'],
                'createTitle' => ['Nuovo contratto di leasing', 'New leasing contract', 'Neuer Leasingvertrag', 'Nouveau contrat de leasing'],
                'editTitle' => ['Modifica contratto di leasing', 'Edit leasing contract', 'Leasingvertrag bearbeiten', 'Modifier le contrat de leasing'],
                'detailTitle' => ['Dettaglio del contratto di leasing', 'Leasing contract detail', 'Leasingvertrag im Detail', 'Détail du contrat de leasing'],
                'implicitRate' => ['Tasso implicito (TIR)', 'Implicit rate (TIR)', 'Impliziter Zinssatz (TIR)', 'Taux implicite (TIR)'],
                'implicitRateShort' => ['TIR', 'TIR', 'TIR', 'TIR'],
                'tabContracts' => ['Contratti', 'Contracts', 'Verträge', 'Contrats'],
                'tabNota' => ['Nota Integrativa', 'Nota Integrativa', 'Nota Integrativa', 'Nota Integrativa'],
                'tabSchedule' => ['Piano dei canoni', 'Installment schedule', 'Ratenplan', 'Plan des loyers'],
                'tabMaxicanone' => ['Risconto del maxicanone', 'Maxicanone deferral', 'Abgrenzung der Maxicanone', 'Report du maxicanone'],
                'closeAs' => ['Chiudi come', 'Close as', 'Schliessen als', 'Clôturer comme'],
                'maxicanoneSummary' => ['Maxicanone {amount} ripartito su {days} giorni di contratto (risconto attivo, OIC 12).', 'Maxicanone {amount} spread over {days} contract days (prepaid expense, OIC 12).', 'Maxicanone {amount} verteilt auf {days} Vertragstage (aktive Rechnungsabgrenzung, OIC 12).', 'Maxicanone {amount} réparti sur {days} jours de contrat (charge constatée d’avance, OIC 12).'],
                'competence' => ['Competenza dell’esercizio', 'Competence of the year', 'Anteil des Jahres', 'Part de l’exercice'],
                'cumulative' => ['Competenza cumulata', 'Cumulative competence', 'Kumulierter Anteil', 'Part cumulée'],
                'deferredAsset' => ['Risconto attivo a fine anno', 'Deferred asset at year end', 'Aktive Abgrenzung am Jahresende', 'Charge constatée d’avance en fin d’année'],
                'deferralPosted' => ['Contabilizzato', 'Posted', 'Gebucht', 'Comptabilisé'],
                'deferralOpen' => ['Da contabilizzare', 'To post', 'Zu buchen', 'À comptabiliser'],
            ]),
            self::prefixed('debtLeasing.nota', [
                'hint' => ['Art. 2427 n. 22 c.c.: per i leasing con metodo patrimoniale, gli effetti che si avrebbero col metodo finanziario.', 'Art. 2427 no. 22 Civil Code: for leases booked with the patrimonial method, the effects the financial method would have had.', 'Art. 2427 Nr. 22 ZGB (Italien): für Leasingverträge nach der patrimonialen Methode die Auswirkungen der finanziellen Methode.', 'Art. 2427 n° 22 du Code civil : pour les leasings en méthode patrimoniale, les effets qu’aurait eus la méthode financière.'],
                'fiscalYear' => ['Esercizio', 'Fiscal year', 'Geschäftsjahr', 'Exercice'],
                'taxRate' => ['Aliquota fiscale %', 'Tax rate %', 'Steuersatz %', 'Taux d’impôt %'],
                'totals' => ['Totale', 'Total', 'Total', 'Total'],
            ]),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function notaColumns(): array
    {
        return self::prefixed('debtLeasing.nota.col', [
            'implicit_asset_value' => ['Valore del bene (met. finanziario)', 'Asset value (financial method)', 'Wert des Objekts (finanzielle Methode)', 'Valeur du bien (méthode financière)'],
            'depreciation_of_year' => ['Ammortamento dell’esercizio', 'Depreciation of the year', 'Abschreibung des Jahres', 'Amortissement de l’exercice'],
            'cumulative_depreciation' => ['Fondo ammortamento', 'Accumulated depreciation', 'Kumulierte Abschreibung', 'Amortissements cumulés'],
            'net_book_value' => ['Valore netto contabile', 'Net book value', 'Nettobuchwert', 'Valeur nette comptable'],
            'implicit_liability' => ['Debito implicito', 'Implicit liability', 'Implizite Verbindlichkeit', 'Dette implicite'],
            'financial_charges' => ['Oneri finanziari', 'Financial charges', 'Finanzaufwand', 'Charges financières'],
            'installments_paid' => ['Canoni pagati', 'Installments paid', 'Bezahlte Raten', 'Loyers payés'],
            'maxicanone_competence' => ['Maxicanone di competenza', 'Maxicanone competence', 'Maxicanone des Jahres', 'Maxicanone de l’exercice'],
            'deferred_maxicanone' => ['Maxicanone riscontato', 'Deferred maxicanone', 'Abgegrenzte Maxicanone', 'Maxicanone reporté'],
            'patrimonial_cost' => ['Costo (met. patrimoniale)', 'Cost (patrimonial method)', 'Aufwand (patrimoniale Methode)', 'Charge (méthode patrimoniale)'],
            'financial_method_cost' => ['Costo (met. finanziario)', 'Cost (financial method)', 'Aufwand (finanzielle Methode)', 'Charge (méthode financière)'],
            'pre_tax_result_delta' => ['Effetto sul risultato ante imposte', 'Effect on pre-tax result', 'Effekt auf das Ergebnis vor Steuern', 'Effet sur le résultat avant impôt'],
            'cumulative_result_delta' => ['Effetto cumulato sul risultato', 'Cumulative result effect', 'Kumulierter Ergebniseffekt', 'Effet cumulé sur le résultat'],
            'equity_effect_gross' => ['Effetto sul patrimonio netto (lordo)', 'Equity effect (gross)', 'Eigenkapitaleffekt (brutto)', 'Effet sur les capitaux propres (brut)'],
            'tax_effect' => ['Effetto fiscale', 'Tax effect', 'Steuereffekt', 'Effet fiscal'],
            'equity_effect_net' => ['Effetto sul patrimonio netto (netto)', 'Equity effect (net)', 'Eigenkapitaleffekt (netto)', 'Effet sur les capitaux propres (net)'],
        ]);
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function guarantees(): array
    {
        return array_merge(
            self::prefixed('debtLeasing.guarantee', [
                'subtitle' => ['Registro delle garanzie, castelletto, commissioni, svincolo e avvisi di scadenza.', 'Guarantee register, facilities, commissions, release and expiry alerts.', 'Garantieregister, Kreditlimiten, Kommissionen, Freigabe und Verfallswarnungen.', 'Registre des garanties, lignes de crédit, commissions, mainlevée et alertes d’échéance.'],
                'createTitle' => ['Nuova garanzia bancaria', 'New bank guarantee', 'Neue Bankgarantie', 'Nouvelle garantie bancaire'],
                'editTitle' => ['Modifica garanzia', 'Edit guarantee', 'Garantie bearbeiten', 'Modifier la garantie'],
                'alerts' => ['Avvisi sulle garanzie', 'Guarantee alerts', 'Garantiewarnungen', 'Alertes sur les garanties'],
                'noAlerts' => ['Nessun avviso aperto.', 'No open alerts.', 'Keine offenen Warnungen.', 'Aucune alerte ouverte.'],
                'checkResult' => ['Controllate {guarantees} garanzie e {facilities} castelletti: {alerts} nuovi avvisi.', 'Checked {guarantees} guarantees and {facilities} facilities: {alerts} new alerts.', '{guarantees} Garantien und {facilities} Kreditlimiten geprüft: {alerts} neue Warnungen.', '{guarantees} garanties et {facilities} lignes contrôlées : {alerts} nouvelles alertes.'],
                'facilities' => ['Castelletto', 'Facilities', 'Kreditlimiten', 'Lignes de crédit'],
                'utilization' => ['Utilizzo del castelletto', 'Facility utilization', 'Auslastung der Kreditlimite', 'Utilisation de la ligne de crédit'],
                'utilizationLine' => ['{used} su {ceiling}, disponibile {available}', '{used} of {ceiling}, available {available}', '{used} von {ceiling}, verfügbar {available}', '{used} sur {ceiling}, disponible {available}'],
                'register' => ['Registro garanzie', 'Guarantee register', 'Garantieregister', 'Registre des garanties'],
                'renewalNotice' => ['Disdetta entro il {date}', 'Notice by {date}', 'Kündigung bis {date}', 'Préavis avant le {date}'],
                'forecast' => ['Previsione commissioni per mese', 'Commission forecast by month', 'Kommissionsprognose pro Monat', 'Prévision des commissions par mois'],
                'forecastTotal' => ['Totale previsto', 'Forecast total', 'Prognose gesamt', 'Total prévu'],
                'commission' => ['Commissione', 'Commission', 'Kommission', 'Commission'],
                'commissionSchedule' => ['Piano delle commissioni', 'Commission schedule', 'Kommissionsplan', 'Plan des commissions'],
                'commissionPosted' => ['Contabilizzata', 'Posted', 'Gebucht', 'Comptabilisée'],
                'commissionOpen' => ['Da contabilizzare', 'To post', 'Zu buchen', 'À comptabiliser'],
                'period' => ['Periodo', 'Period', 'Periode', 'Période'],
            ]),
            self::prefixed('debtLeasing.facility', [
                'createTitle' => ['Nuovo castelletto', 'New facility', 'Neue Kreditlimite', 'Nouvelle ligne de crédit'],
                'editTitle' => ['Modifica castelletto', 'Edit facility', 'Kreditlimite bearbeiten', 'Modifier la ligne de crédit'],
            ]),
            self::prefixed('debtLeasing.release', [
                'titleRelease' => ['Svincolo e restituzione della garanzia', 'Guarantee release and return', 'Freigabe und Rückgabe der Garantie', 'Mainlevée et restitution de la garantie'],
                'titleCall' => ['Escussione della garanzia', 'Guarantee call', 'Inanspruchnahme der Garantie', 'Appel en garantie'],
                'hintRelease' => ['Conferma che l’originale è stato restituito alla banca: le commissioni si fermano.', 'Confirm that the original deed was returned to the bank: the commissions stop.', 'Bestätigen Sie, dass das Original an die Bank zurückging: die Kommissionen enden.', 'Confirmez que l’original a été restitué à la banque : les commissions cessent.'],
                'hintCall' => ['Il beneficiario ha escusso la garanzia, in tutto o in parte.', 'The beneficiary called the guarantee, in full or in part.', 'Der Begünstigte hat die Garantie ganz oder teilweise in Anspruch genommen.', 'Le bénéficiaire a appelé la garantie, en totalité ou en partie.'],
                'returnDate' => ['Data di restituzione', 'Return date', 'Rückgabedatum', 'Date de restitution'],
                'callDate' => ['Data di escussione', 'Call date', 'Datum der Inanspruchnahme', 'Date de l’appel'],
                'calledAmount' => ['Importo escusso', 'Called amount', 'In Anspruch genommener Betrag', 'Montant appelé'],
                'renewalDeadline' => ['Termine di disdetta del rinnovo: {date}', 'Renewal notice deadline: {date}', 'Kündigungsfrist der Verlängerung: {date}', 'Date limite de préavis de renouvellement : {date}'],
            ]),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function rates(): array
    {
        return self::prefixed('debtLeasing.rates', [
            'subtitle' => ['Rilevazioni di SARON, EURIBOR 3M / 6M e TEGM. Salvare i tassi ricalcola le rate future dei finanziamenti a tasso variabile.', 'SARON, EURIBOR 3M / 6M and TEGM fixings. Saving the rates recalculates the future installments of floating-rate loans.', 'Fixings von SARON, EURIBOR 3M / 6M und TEGM. Das Speichern berechnet die künftigen Raten variabel verzinster Darlehen neu.', 'Fixings du SARON, de l’EURIBOR 3M / 6M et du TEGM. L’enregistrement recalcule les échéances futures des prêts à taux variable.'],
            'bulkTitle' => ['Inserimento massivo dei tassi', 'Bulk rate entry', 'Sammelerfassung der Zinssätze', 'Saisie groupée des taux'],
            'benchmark' => ['Indice', 'Benchmark', 'Referenzzins', 'Indice'],
            'category' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'fixingDate' => ['Data di rilevazione', 'Fixing date', 'Fixing-Datum', 'Date de fixing'],
            'ratePercent' => ['Tasso %', 'Rate %', 'Zinssatz %', 'Taux %'],
            'source' => ['Fonte', 'Source', 'Quelle', 'Source'],
            'from' => ['Dal', 'From', 'Von', 'Du'],
            'to' => ['Al', 'To', 'Bis', 'Au'],
            'saved' => ['{saved} tassi salvati, {loans} finanziamenti ricalcolati.', '{saved} rates saved, {loans} loans recalculated.', '{saved} Zinssätze gespeichert, {loans} Darlehen neu berechnet.', '{saved} taux enregistrés, {loans} prêts recalculés.'],
        ]);
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enums(): array
    {
        return array_merge(
            self::prefixed('debtLeasing.enum.loanType', [
                'chirographic_loan' => ['Finanziamento chirografario', 'Unsecured loan', 'Ungesichertes Darlehen', 'Prêt chirographaire'],
                'mortgage_it' => ['Mutuo ipotecario (IT)', 'Mortgage (IT)', 'Hypothek (IT)', 'Hypothèque (IT)'],
                'swiss_fixed_rate_mortgage' => ['Ipoteca svizzera a tasso fisso', 'Swiss fixed-rate mortgage', 'Schweizer Festhypothek', 'Hypothèque suisse à taux fixe'],
                'swiss_saron_mortgage' => ['Ipoteca svizzera SARON', 'Swiss SARON mortgage', 'Schweizer SARON-Hypothek', 'Hypothèque suisse SARON'],
            ]),
            self::prefixed('debtLeasing.enum.mortgageRank', [
                'none' => ['Nessuno', 'None', 'Keiner', 'Aucun'],
                'first_rank' => ['1° rango', '1st rank', '1. Rang', '1er rang'],
                'second_rank' => ['2° rango', '2nd rank', '2. Rang', '2e rang'],
            ]),
            self::prefixed('debtLeasing.enum.interestType', [
                'fixed' => ['Tasso fisso', 'Fixed rate', 'Fester Zinssatz', 'Taux fixe'],
                'floating_euribor_3m' => ['Variabile EURIBOR 3M', 'Floating EURIBOR 3M', 'Variabel EURIBOR 3M', 'Variable EURIBOR 3M'],
                'floating_euribor_6m' => ['Variabile EURIBOR 6M', 'Floating EURIBOR 6M', 'Variabel EURIBOR 6M', 'Variable EURIBOR 6M'],
                'floating_saron_compound' => ['Variabile SARON composto', 'Floating SARON compounded', 'Variabel SARON compounded', 'Variable SARON composé'],
            ]),
            self::prefixed('debtLeasing.enum.amortizationMethod', [
                'french_constant_installment' => ['Francese (rata costante)', 'French (constant installment)', 'Französisch (konstante Rate)', 'Français (échéance constante)'],
                'italian_constant_principal' => ['Italiano (quota capitale costante)', 'Italian (constant principal)', 'Italienisch (konstanter Kapitalanteil)', 'Italien (capital constant)'],
                'swiss_direct_indirect' => ['Svizzero (diretto / indiretto)', 'Swiss (direct / indirect)', 'Schweizerisch (direkt / indirekt)', 'Suisse (direct / indirect)'],
            ]),
            self::prefixed('debtLeasing.enum.amortizationMode', [
                'direct' => ['Diretto', 'Direct', 'Direkt', 'Direct'],
                'indirect' => ['Indiretto (terzo pilastro)', 'Indirect (pillar 3a)', 'Indirekt (Säule 3a)', 'Indirect (3e pilier)'],
            ]),
            self::prefixed('debtLeasing.enum.dayCount', [
                'act_360' => ['Act/360', 'Act/360', 'Act/360', 'Act/360'],
                'act_365' => ['Act/365', 'Act/365', 'Act/365', 'Act/365'],
                'thirty_e_360' => ['30E/360', '30E/360', '30E/360', '30E/360'],
            ]),
            self::prefixed('debtLeasing.enum.frequency', [
                'monthly' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuelle'],
                'quarterly' => ['Trimestrale', 'Quarterly', 'Vierteljährlich', 'Trimestrielle'],
                'semi_annual' => ['Semestrale', 'Semi-annual', 'Halbjährlich', 'Semestrielle'],
                'annual' => ['Annuale', 'Annual', 'Jährlich', 'Annuelle'],
            ]),
            self::prefixed('debtLeasing.enum.loanStatus', [
                'draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
                'active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
                'renegotiated' => ['Rinegoziato', 'Renegotiated', 'Neu verhandelt', 'Renégocié'],
                'early_settled' => ['Estinto in anticipo', 'Settled early', 'Vorzeitig zurückgezahlt', 'Remboursé par anticipation'],
                'closed' => ['Chiuso', 'Closed', 'Geschlossen', 'Clôturé'],
            ]),
            self::prefixed('debtLeasing.enum.installmentStatus', [
                'scheduled' => ['Da contabilizzare', 'Scheduled', 'Geplant', 'Planifiée'],
                'posted_to_ledger' => ['In Prima Nota', 'Posted to ledger', 'Gebucht', 'Comptabilisée'],
                'paid' => ['Pagata', 'Paid', 'Bezahlt', 'Payée'],
                'overdue' => ['Scaduta', 'Overdue', 'Überfällig', 'En retard'],
            ]),
            self::prefixed('debtLeasing.enum.leasingMethod', [
                'patrimonial_ifrs16_swiss_gaap' => ['Metodo finanziario (IFRS 16 / FER 13)', 'Right-of-use model (IFRS 16 / FER 13)', 'Nutzungsrechtsmodell (IFRS 16 / FER 13)', 'Droit d’utilisation (IFRS 16 / FER 13)'],
                'financial_commitment_oic12' => ['Metodo patrimoniale (OIC 12)', 'Patrimonial method (OIC 12)', 'Patrimoniale Methode (OIC 12)', 'Méthode patrimoniale (OIC 12)'],
            ]),
            self::prefixed('debtLeasing.enum.leasingStatus', [
                'active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
                'redeemed' => ['Riscattato', 'Redeemed', 'Eingelöst', 'Racheté'],
                'terminated' => ['Risolto', 'Terminated', 'Aufgelöst', 'Résilié'],
                'expired' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
            ]),
            self::prefixed('debtLeasing.enum.purpose', [
                'public_tender_deposit' => ['Cauzione per gara pubblica', 'Public tender deposit', 'Kaution für öffentliche Ausschreibung', 'Caution pour appel d’offres public'],
                'performance_bond' => ['Garanzia di buona esecuzione', 'Performance bond', 'Erfüllungsgarantie', 'Garantie de bonne exécution'],
                'lease_deposit' => ['Deposito cauzionale locazione', 'Lease deposit', 'Mietkaution', 'Dépôt de garantie locatif'],
                'customs_guarantee' => ['Garanzia doganale', 'Customs guarantee', 'Zollgarantie', 'Garantie douanière'],
                'advance_payment_bond' => ['Garanzia su anticipo', 'Advance payment bond', 'Anzahlungsgarantie', 'Garantie d’acompte'],
            ]),
            self::prefixed('debtLeasing.enum.guaranteeStatus', [
                'active' => ['Attiva', 'Active', 'Aktiv', 'Active'],
                'expiring_soon' => ['In scadenza', 'Expiring soon', 'Läuft bald ab', 'Bientôt échue'],
                'pending_release' => ['In attesa di svincolo', 'Pending release', 'Freigabe ausstehend', 'Mainlevée en attente'],
                'released_returned' => ['Svincolata e restituita', 'Released and returned', 'Freigegeben und zurückgegeben', 'Libérée et restituée'],
                'called_escussed' => ['Escussa', 'Called', 'In Anspruch genommen', 'Appelée'],
            ]),
            self::prefixed('debtLeasing.enum.benchmark', [
                'saron' => ['SARON', 'SARON', 'SARON', 'SARON'],
                'euribor_3m' => ['EURIBOR 3M', 'EURIBOR 3M', 'EURIBOR 3M', 'EURIBOR 3M'],
                'euribor_6m' => ['EURIBOR 6M', 'EURIBOR 6M', 'EURIBOR 6M', 'EURIBOR 6M'],
                'tegm_it' => ['TEGM (tasso soglia usura)', 'TEGM (usury threshold rate)', 'TEGM (Wucherschwelle)', 'TEGM (taux seuil d’usure)'],
            ]),
            self::prefixed('debtLeasing.enum.rateCategory', [
                'loan' => ['Finanziamenti', 'Loans', 'Darlehen', 'Prêts'],
                'mortgage' => ['Mutui', 'Mortgages', 'Hypotheken', 'Hypothèques'],
            ]),
            self::prefixed('debtLeasing.enum.bucket', [
                'up_to_12_months' => ['Entro 12 mesi', 'Within 12 months', 'Innert 12 Monaten', 'Sous 12 mois'],
                'one_to_two_years' => ['1-2 anni', '1-2 years', '1-2 Jahre', '1-2 ans'],
                'two_to_five_years' => ['2-5 anni', '2-5 years', '2-5 Jahre', '2-5 ans'],
                'over_five_years' => ['Oltre 5 anni', 'Over 5 years', 'Über 5 Jahre', 'Plus de 5 ans'],
            ]),
        );
    }

    /**
     * Domain errors of the API (`debt_and_leasing.errors`), plus the generic one of the client. Placeholders are the context of the problem.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return self::prefixed('debtLeasing.error', [
            'generic' => ['Operazione non riuscita. Riprova.', 'The operation failed. Please try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L’opération a échoué. Veuillez réessayer.'],
            'fiscal_period' => ['Non c’è un periodo fiscale aperto per il {date}.', 'There is no open fiscal period for {date}.', 'Für den {date} gibt es keine offene Rechnungsperiode.', 'Il n’y a pas de période comptable ouverte pour le {date}.'],
            'posting_failed' => ['La registrazione contabile è stata rifiutata: {reason}', 'The ledger posting was refused: {reason}', 'Die Buchung wurde abgelehnt: {reason}', 'La comptabilisation a été refusée : {reason}'],
            'nothing_to_post' => ['Non c’è nulla da contabilizzare.', 'There is nothing to post.', 'Es gibt nichts zu buchen.', 'Il n’y a rien à comptabiliser.'],
            'loan_rules_violated' => ['Il finanziamento viola le regole della sua giurisdizione.', 'The loan breaks the rules of its jurisdiction.', 'Das Darlehen verletzt die Regeln seiner Jurisdiktion.', 'Le prêt enfreint les règles de sa juridiction.'],
            'missing_fixing' => ['Manca la rilevazione {benchmark} del {date} e il finanziamento non ha un indice manuale.', 'The {benchmark} fixing for {date} is missing and the loan has no manual index.', 'Das Fixing {benchmark} vom {date} fehlt und das Darlehen hat keinen manuellen Index.', 'Le fixing {benchmark} du {date} manque et le prêt n’a pas d’indice manuel.'],
            'schedule_missing' => ['Il piano di ammortamento non è ancora stato generato.', 'The amortization plan has not been generated yet.', 'Der Amortisationsplan wurde noch nicht erstellt.', 'Le plan d’amortissement n’a pas encore été généré.'],
            'schedule_locked' => ['Una rata è già contabilizzata: le condizioni finanziarie non si possono più modificare.', 'An installment is already posted: the financial terms can no longer be changed.', 'Eine Rate ist bereits gebucht: die finanziellen Bedingungen können nicht mehr geändert werden.', 'Une échéance est déjà comptabilisée : les conditions financières ne peuvent plus être modifiées.'],
            'irr_not_solvable' => ['Il tasso implicito del leasing non è calcolabile con questi importi.', 'The implicit rate of the lease cannot be computed with these amounts.', 'Der implizite Zinssatz des Leasings lässt sich mit diesen Beträgen nicht berechnen.', 'Le taux implicite du leasing ne peut pas être calculé avec ces montants.'],
            'invalid_lease_terms' => ['Le condizioni del leasing non sono valide.', 'The lease terms are not valid.', 'Die Leasingbedingungen sind ungültig.', 'Les conditions du leasing ne sont pas valables.'],
            'loan_not_active' => ['Il finanziamento non è attivo.', 'The loan is not active.', 'Das Darlehen ist nicht aktiv.', 'Le prêt n’est pas actif.'],
            'lease_not_active' => ['Il contratto di leasing non è attivo.', 'The lease contract is not active.', 'Der Leasingvertrag ist nicht aktiv.', 'Le contrat de leasing n’est pas actif.'],
            'installment_already_posted' => ['La rata {number} è già contabilizzata.', 'Installment {number} is already posted.', 'Rate {number} ist bereits gebucht.', 'L’échéance {number} est déjà comptabilisée.'],
            'previous_installments_unposted' => ['La rata {expected} va contabilizzata prima della rata {number}.', 'Installment {expected} must be posted before installment {number}.', 'Rate {expected} muss vor Rate {number} gebucht werden.', 'L’échéance {expected} doit être comptabilisée avant l’échéance {number}.'],
            'no_installment_to_post' => ['Non resta nessuna rata da contabilizzare.', 'There is no installment left to post.', 'Es ist keine Rate mehr zu buchen.', 'Il ne reste aucune échéance à comptabiliser.'],
            'maxicanone_not_applicable' => ['Il risconto del maxicanone vale solo per il metodo patrimoniale OIC 12.', 'The maxicanone deferral applies only to the OIC 12 patrimonial method.', 'Die Abgrenzung der Maxicanone gilt nur für die patrimoniale Methode OIC 12.', 'Le report du maxicanone ne s’applique qu’à la méthode patrimoniale OIC 12.'],
            'fiscal_year_outside_contract' => ['L’esercizio {year} è fuori dalla durata del contratto.', 'Fiscal year {year} is outside the contract.', 'Das Geschäftsjahr {year} liegt ausserhalb des Vertrags.', 'L’exercice {year} est hors de la durée du contrat.'],
            'maxicanone_already_posted' => ['Il risconto del maxicanone del {year} è già contabilizzato.', 'The maxicanone deferral of {year} is already posted.', 'Die Abgrenzung der Maxicanone {year} ist bereits gebucht.', 'Le report du maxicanone de {year} est déjà comptabilisé.'],
            'maxicanone_previous_year_missing' => ['Contabilizza prima il risconto del maxicanone del {year}.', 'Post the maxicanone deferral of {year} first.', 'Buchen Sie zuerst die Abgrenzung der Maxicanone {year}.', 'Comptabilisez d’abord le report du maxicanone de {year}.'],
            'unposted_installments_before_date' => ['La rata {number} scade prima della data di efficacia e non è contabilizzata.', 'Installment {number} is due before the effective date and is not posted.', 'Rate {number} ist vor dem Stichtag fällig und nicht gebucht.', 'L’échéance {number} est due avant la date d’effet et n’est pas comptabilisée.'],
            'posted_installments_after_date' => ['La rata {number} è già contabilizzata dopo la data di efficacia.', 'Installment {number} is already posted after the effective date.', 'Rate {number} ist nach dem Stichtag bereits gebucht.', 'L’échéance {number} est déjà comptabilisée après la date d’effet.'],
            'nothing_to_renegotiate' => ['Non resta capitale da rinegoziare.', 'There is no residual principal left.', 'Es ist kein Restkapital mehr vorhanden.', 'Il ne reste plus de capital.'],
            'new_rate_required' => ['Per rinegoziare serve un nuovo tasso.', 'A new rate is required to renegotiate.', 'Für eine Neuverhandlung ist ein neuer Zinssatz erforderlich.', 'Un nouveau taux est requis pour renégocier.'],
            'loan_closed' => ['Il finanziamento è chiuso.', 'The loan is closed.', 'Das Darlehen ist geschlossen.', 'Le prêt est clôturé.'],
            'loan_terms_locked' => ['Una rata è già contabilizzata: le condizioni finanziarie non si possono più modificare.', 'An installment is already posted: the financial terms can no longer be changed.', 'Eine Rate ist bereits gebucht: die finanziellen Bedingungen können nicht mehr geändert werden.', 'Une échéance est déjà comptabilisée : les conditions financières ne peuvent plus être modifiées.'],
            'loan_not_draft' => ['Solo una bozza si può attivare o eliminare.', 'Only a draft loan can be activated or deleted.', 'Nur ein Entwurf kann aktiviert oder gelöscht werden.', 'Seul un brouillon peut être activé ou supprimé.'],
            'invalid_lease_status' => ['Questo stato non è valido.', 'This status is not valid.', 'Dieser Status ist ungültig.', 'Ce statut n’est pas valable.'],
            'lease_not_oic12' => ['Il leasing non è contabilizzato col metodo patrimoniale OIC 12.', 'The lease is not booked with the OIC 12 patrimonial method.', 'Das Leasing ist nicht nach der patrimonialen Methode OIC 12 gebucht.', 'Le leasing n’est pas comptabilisé selon la méthode patrimoniale OIC 12.'],
            'guarantee_closed' => ['La garanzia non è più in essere.', 'The guarantee is no longer outstanding.', 'Die Garantie ist nicht mehr ausstehend.', 'La garantie n’est plus en cours.'],
            'facility_currency_mismatch' => ['Il castelletto {facility} è in {currency}.', 'The facility {facility} is in {currency}.', 'Die Kreditlimite {facility} lautet auf {currency}.', 'La ligne de crédit {facility} est en {currency}.'],
            'facility_ceiling_exceeded' => ['Il castelletto {facility} ha un massimale di {ceiling} e ne sono già usati {used}.', 'The facility {facility} has a ceiling of {ceiling} and {used} is already used.', 'Die Kreditlimite {facility} hat eine Limite von {ceiling}, davon sind {used} bereits benutzt.', 'La ligne de crédit {facility} a un plafond de {ceiling} dont {used} sont déjà utilisés.'],
            'called_amount_exceeds_guarantee' => ['L’importo escusso supera l’importo garantito.', 'The called amount exceeds the guaranteed amount.', 'Der beanspruchte Betrag übersteigt den garantierten Betrag.', 'Le montant appelé dépasse le montant garanti.'],
            'commission_already_posted' => ['La commissione è già contabilizzata.', 'The commission is already posted.', 'Die Kommission ist bereits gebucht.', 'La commission est déjà comptabilisée.'],
            'installment_not_posted' => ['La rata {number} non è ancora contabilizzata.', 'Installment {number} is not posted yet.', 'Rate {number} ist noch nicht gebucht.', 'L’échéance {number} n’est pas encore comptabilisée.'],
            'facility_currency_locked' => ['La valuta non si può cambiare finché ci sono garanzie sul castelletto.', 'The currency cannot change while guarantees use the facility.', 'Die Währung kann nicht geändert werden, solange Garantien die Kreditlimite nutzen.', 'La devise ne peut pas changer tant que des garanties utilisent la ligne de crédit.'],
        ]);
    }

    /**
     * Legal-rule violations of the loan strategies (Italian and Swiss), as listed in `violations`.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function violations(): array
    {
        return self::prefixed('debtLeasing.violation', [
            'saron_mortgage_requires_saron_index' => ['Un’ipoteca SARON richiede un indice SARON composto.', 'A SARON mortgage requires a compounded SARON index.', 'Eine SARON-Hypothek erfordert einen SARON-Compounded-Index.', 'Une hypothèque SARON requiert un indice SARON composé.'],
            'fixed_mortgage_requires_fixed_rate' => ['Un’ipoteca a tasso fisso richiede un tasso fisso.', 'A fixed-rate mortgage requires a fixed rate.', 'Eine Festhypothek erfordert einen festen Zinssatz.', 'Une hypothèque à taux fixe requiert un taux fixe.'],
            'saron_index_requires_saron_mortgage' => ['L’indice SARON è ammesso solo per l’ipoteca SARON.', 'The SARON index is allowed only on a SARON mortgage.', 'Der SARON-Index ist nur bei einer SARON-Hypothek zulässig.', 'L’indice SARON n’est admis que pour une hypothèque SARON.'],
            'invalid_duration' => ['La durata non è valida.', 'The duration is not valid.', 'Die Laufzeit ist ungültig.', 'La durée n’est pas valable.'],
            'loan_type_not_swiss' => ['Questo tipo di finanziamento non è svizzero.', 'This loan type is not Swiss.', 'Diese Darlehensart ist nicht schweizerisch.', 'Ce type de prêt n’est pas suisse.'],
            'loan_type_not_italian' => ['Questo tipo di finanziamento non è italiano.', 'This loan type is not Italian.', 'Diese Darlehensart ist nicht italienisch.', 'Ce type de prêt n’est pas italien.'],
            'swiss_mortgage_requires_rank' => ['Un’ipoteca svizzera richiede il 1° o il 2° rango.', 'A Swiss mortgage requires a 1st or 2nd rank.', 'Eine Schweizer Hypothek erfordert den 1. oder 2. Rang.', 'Une hypothèque suisse requiert un 1er ou un 2e rang.'],
            'second_rank_requires_amortization' => ['Il 2° rango richiede un piano di ammortamento.', 'A 2nd rank requires an amortization plan.', 'Der 2. Rang erfordert einen Amortisationsplan.', 'Un 2e rang requiert un plan d’amortissement.'],
            'second_rank_amortization_exceeds_15_years' => ['Il 2° rango va ammortizzato entro 15 anni.', 'A 2nd rank must be amortized within 15 years.', 'Der 2. Rang ist innert 15 Jahren zu amortisieren.', 'Un 2e rang doit être amorti en 15 ans.'],
            'second_rank_amortization_after_retirement' => ['L’ammortamento del 2° rango termina dopo il pensionamento del mutuatario.', 'The 2nd rank amortization ends after the borrower retires.', 'Die Amortisation des 2. Rangs endet nach der Pensionierung des Kreditnehmers.', 'L’amortissement du 2e rang se termine après la retraite de l’emprunteur.'],
            'swiss_amortization_not_allowed' => ['L’ammortamento svizzero diretto / indiretto non è ammesso per questo finanziamento.', 'Swiss direct / indirect amortization is not allowed on this loan.', 'Die Schweizer direkte / indirekte Amortisation ist bei diesem Darlehen nicht zulässig.', 'L’amortissement suisse direct / indirect n’est pas admis pour ce prêt.'],
            'duration_not_multiple_of_frequency' => ['La durata deve essere un multiplo della periodicità delle rate.', 'The duration must be a multiple of the installment frequency.', 'Die Laufzeit muss ein Vielfaches des Ratenrhythmus sein.', 'La durée doit être un multiple de la périodicité des échéances.'],
        ]);
    }

    /**
     * Findings of the compliance check (usury, second rank deadline, indirect amortization); placeholders are the params of the finding.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function findings(): array
    {
        return self::prefixed('debtLeasing.finding', [
            'second_rank_amortization_deadline' => ['Ammortamento del 2° rango in {months} mesi (massimo {max_months}).', '2nd rank amortization in {months} months (maximum {max_months}).', 'Amortisation des 2. Rangs in {months} Monaten (maximal {max_months}).', 'Amortissement du 2e rang en {months} mois (maximum {max_months}).'],
            'indirect_amortization_pillar' => ['Ammortamento indiretto: il capitale resta invariato e si alimenta il terzo pilastro.', 'Indirect amortization: the principal stays unchanged and pillar 3a is funded.', 'Indirekte Amortisation: das Kapital bleibt unverändert und die Säule 3a wird geäufnet.', 'Amortissement indirect : le capital reste inchangé et le 3e pilier est alimenté.'],
            'tegm_reference_missing' => ['Manca il TEGM di riferimento: verifica antiusura non possibile.', 'The reference TEGM is missing: the usury check is not possible.', 'Das Referenz-TEGM fehlt: die Wucherprüfung ist nicht möglich.', 'Le TEGM de référence manque : le contrôle de l’usure est impossible.'],
            'usury_threshold_exceeded' => ['Soglia antiusura superata: TAEG {effective_rate}% contro soglia {threshold}% (TEGM {tegm}%).', 'Usury threshold exceeded: TAEG {effective_rate}% against threshold {threshold}% (TEGM {tegm}%).', 'Wucherschwelle überschritten: TAEG {effective_rate}% gegenüber Schwelle {threshold}% (TEGM {tegm}%).', 'Seuil d’usure dépassé : TAEG {effective_rate}% contre seuil {threshold}% (TEGM {tegm}%).'],
            'usury_threshold_close' => ['Vicino alla soglia antiusura: TAEG {effective_rate}% contro soglia {threshold}% (TEGM {tegm}%).', 'Close to the usury threshold: TAEG {effective_rate}% against threshold {threshold}% (TEGM {tegm}%).', 'Nahe an der Wucherschwelle: TAEG {effective_rate}% gegenüber Schwelle {threshold}% (TEGM {tegm}%).', 'Proche du seuil d’usure : TAEG {effective_rate}% contre seuil {threshold}% (TEGM {tegm}%).'],
            'usury_threshold_respected' => ['Soglia antiusura rispettata: TAEG {effective_rate}% contro soglia {threshold}% (TEGM {tegm}%).', 'Usury threshold respected: TAEG {effective_rate}% against threshold {threshold}% (TEGM {tegm}%).', 'Wucherschwelle eingehalten: TAEG {effective_rate}% gegenüber Schwelle {threshold}% (TEGM {tegm}%).', 'Seuil d’usure respecté : TAEG {effective_rate}% contre seuil {threshold}% (TEGM {tegm}%).'],
        ]);
    }

    /**
     * Guarantee and facility alerts; placeholders are the params of the alert.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function alerts(): array
    {
        return self::prefixed('debtLeasing.alert', [
            'expiry_approaching' => ['La garanzia {guarantee_number} scade tra {days_left} giorni.', 'Guarantee {guarantee_number} expires in {days_left} days.', 'Die Garantie {guarantee_number} läuft in {days_left} Tagen ab.', 'La garantie {guarantee_number} expire dans {days_left} jours.'],
            'expired_not_released' => ['La garanzia {guarantee_number} è scaduta da {days_overdue} giorni e non è stata svincolata: la commissione di {commission_per_period} continua a maturare.', 'Guarantee {guarantee_number} expired {days_overdue} days ago and was not released: the commission of {commission_per_period} keeps accruing.', 'Die Garantie {guarantee_number} ist seit {days_overdue} Tagen abgelaufen und nicht freigegeben: die Kommission von {commission_per_period} läuft weiter.', 'La garantie {guarantee_number} a expiré il y a {days_overdue} jours sans mainlevée : la commission de {commission_per_period} continue de courir.'],
            'renewal_notice_deadline' => ['Disdetta del rinnovo della garanzia {guarantee_number}: preavviso di {notice_days} giorni, termine tra {days_to_deadline} giorni.', 'Renewal notice for guarantee {guarantee_number}: {notice_days} days of notice, deadline in {days_to_deadline} days.', 'Kündigung der Verlängerung der Garantie {guarantee_number}: {notice_days} Tage Frist, Termin in {days_to_deadline} Tagen.', 'Préavis de renouvellement de la garantie {guarantee_number} : {notice_days} jours, échéance dans {days_to_deadline} jours.'],
            'release_request_due' => ['Chiedi lo svincolo della garanzia {guarantee_number}: il lavoro è terminato e la commissione di {commission_per_period} continua a maturare.', 'Request the release of guarantee {guarantee_number}: the work is finished and the commission of {commission_per_period} keeps accruing.', 'Fordern Sie die Freigabe der Garantie {guarantee_number} an: die Arbeit ist beendet und die Kommission von {commission_per_period} läuft weiter.', 'Demandez la mainlevée de la garantie {guarantee_number} : le chantier est terminé et la commission de {commission_per_period} continue de courir.'],
            'facility_utilization_high' => ['Il castelletto {facility} è utilizzato al {percent}% ({used} su {ceiling}).', 'Facility {facility} is {percent}% used ({used} of {ceiling}).', 'Die Kreditlimite {facility} ist zu {percent}% ausgelastet ({used} von {ceiling}).', 'La ligne de crédit {facility} est utilisée à {percent}% ({used} sur {ceiling}).'],
            'facility_exceeded' => ['Il castelletto {facility} è superato: {used} su {ceiling} ({percent}%).', 'Facility {facility} is exceeded: {used} of {ceiling} ({percent}%).', 'Die Kreditlimite {facility} ist überschritten: {used} von {ceiling} ({percent}%).', 'La ligne de crédit {facility} est dépassée : {used} sur {ceiling} ({percent}%).'],
        ]);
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
