<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the collection remittances module (Mod 146): Ri.Ba. CBI, SEPA Direct Debit (Core / B2B), LSV+ / PostFinance BDD, SBF invoice advance and
 * factoring: remittance workbench with the castelletto traffic light, batches and file downloads, mandate archive, bank credit lines and the unpaid returns
 * dashboard, plus the codes the API reports (batch types, schemes, statuses, ISO 20022 / CBI reason codes, validation and error codes).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and banking acronyms (SDD, SEPA, CBI, Ri.Ba., SBF, LSV+, BDD, UMR, IBAN, BIC, ABI, CAB, QRR, ESR, eBill, ISO 20022) stay untranslated.
 */
final class CollectionRemittancesFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(self::navigation(), self::labels(), self::actions(), self::messages(), self::enums(), self::reasons(), self::errors());
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.COLLECTION_REMITTANCES' => ['Distinte di incasso', 'Collection remittances', 'Inkasso-Sammelaufträge', 'Remises d’encaissement'],
            'NAV.COLLECTION_REMITTANCES_WORKBENCH' => ['Scadenzario distinte', 'Remittance workbench', 'Einreichungs-Arbeitsplatz', 'Poste de remise'],
            'NAV.COLLECTION_REMITTANCES_BATCHES' => ['Distinte emesse', 'Remittance batches', 'Eingereichte Sammelaufträge', 'Remises émises'],
            'NAV.COLLECTION_REMITTANCES_MANDATES' => ['Mandati SDD / LSV+ / BDD', 'SDD / LSV+ / BDD mandates', 'SDD- / LSV+- / BDD-Mandate', 'Mandats SDD / LSV+ / BDD'],
            'NAV.COLLECTION_REMITTANCES_CREDIT_LINES' => ['Castelletto bancario', 'Bank credit lines', 'Kreditlimiten der Banken', 'Limites de crédit bancaires'],
            'NAV.COLLECTION_REMITTANCES_UNPAIDS' => ['Gestione insoluti', 'Unpaid returns', 'Rückläufer und Nichteinlösungen', 'Gestion des impayés'],
            'PAGE_TITLE.COLLECTION_REMITTANCES_WORKBENCH' => ['Scadenzario distinte incasso e smobilizzo', 'Collection and discounting remittance workbench', 'Einreichung von Inkasso und Forderungsfinanzierung', 'Remises d’encaissement et de mobilisation'],
            'PAGE_TITLE.COLLECTION_REMITTANCES_BATCHES' => ['Distinte di incasso e smobilizzo', 'Collection and discounting batches', 'Inkasso- und Finanzierungs-Sammelaufträge', 'Remises d’encaissement et de mobilisation émises'],
            'PAGE_TITLE.COLLECTION_REMITTANCES_MANDATES' => ['Archivio mandati SEPA SDD, LSV+ e BDD', 'SEPA SDD, LSV+ and BDD mandate archive', 'Archiv der SEPA-SDD-, LSV+- und BDD-Mandate', 'Archives des mandats SEPA SDD, LSV+ et BDD'],
            'PAGE_TITLE.COLLECTION_REMITTANCES_CREDIT_LINES' => ['Castelletto bancario e fidi', 'Bank credit lines and facilities', 'Kreditlimiten und Fazilitäten der Banken', 'Limites de crédit et facilités bancaires'],
            'PAGE_TITLE.COLLECTION_REMITTANCES_UNPAIDS' => ['Cruscotto gestione insoluti', 'Unpaid returns dashboard', 'Dashboard Rückläufer', 'Tableau de bord des impayés'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function labels(): array
    {
        return [
            'collections.field.batchType' => ['Tipo di distinta', 'Remittance type', 'Art des Sammelauftrags', 'Type de remise'],
            'collections.field.accountingMode' => ['Modalità contabile', 'Accounting mode', 'Buchungsmodus', 'Mode comptable'],
            'collections.field.bank' => ['Banca', 'Bank', 'Bank', 'Banque'],
            'collections.field.dueFrom' => ['Scadenza dal', 'Due from', 'Fällig ab', 'Échéance du'],
            'collections.field.dueTo' => ['Scadenza al', 'Due to', 'Fällig bis', 'Échéance au'],
            'collections.field.paymentMethod' => ['Metodo di pagamento', 'Payment method', 'Zahlungsart', 'Mode de paiement'],
            'collections.field.executionDate' => ['Data di esecuzione', 'Execution date', 'Ausführungsdatum', 'Date d’exécution'],
            'collections.field.invoice' => ['Fattura · rata', 'Invoice · installment', 'Rechnung · Rate', 'Facture · échéance'],
            'collections.field.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'collections.field.customerId' => ['Identificativo cliente', 'Customer ID', 'Kunden-ID', 'Identifiant du client'],
            'collections.field.dueDate' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'collections.field.openAmount' => ['Importo aperto', 'Open amount', 'Offener Betrag', 'Montant ouvert'],
            'collections.field.amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'collections.field.validation' => ['Controlli', 'Checks', 'Prüfungen', 'Contrôles'],
            'collections.field.advancePercentage' => ['Percentuale di anticipo', 'Advance percentage', 'Vorschussquote', 'Pourcentage d’avance'],
            'collections.field.factorName' => ['Factor / cessionario', 'Factor / assignee', 'Factor / Zessionar', 'Factor / cessionnaire'],
            'collections.field.factorIban' => ['IBAN del factor', 'Factor IBAN', 'IBAN des Factors', 'IBAN du factor'],
            'collections.field.number' => ['N.', 'No.', 'Nr.', 'N°'],
            'collections.field.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'collections.field.total' => ['Totale', 'Total', 'Total', 'Total'],
            'collections.field.files' => ['File', 'Files', 'Dateien', 'Fichiers'],
            'collections.field.creditLineUsed' => ['Fido utilizzato', 'Credit line used', 'Beanspruchte Limite', 'Limite utilisée'],
            'collections.field.primaNota' => ['Prima Nota', 'Journal entry', 'Buchungssatz', 'Écriture comptable'],
            'collections.field.mandate' => ['Mandato', 'Mandate', 'Mandat', 'Mandat'],
            'collections.field.scheme' => ['Schema', 'Scheme', 'Verfahren', 'Schéma'],
            'collections.field.umr' => ['UMR', 'UMR', 'UMR', 'UMR'],
            'collections.field.debtorIban' => ['IBAN del debitore', 'Debtor IBAN', 'IBAN des Schuldners', 'IBAN du débiteur'],
            'collections.field.debtorName' => ['Intestatario del conto', 'Account holder', 'Kontoinhaber', 'Titulaire du compte'],
            'collections.field.debtorAddress' => ['Indirizzo del debitore', 'Debtor address', 'Adresse des Schuldners', 'Adresse du débiteur'],
            'collections.field.bic' => ['BIC', 'BIC', 'BIC', 'BIC'],
            'collections.field.creditorIdentifier' => ['Identificativo del creditore', 'Creditor identifier', 'Gläubiger-Identifikation', 'Identifiant du créancier'],
            'collections.field.signedAt' => ['Data di firma', 'Signature date', 'Unterschriftsdatum', 'Date de signature'],
            'collections.field.signedDocument' => ['Mandato firmato (PDF o scansione)', 'Signed mandate (PDF or scan)', 'Unterzeichnetes Mandat (PDF oder Scan)', 'Mandat signé (PDF ou scan)'],
            'collections.field.qrrPrefix' => ['Prefisso riferimento QRR / ESR', 'QRR / ESR reference prefix', 'Präfix der QRR- / ESR-Referenz', 'Préfixe de la référence QRR / ESR'],
            'collections.field.ebill' => ['eBill', 'eBill', 'eBill', 'eBill'],
            'collections.field.ebillActive' => ['Addebito diretto eBill attivo (blocca LSV+ / BDD)', 'eBill direct debit active (blocks LSV+ / BDD)', 'eBill-Direktbelastung aktiv (sperrt LSV+ / BDD)', 'Prélèvement eBill actif (bloque LSV+ / BDD)'],
            'collections.field.debtorIsBusiness' => ['Il debitore è un’impresa', 'The debtor is a business', 'Der Schuldner ist ein Unternehmen', 'Le débiteur est une entreprise'],
            'collections.field.bankMandateRegistered' => ['Mandato registrato presso la banca del debitore', 'Mandate registered at the debtor bank', 'Mandat bei der Bank des Schuldners registriert', 'Mandat enregistré auprès de la banque du débiteur'],
            'collections.field.sequence' => ['Sequenza', 'Sequence', 'Sequenz', 'Séquence'],
            'collections.field.revocationReason' => ['Motivo della revoca', 'Revocation reason', 'Widerrufsgrund', 'Motif de révocation'],
            'collections.field.facility' => ['Tipo di fido', 'Facility type', 'Art der Fazilität', 'Type de facilité'],
            'collections.field.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'collections.field.interestRate' => ['Tasso passivo annuo (%)', 'Annual passive rate (%)', 'Jährlicher Sollzins (%)', 'Taux débiteur annuel (%)'],
            'collections.field.commissionFee' => ['Commissione per distinta', 'Commission per batch', 'Kommission pro Sammelauftrag', 'Commission par remise'],
            'collections.field.validFrom' => ['Valido dal', 'Valid from', 'Gültig ab', 'Valable dès'],
            'collections.field.validTo' => ['Valido fino al', 'Valid until', 'Gültig bis', 'Valable jusqu’au'],
            'collections.field.reason' => ['Causale', 'Reason', 'Grund', 'Motif'],
            'collections.field.returnDate' => ['Data insoluto', 'Return date', 'Rückläufer-Datum', 'Date de l’impayé'],
            'collections.field.bankCharges' => ['Oneri bancari', 'Bank charges', 'Bankspesen', 'Frais bancaires'],
            'collections.field.reopened' => ['Credito riaperto', 'Reopened receivable', 'Wiedereröffnete Forderung', 'Créance rouverte'],
            'collections.field.reopenedStatus' => ['Insoluto riaperto', 'Unpaid reopened', 'Rückläufer wiedereröffnet', 'Impayé rouvert'],
            'collections.field.debitNote' => ['Nota di addebito spese', 'Expense debit note', 'Spesen-Belastungsanzeige', 'Note de débit de frais'],
            'collections.field.returnFormat' => ['Formato del file di ritorno', 'Return file format', 'Format der Rückgabedatei', 'Format du fichier de retour'],
            'collections.field.returnFile' => ['File di ritorno della banca', 'Bank return file', 'Rückgabedatei der Bank', 'Fichier de retour de la banque'],
            'collections.field.defaultBankCharges' => ['Oneri bancari predefiniti per insoluto', 'Default bank charges per unpaid', 'Standard-Bankspesen pro Rückläufer', 'Frais bancaires par défaut par impayé'],
            'collections.field.defaultPenalty' => ['Spese da riaddebitare al cliente', 'Expenses to rebill to the customer', 'Dem Kunden weiterzuverrechnende Spesen', 'Frais à refacturer au client'],
            'collections.field.endToEndId' => ['Identificativo end-to-end / n. effetto', 'End-to-end ID / receipt number', 'End-to-End-ID / Beleg-Nr.', 'Identifiant end-to-end / n° d’effet'],
            'collections.field.penaltyRebill' => ['Spese da riaddebitare', 'Expenses to rebill', 'Weiterzuverrechnende Spesen', 'Frais à refacturer'],
            'collections.field.batch' => ['Distinta', 'Batch', 'Sammelauftrag', 'Remise'],
            'collections.castelletto.title' => ['Castelletto bancario', 'Bank credit line', 'Kreditlimite der Bank', 'Limite de crédit bancaire'],
            'collections.castelletto.granted' => ['Accordato', 'Granted', 'Gewährt', 'Accordé'],
            'collections.castelletto.utilized' => ['Utilizzato', 'Utilised', 'Beansprucht', 'Utilisé'],
            'collections.castelletto.available' => ['Disponibile', 'Available', 'Verfügbar', 'Disponible'],
            'collections.castelletto.afterBatch' => ['Utilizzo dopo la distinta', 'Utilisation after the batch', 'Beanspruchung nach dem Sammelauftrag', 'Utilisation après la remise'],
            'collections.castelletto.utilizedAfter' => ['Utilizzato dopo', 'Utilised after', 'Beansprucht danach', 'Utilisé après'],
            'collections.castelletto.availableAfter' => ['Disponibile dopo', 'Available after', 'Verfügbar danach', 'Disponible après'],
            'collections.castelletto.warning' => ['Attenzione: il fido supera il 90% di utilizzo.', 'Warning: the credit line goes above 90% utilisation.', 'Achtung: die Limite wird zu über 90% beansprucht.', 'Attention : la limite dépasse 90 % d’utilisation.'],
            'collections.castelletto.blocked' => ['La distinta supera il fido accordato: riduci la selezione.', 'The batch exceeds the granted credit line: reduce the selection.', 'Der Sammelauftrag übersteigt die gewährte Limite: Auswahl verkleinern.', 'La remise dépasse la limite accordée : réduisez la sélection.'],
            'collections.castelletto.empty' => ['Nessun fido attivo per questa banca.', 'No active credit line for this bank.', 'Keine aktive Kreditlimite für diese Bank.', 'Aucune limite de crédit active pour cette banque.'],
            'collections.credit.activeBatches' => ['Distinte che impegnano il fido', 'Batches holding the line', 'Sammelaufträge, die die Limite binden', 'Remises qui mobilisent la limite'],
            'collections.credit.new' => ['Nuovo fido', 'New credit line', 'Neue Kreditlimite', 'Nouvelle limite de crédit'],
            'collections.credit.edit' => ['Modifica fido', 'Edit credit line', 'Kreditlimite bearbeiten', 'Modifier la limite de crédit'],
            'collections.credit.empty' => ['Nessun fido configurato.', 'No credit line configured.', 'Keine Kreditlimite konfiguriert.', 'Aucune limite de crédit configurée.'],
            'collections.sim.total' => ['Totale crediti', 'Total receivables', 'Total der Forderungen', 'Total des créances'],
            'collections.sim.advance' => ['Anticipo', 'Advance', 'Vorschuss', 'Avance'],
            'collections.sim.interest' => ['Interessi passivi stimati', 'Estimated passive interest', 'Geschätzte Sollzinsen', 'Intérêts débiteurs estimés'],
            'collections.sim.commission' => ['Commissioni', 'Commissions', 'Kommissionen', 'Commissions'],
            'collections.workbench.empty' => ['Nessun credito aperto da rimettere con questi filtri.', 'No open receivable to remit with these filters.', 'Keine offene Forderung für diese Filter.', 'Aucune créance ouverte à remettre avec ces filtres.'],
            'collections.workbench.selection' => ['Selezione', 'Selection', 'Auswahl', 'Sélection'],
            'collections.workbench.selected' => ['{count} crediti selezionati', '{count} receivables selected', '{count} Forderungen ausgewählt', '{count} créances sélectionnées'],
            'collections.batches.empty' => ['Nessuna distinta.', 'No remittance batch.', 'Kein Sammelauftrag.', 'Aucune remise.'],
            'collections.batches.detail' => ['Dettaglio distinta', 'Batch detail', 'Details des Sammelauftrags', 'Détail de la remise'],
            'collections.mandates.empty' => ['Nessun mandato.', 'No mandate.', 'Kein Mandat.', 'Aucun mandat.'],
            'collections.mandates.search' => ['Cerca UMR, debitore o IBAN', 'Search UMR, debtor or IBAN', 'UMR, Schuldner oder IBAN suchen', 'Rechercher UMR, débiteur ou IBAN'],
            'collections.mandates.new' => ['Nuovo mandato', 'New mandate', 'Neues Mandat', 'Nouveau mandat'],
            'collections.mandates.edit' => ['Modifica mandato', 'Edit mandate', 'Mandat bearbeiten', 'Modifier le mandat'],
            'collections.unpaids.empty' => ['Nessun insoluto nel periodo.', 'No unpaid in the period.', 'Keine Rückläufer im Zeitraum.', 'Aucun impayé sur la période.'],
            'collections.unpaids.upload' => ['Carica file di ritorno', 'Upload return file', 'Rückgabedatei hochladen', 'Charger un fichier de retour'],
            'collections.unpaids.manual' => ['Registra insoluto manuale', 'Register unpaid manually', 'Rückläufer manuell erfassen', 'Enregistrer un impayé manuellement'],
            'collections.unpaids.matched' => ['{count} insoluti abbinati', '{count} returns matched', '{count} Rückläufer zugeordnet', '{count} impayés rapprochés'],
            'collections.unpaids.unmatched' => ['{count} non abbinati', '{count} not matched', '{count} nicht zugeordnet', '{count} non rapprochés'],
            'collections.kpi.totalUnpaid' => ['Totale insoluti', 'Total unpaid', 'Total Rückläufer', 'Total des impayés'],
            'collections.kpi.unpaidCount' => ['Numero insoluti', 'Unpaid count', 'Anzahl Rückläufer', 'Nombre d’impayés'],
            'collections.kpi.bankCharges' => ['Oneri bancari sostenuti', 'Bank charges incurred', 'Angefallene Bankspesen', 'Frais bancaires supportés'],
            'collections.kpi.penaltiesRecovered' => ['Spese recuperate', 'Recovered penalties', 'Eingezogene Spesen', 'Frais recouvrés'],
            'collections.kpi.highRisk' => ['Clienti ad alto rischio', 'High risk customers', 'Kunden mit hohem Risiko', 'Clients à haut risque'],
            'collections.validation.ok' => ['Valido', 'Valid', 'Gültig', 'Valide'],
            'collections.validation.missing_debtor_bank_coordinates' => ['ABI / CAB mancanti', 'ABI / CAB missing', 'ABI / CAB fehlen', 'ABI / CAB manquants'],
            'collections.validation.missing_debtor_fiscal_id' => ['P.IVA / CF mancante', 'VAT / fiscal code missing', 'MwSt-/Steuernummer fehlt', 'N° TVA / code fiscal manquant'],
            'collections.validation.missing_active_mandate' => ['Mandato attivo mancante', 'No active mandate', 'Kein aktives Mandat', 'Aucun mandat actif'],
            'collections.validation.mandate_not_signed' => ['Mandato non firmato', 'Mandate not signed', 'Mandat nicht unterzeichnet', 'Mandat non signé'],
            'collections.validation.scheme_not_sepa' => ['Il mandato non è SEPA', 'The mandate is not SEPA', 'Das Mandat ist nicht SEPA', 'Le mandat n’est pas SEPA'],
            'collections.validation.invalid_debtor_iban' => ['IBAN del debitore non valido', 'Invalid debtor IBAN', 'IBAN des Schuldners ungültig', 'IBAN du débiteur invalide'],
            'collections.validation.invalid_qrr_reference' => ['Riferimento QR non valido', 'Invalid QR reference', 'QR-Referenz ungültig', 'Référence QR invalide'],
            'collections.validation.ebill_direct_debit_active' => ['Addebito diretto eBill attivo', 'eBill direct debit active', 'eBill-Direktbelastung aktiv', 'Prélèvement eBill actif'],
            'collections.validation.b2b_requires_business_debtor' => ['B2B richiede un debitore impresa', 'B2B needs a business debtor', 'B2B erfordert einen Geschäftskunden', 'B2B exige un débiteur professionnel'],
            'collections.validation.b2b_bank_mandate_not_registered' => ['Mandato B2B non registrato in banca', 'B2B mandate not registered at the bank', 'B2B-Mandat bei der Bank nicht registriert', 'Mandat B2B non enregistré auprès de la banque'],
            'collections.validation.mandate_single_use' => ['Mandato singolo già utilizzato', 'One-off mandate already used', 'Einmaliges Mandat bereits verwendet', 'Mandat ponctuel déjà utilisé'],
            'collections.validation.currency_mismatch' => ['Valuta diversa dal conto', 'Currency differs from the account', 'Währung weicht vom Konto ab', 'Devise différente du compte'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function actions(): array
    {
        return [
            'collections.action.selectAllValid' => ['Seleziona tutti i validi', 'Select all valid', 'Alle gültigen auswählen', 'Sélectionner tous les valides'],
            'collections.action.fixMandate' => ['Correggi il mandato', 'Fix the mandate', 'Mandat korrigieren', 'Corriger le mandat'],
            'collections.action.simulate' => ['Simula', 'Simulate', 'Simulieren', 'Simuler'],
            'collections.action.createRemittance' => ['Crea distinta e genera file', 'Create batch and generate file', 'Sammelauftrag erstellen und Datei erzeugen', 'Créer la remise et générer le fichier'],
            'collections.action.settleMatured' => ['Regola gli effetti a scadenza', 'Settle matured items', 'Fällige Positionen abrechnen', 'Régler les effets échus'],
            'collections.action.generateFile' => ['Genera il file', 'Generate the file', 'Datei erzeugen', 'Générer le fichier'],
            'collections.action.markSubmitted' => ['Segna come inviata alla banca', 'Mark as submitted to the bank', 'Als an die Bank übermittelt markieren', 'Marquer comme transmise à la banque'],
            'collections.action.recall' => ['Richiama', 'Recall', 'Zurückrufen', 'Rappeler'],
            'collections.action.newMandate' => ['Nuovo mandato', 'New mandate', 'Neues Mandat', 'Nouveau mandat'],
            'collections.action.newCreditLine' => ['Nuovo fido', 'New credit line', 'Neue Kreditlimite', 'Nouvelle limite de crédit'],
            'collections.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'collections.action.activate' => ['Attiva', 'Activate', 'Aktivieren', 'Activer'],
            'collections.action.suspend' => ['Sospendi', 'Suspend', 'Aussetzen', 'Suspendre'],
            'collections.action.revoke' => ['Revoca', 'Revoke', 'Widerrufen', 'Révoquer'],
            'collections.action.downloadPdf' => ['PDF mandato', 'Mandate PDF', 'Mandat-PDF', 'PDF du mandat'],
            'collections.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'collections.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'collections.action.uploadReturnFile' => ['Carica file di ritorno', 'Upload return file', 'Rückgabedatei hochladen', 'Charger un fichier de retour'],
            'collections.action.manualUnpaid' => ['Insoluto manuale', 'Manual unpaid', 'Manueller Rückläufer', 'Impayé manuel'],
            'collections.action.preview' => ['Anteprima abbinamenti', 'Preview matches', 'Zuordnung ansehen', 'Aperçu des rapprochements'],
            'collections.action.confirmProcess' => ['Conferma ed elabora', 'Confirm and process', 'Bestätigen und verarbeiten', 'Confirmer et traiter'],
            'collections.action.registerUnpaid' => ['Registra insoluto', 'Register unpaid', 'Rückläufer erfassen', 'Enregistrer l’impayé'],
            'collections.action.issueNote' => ['Emetti nota', 'Issue note', 'Anzeige ausstellen', 'Émettre la note'],
            'collections.action.markPaid' => ['Segna incassata', 'Mark as recovered', 'Als eingezogen markieren', 'Marquer comme recouvrée'],
            'collections.confirm.settleMatured' => ['Regolare tutti gli effetti scaduti senza insoluto?', 'Settle every matured item without an unpaid return?', 'Alle fälligen Positionen ohne Rückläufer abrechnen?', 'Régler tous les effets échus sans impayé ?'],
            'collections.confirm.recall' => ['Richiamare questo credito prima dell’incasso?', 'Recall this receivable before collection?', 'Diese Forderung vor dem Einzug zurückrufen?', 'Rappeler cette créance avant l’encaissement ?'],
            'collections.confirm.suspend' => ['Sospendere il mandato?', 'Suspend the mandate?', 'Das Mandat aussetzen?', 'Suspendre le mandat ?'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'collections.message.batchCreated' => ['Distinta creata e file generato.', 'Batch created and file generated.', 'Sammelauftrag erstellt und Datei erzeugt.', 'Remise créée et fichier généré.'],
            'collections.message.settled' => ['{items} effetti regolati.', '{items} items settled.', '{items} Positionen abgerechnet.', '{items} effets réglés.'],
            'collections.message.mandateSaved' => ['Mandato salvato.', 'Mandate saved.', 'Mandat gespeichert.', 'Mandat enregistré.'],
            'collections.message.creditLineSaved' => ['Fido salvato.', 'Credit line saved.', 'Kreditlimite gespeichert.', 'Limite de crédit enregistrée.'],
            'collections.message.returnsProcessed' => ['Insoluti elaborati.', 'Returns processed.', 'Rückläufer verarbeitet.', 'Impayés traités.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enums(): array
    {
        $rows = [
            'batchType' => [
                'CBI_RIBA' => ['Ri.Ba. CBI', 'Ri.Ba. CBI', 'Ri.Ba. CBI', 'Ri.Ba. CBI'],
                'SEPA_SDD_PAIN_008' => ['Addebito diretto SEPA SDD (pain.008)', 'SEPA Direct Debit SDD (pain.008)', 'SEPA-Lastschrift SDD (pain.008)', 'Prélèvement SEPA SDD (pain.008)'],
                'CH_LSV_PLUS' => ['LSV+ (Svizzera)', 'LSV+ (Switzerland)', 'LSV+ (Schweiz)', 'LSV+ (Suisse)'],
                'CH_POSTFINANCE_BDD' => ['PostFinance BDD', 'PostFinance BDD', 'PostFinance BDD', 'PostFinance BDD'],
                'INVOICE_ADVANCE_SBF' => ['Anticipo fatture SBF', 'Invoice advance SBF', 'Rechnungsvorschuss SBF', 'Avance sur factures SBF'],
                'FACTORING_PRO_SOLUTO' => ['Factoring pro soluto', 'Factoring without recourse (pro soluto)', 'Factoring ohne Rückgriff (pro soluto)', 'Affacturage sans recours (pro soluto)'],
                'FACTORING_PRO_SOLVENDO' => ['Factoring pro solvendo', 'Factoring with recourse (pro solvendo)', 'Factoring mit Rückgriff (pro solvendo)', 'Affacturage avec recours (pro solvendo)'],
            ],
            'scheme' => [
                'SEPA_SDD_CORE' => ['SEPA CORE', 'SEPA CORE', 'SEPA CORE', 'SEPA CORE'],
                'SEPA_SDD_B2B' => ['SEPA B2B', 'SEPA B2B', 'SEPA B2B', 'SEPA B2B'],
                'CH_LSV_PLUS' => ['CH LSV+', 'CH LSV+', 'CH LSV+', 'CH LSV+'],
                'CH_POSTFINANCE_BDD' => ['CH BDD', 'CH BDD', 'CH BDD', 'CH BDD'],
            ],
            'sequence' => [
                'FRST' => ['FRST (primo)', 'FRST (first)', 'FRST (erste)', 'FRST (premier)'],
                'RCUR' => ['RCUR (ricorrente)', 'RCUR (recurrent)', 'RCUR (wiederkehrend)', 'RCUR (récurrent)'],
                'OOFF' => ['OOFF (singolo)', 'OOFF (one-off)', 'OOFF (einmalig)', 'OOFF (ponctuel)'],
                'FNAL' => ['FNAL (finale)', 'FNAL (final)', 'FNAL (letzte)', 'FNAL (final)'],
            ],
            'mandateStatus' => [
                'DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
                'PENDING_SIGNATURE' => ['In attesa di firma', 'Pending signature', 'Unterschrift ausstehend', 'En attente de signature'],
                'ACTIVE' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
                'SUSPENDED' => ['Sospeso', 'Suspended', 'Ausgesetzt', 'Suspendu'],
                'REVOKED' => ['Revocato', 'Revoked', 'Widerrufen', 'Révoqué'],
                'EXPIRED' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
            ],
            'facility' => [
                'SBF_RIBA' => ['Castelletto SBF Ri.Ba.', 'SBF Ri.Ba. credit line', 'SBF-Ri.Ba.-Limite', 'Limite SBF Ri.Ba.'],
                'INVOICE_ADVANCE' => ['Anticipo fatture', 'Invoice advance', 'Rechnungsvorschuss', 'Avance sur factures'],
                'FACTORING_PRO_SOLUTO' => ['Factoring pro soluto', 'Factoring pro soluto', 'Factoring pro soluto', 'Affacturage pro soluto'],
                'FACTORING_PRO_SOLVENDO' => ['Factoring pro solvendo', 'Factoring pro solvendo', 'Factoring pro solvendo', 'Affacturage pro solvendo'],
            ],
            'mode' => [
                'AFTER_COLLECTION' => ['Dopo incasso', 'After collection', 'Nach Inkasso', 'Après encaissement'],
                'SUBJECT_TO_COLLECTION' => ['Salvo buon fine (SBF)', 'Subject to collection (SBF)', 'Eingang vorbehalten (SBF)', 'Sauf bonne fin (SBF)'],
                'PRO_SOLUTO' => ['Pro soluto', 'Pro soluto', 'Pro soluto', 'Pro soluto'],
                'PRO_SOLVENDO' => ['Pro solvendo', 'Pro solvendo', 'Pro solvendo', 'Pro solvendo'],
            ],
            'batchStatus' => [
                'DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
                'VALIDATED' => ['Validata', 'Validated', 'Validiert', 'Validée'],
                'FILE_GENERATED' => ['File generato', 'File generated', 'Datei erzeugt', 'Fichier généré'],
                'SUBMITTED_TO_BANK' => ['Inviata alla banca', 'Submitted to bank', 'An die Bank übermittelt', 'Transmise à la banque'],
                'PARTIALLY_SETTLED' => ['Parzialmente regolata', 'Partially settled', 'Teilweise abgerechnet', 'Partiellement réglée'],
                'SETTLED' => ['Regolata', 'Settled', 'Abgerechnet', 'Réglée'],
                'CLOSED_WITH_UNPAIDS' => ['Chiusa con insoluti', 'Closed with unpaids', 'Mit Rückläufern abgeschlossen', 'Clôturée avec impayés'],
            ],
            'itemStatus' => [
                'PENDING' => ['Da presentare', 'Pending', 'Ausstehend', 'En attente'],
                'PRESENTED' => ['Presentato', 'Presented', 'Eingereicht', 'Présenté'],
                'COLLECTED' => ['Incassato', 'Collected', 'Eingezogen', 'Encaissé'],
                'UNPAID_RETURNED' => ['Insoluto', 'Unpaid returned', 'Rückläufer', 'Impayé'],
                'RECALLED' => ['Richiamato', 'Recalled', 'Zurückgerufen', 'Rappelé'],
            ],
            'rTransaction' => [
                'REJECT' => ['Reject (rifiuto)', 'Reject', 'Reject (Ablehnung)', 'Reject (rejet)'],
                'RETURN' => ['Return (storno bancario)', 'Return', 'Return (Rückgabe)', 'Return (retour)'],
                'REFUND' => ['Refund (rimborso)', 'Refund', 'Refund (Erstattung)', 'Refund (remboursement)'],
                'REVERSAL' => ['Reversal (storno)', 'Reversal', 'Reversal (Storno)', 'Reversal (annulation)'],
                'REVOCATION' => ['Revocation (revoca)', 'Revocation', 'Revocation (Widerruf)', 'Revocation (révocation)'],
            ],
            'risk' => [
                'LOW' => ['Basso', 'Low', 'Niedrig', 'Faible'],
                'MEDIUM' => ['Medio', 'Medium', 'Mittel', 'Moyen'],
                'HIGH' => ['Alto', 'High', 'Hoch', 'Élevé'],
                'BLOCKED' => ['Bloccato', 'Blocked', 'Gesperrt', 'Bloqué'],
            ],
            'traffic' => [
                'GREEN' => ['Verde', 'Green', 'Grün', 'Vert'],
                'AMBER' => ['Ambra', 'Amber', 'Gelb', 'Orange'],
                'RED' => ['Rosso', 'Red', 'Rot', 'Rouge'],
            ],
            'file' => [
                'main' => ['File banca', 'Bank file', 'Bankdatei', 'Fichier bancaire'],
                'assifact' => ['XML Assifact', 'Assifact XML', 'Assifact-XML', 'XML Assifact'],
                'fatturapa_cession' => ['Cessione FatturaPA', 'FatturaPA cession', 'FatturaPA-Abtretung', 'Cession FatturaPA'],
                'cession_bordereau' => ['Distinta di cessione (CO)', 'Cession bordereau (CO)', 'Zessionsliste (OR)', 'Bordereau de cession (CO)'],
            ],
            'returnFormat' => [
                'cbi' => ['CBI insoluti', 'CBI unpaids', 'CBI-Rückläufer', 'Impayés CBI'],
                'lsv' => ['Ritorno SIX LSV+', 'SIX LSV+ return', 'SIX-LSV+-Rückgabe', 'Retour SIX LSV+'],
                'camt054' => ['ISO 20022 camt.054', 'ISO 20022 camt.054', 'ISO 20022 camt.054', 'ISO 20022 camt.054'],
                'pain002' => ['ISO 20022 pain.002', 'ISO 20022 pain.002', 'ISO 20022 pain.002', 'ISO 20022 pain.002'],
            ],
            'noteStatus' => [
                'DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
                'ISSUED' => ['Emessa', 'Issued', 'Ausgestellt', 'Émise'],
                'PAID' => ['Incassata', 'Recovered', 'Eingezogen', 'Recouvrée'],
            ],
            'ebill' => [
                'active' => ['eBill attivo', 'eBill active', 'eBill aktiv', 'eBill actif'],
                'PLANNED' => ['Passaggio a eBill pianificato', 'eBill transition planned', 'Wechsel zu eBill geplant', 'Passage à eBill planifié'],
                'IN_PROGRESS' => ['Passaggio a eBill in corso', 'eBill transition in progress', 'Wechsel zu eBill im Gang', 'Passage à eBill en cours'],
                'COMPLETED' => ['Passaggio a eBill completato', 'eBill transition completed', 'Wechsel zu eBill abgeschlossen', 'Passage à eBill terminé'],
            ],
            'unmatched' => [
                'item_not_found' => ['Effetto non trovato', 'Item not found', 'Position nicht gefunden', 'Effet introuvable'],
                'already_processed' => ['Già elaborato', 'Already processed', 'Bereits verarbeitet', 'Déjà traité'],
                'already_settled' => ['Già regolato', 'Already settled', 'Bereits abgerechnet', 'Déjà réglé'],
                'pro_soluto_no_recourse' => ['Pro soluto: nessuna rivalsa', 'Pro soluto: no recourse', 'Pro soluto: kein Rückgriff', 'Pro soluto : sans recours'],
            ],
        ];

        $definitions = [];

        foreach ($rows as $group => $values) {
            foreach ($values as $value => $tuple) {
                $definitions["collections.{$group}.{$value}"] = $tuple;
            }
        }

        return $definitions;
    }

    /**
     * ISO 20022 external reason codes (the CBI and LSV+ codes are shown through their ISO equivalent).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function reasons(): array
    {
        $reasons = [
            'AM04' => ['Fondi insufficienti', 'Insufficient funds', 'Ungenügende Deckung', 'Provision insuffisante'],
            'MS02' => ['Rifiutato dal debitore', 'Refused by the debtor', 'Vom Schuldner abgelehnt', 'Refusé par le débiteur'],
            'MS03' => ['Motivo non specificato', 'Reason not specified', 'Grund nicht angegeben', 'Motif non précisé'],
            'MD01' => ['Mandato assente', 'No mandate', 'Kein Mandat', 'Pas de mandat'],
            'MD02' => ['Dati obbligatori del mandato mancanti', 'Missing mandatory mandate information', 'Pflichtangaben des Mandats fehlen', 'Informations obligatoires du mandat manquantes'],
            'MD06' => ['Richiesta di rimborso del cliente', 'Refund request by the end customer', 'Erstattungsantrag des Kunden', 'Demande de remboursement du client'],
            'MD07' => ['Debitore deceduto', 'Debtor deceased', 'Schuldner verstorben', 'Débiteur décédé'],
            'AC01' => ['Numero di conto errato', 'Incorrect account number', 'Falsche Kontonummer', 'Numéro de compte incorrect'],
            'AC04' => ['Conto estinto', 'Closed account', 'Konto aufgelöst', 'Compte clôturé'],
            'AC06' => ['Conto bloccato', 'Blocked account', 'Konto gesperrt', 'Compte bloqué'],
            'AG01' => ['Operazione non consentita', 'Transaction forbidden', 'Transaktion nicht erlaubt', 'Opération interdite'],
            'AG02' => ['Codice operazione bancaria non valido', 'Invalid bank operation code', 'Ungültiger Bankoperationscode', 'Code d’opération bancaire invalide'],
            'AM05' => ['Duplicazione', 'Duplication', 'Doppelte Einreichung', 'Doublon'],
            'BE05' => ['Ordinante non riconosciuto', 'Unrecognised initiating party', 'Auftraggeber nicht erkannt', 'Donneur d’ordre non reconnu'],
            'FF01' => ['Formato del file non valido', 'Invalid file format', 'Ungültiges Dateiformat', 'Format de fichier invalide'],
            'RR01' => ['Conto o identificazione del debitore mancante', 'Missing debtor account or identification', 'Konto oder Identifikation des Schuldners fehlt', 'Compte ou identification du débiteur manquant'],
            'SL01' => ['Servizio specifico della banca del debitore', 'Specific service offered by the debtor bank', 'Spezifischer Service der Schuldnerbank', 'Service spécifique de la banque du débiteur'],
            'SP01' => ['Pagamento bloccato dal pagatore', 'Payment stopped by the payer', 'Zahlung vom Zahler gestoppt', 'Paiement bloqué par le payeur'],
            'SP02' => ['Pagamento già bloccato dal pagatore', 'Previously stopped by the payer', 'Bereits vom Zahler gestoppt', 'Précédemment bloqué par le payeur'],
            'NARR' => ['Causale in forma libera', 'Narrative reason', 'Freitext-Grund', 'Motif en texte libre'],
        ];

        $definitions = [];

        foreach ($reasons as $code => $tuple) {
            $definitions["collections.reason.{$code}"] = $tuple;
        }

        return $definitions;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        $errors = [
            'generic' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L’opération a échoué.'],
            'empty_batch' => ['Seleziona almeno un credito.', 'Select at least one receivable.', 'Wählen Sie mindestens eine Forderung.', 'Sélectionnez au moins une créance.'],
            'unsupported_batch_for_country' => ['Tipo di distinta non disponibile per il paese della società.', 'Remittance type not available for the country of the company.', 'Auftragstyp für das Land des Unternehmens nicht verfügbar.', 'Type de remise indisponible pour le pays de l’entreprise.'],
            'unsupported_return_format' => ['Formato di ritorno non supportato.', 'Return format not supported.', 'Rückgabeformat nicht unterstützt.', 'Format de retour non pris en charge.'],
            'invalid_return_file' => ['File di ritorno non leggibile.', 'The return file is not readable.', 'Die Rückgabedatei ist nicht lesbar.', 'Le fichier de retour est illisible.'],
            'unsupported_return_file' => ['Il file non è un messaggio pain.002 né camt.054.', 'The file is neither a pain.002 nor a camt.054 message.', 'Die Datei ist weder eine pain.002- noch eine camt.054-Nachricht.', 'Le fichier n’est ni un message pain.002 ni camt.054.'],
            'invalid_creditor_identifier' => ['Identificativo del creditore non valido.', 'Invalid creditor identifier.', 'Ungültige Gläubiger-Identifikation.', 'Identifiant du créancier invalide.'],
            'mandate_incomplete' => ['Al mandato mancano riferimento, data di firma o sequenza.', 'The mandate misses its reference, signature date or sequence.', 'Dem Mandat fehlen Referenz, Datum oder Sequenz.', 'Il manque au mandat la référence, la date ou la séquence.'],
            'unsupported_currency' => ['Valuta non supportata da questo file.', 'Currency not supported by this file.', 'Währung von dieser Datei nicht unterstützt.', 'Devise non prise en charge par ce fichier.'],
            'costs_exceed_residual' => ['I costi superano il residuo della cessione.', 'The costs exceed the residual of the cession.', 'Die Kosten übersteigen den Restbetrag der Abtretung.', 'Les frais dépassent le solde de la cession.'],
            'pro_soluto_no_recourse' => ['La cessione pro soluto non ha rivalsa.', 'A pro soluto cession has no recourse.', 'Eine Abtretung pro soluto hat keinen Rückgriff.', 'Une cession pro soluto est sans recours.'],
            'fiscal_period' => ['Nessun periodo fiscale aperto per la data.', 'No open fiscal period for the date.', 'Keine offene Buchungsperiode für das Datum.', 'Aucune période comptable ouverte pour la date.'],
            'tenant_missing' => ['Nessuna società attiva.', 'No active company.', 'Kein aktives Unternehmen.', 'Aucune entreprise active.'],
            'bank_account_not_found' => ['Conto bancario non trovato.', 'Bank account not found.', 'Bankkonto nicht gefunden.', 'Compte bancaire introuvable.'],
            'invalid_accounting_mode' => ['Modalità contabile non ammessa per questo tipo di distinta.', 'Accounting mode not allowed for this remittance type.', 'Buchungsmodus für diesen Auftragstyp nicht zulässig.', 'Mode comptable non autorisé pour ce type de remise.'],
            'installment_not_eligible' => ['Alcuni crediti non sono rimettibili (già rimessi, pagati o non emessi).', 'Some receivables cannot be remitted (already remitted, paid or not issued).', 'Einige Forderungen sind nicht einreichbar (bereits eingereicht, bezahlt oder nicht ausgestellt).', 'Certaines créances ne peuvent pas être remises (déjà remises, payées ou non émises).'],
            'remittance_validation_failed' => ['Alcuni crediti non superano i controlli.', 'Some receivables fail the checks.', 'Einige Forderungen bestehen die Prüfungen nicht.', 'Certaines créances ne passent pas les contrôles.'],
            'credit_line_not_found' => ['Fido non trovato.', 'Credit line not found.', 'Kreditlimite nicht gefunden.', 'Limite de crédit introuvable.'],
            'limit_below_utilization' => ['Il limite non può essere inferiore all’utilizzato.', 'The limit cannot be lower than the amount used.', 'Die Limite darf nicht unter dem beanspruchten Betrag liegen.', 'La limite ne peut pas être inférieure au montant utilisé.'],
            'credit_line_missing' => ['La banca non ha un fido attivo valido per questa operazione.', 'The bank has no valid active credit line for this operation.', 'Die Bank hat keine gültige aktive Limite für diesen Vorgang.', 'La banque n’a pas de limite active valable pour cette opération.'],
            'credit_line_exceeded' => ['Fido superato: la distinta non può essere creata.', 'Credit line exceeded: the batch cannot be created.', 'Limite überschritten: der Sammelauftrag kann nicht erstellt werden.', 'Limite dépassée : la remise ne peut pas être créée.'],
            'batch_not_found' => ['Distinta non trovata.', 'Batch not found.', 'Sammelauftrag nicht gefunden.', 'Remise introuvable.'],
            'not_a_financing_batch' => ['Il tipo non è anticipo fatture né factoring.', 'The type is neither invoice advance nor factoring.', 'Der Typ ist weder Rechnungsvorschuss noch Factoring.', 'Le type n’est ni avance sur factures ni affacturage.'],
            'factor_required' => ['Indica il factor.', 'Name the factor.', 'Den Factor angeben.', 'Indiquez le factor.'],
            'item_not_found' => ['Effetto non trovato.', 'Item not found.', 'Position nicht gefunden.', 'Effet introuvable.'],
            'no_returns_found' => ['Nessun insoluto trovato.', 'No return found.', 'Kein Rückläufer gefunden.', 'Aucun impayé trouvé.'],
            'batch_not_submittable' => ['La distinta non può essere inviata in questo stato.', 'The batch cannot be submitted in this status.', 'Der Sammelauftrag kann in diesem Status nicht übermittelt werden.', 'La remise ne peut pas être transmise dans ce statut.'],
            'item_not_recallable' => ['Il credito non può essere richiamato in questo stato.', 'The receivable cannot be recalled in this status.', 'Die Forderung kann in diesem Status nicht zurückgerufen werden.', 'La créance ne peut pas être rappelée dans ce statut.'],
            'file_not_found' => ['File non trovato.', 'File not found.', 'Datei nicht gefunden.', 'Fichier introuvable.'],
            'mandate_not_found' => ['Mandato non trovato.', 'Mandate not found.', 'Mandat nicht gefunden.', 'Mandat introuvable.'],
            'mandate_not_editable' => ['Il mandato non è modificabile in questo stato.', 'The mandate cannot be changed in this status.', 'Das Mandat kann in diesem Status nicht geändert werden.', 'Le mandat ne peut pas être modifié dans ce statut.'],
            'mandate_not_activatable' => ['Il mandato non è attivabile in questo stato.', 'The mandate cannot be activated in this status.', 'Das Mandat kann in diesem Status nicht aktiviert werden.', 'Le mandat ne peut pas être activé dans ce statut.'],
            'mandate_document_required' => ['Serve il documento del mandato firmato.', 'The signed mandate document is required.', 'Das unterzeichnete Mandatsdokument ist erforderlich.', 'Le document du mandat signé est requis.'],
            'mandate_not_suspendable' => ['Il mandato non è sospendibile in questo stato.', 'The mandate cannot be suspended in this status.', 'Das Mandat kann in diesem Status nicht ausgesetzt werden.', 'Le mandat ne peut pas être suspendu dans ce statut.'],
            'mandate_not_revocable' => ['Il mandato non è revocabile in questo stato.', 'The mandate cannot be revoked in this status.', 'Das Mandat kann in diesem Status nicht widerrufen werden.', 'Le mandat ne peut pas être révoqué dans ce statut.'],
            'invalid_iban' => ['IBAN non valido.', 'Invalid IBAN.', 'Ungültige IBAN.', 'IBAN invalide.'],
            'invalid_bic' => ['BIC non valido.', 'Invalid BIC.', 'Ungültiger BIC.', 'BIC invalide.'],
            'swiss_debtor_iban_required' => ['LSV+ e BDD richiedono un IBAN svizzero o del Liechtenstein.', 'LSV+ and BDD need a Swiss or Liechtenstein IBAN.', 'LSV+ und BDD benötigen eine Schweizer oder liechtensteinische IBAN.', 'LSV+ et BDD exigent un IBAN suisse ou liechtensteinois.'],
            'penalty_note_not_found' => ['Nota di addebito non trovata.', 'Debit note not found.', 'Belastungsanzeige nicht gefunden.', 'Note de débit introuvable.'],
            'penalty_note_invalid_status' => ['La nota di addebito non è modificabile in questo stato.', 'The debit note cannot be changed in this status.', 'Die Belastungsanzeige kann in diesem Status nicht geändert werden.', 'La note de débit ne peut pas être modifiée dans ce statut.'],
            'missing_debtor_bank_coordinates' => ['Coordinate bancarie del cliente mancanti (ABI / CAB).', 'Customer bank coordinates missing (ABI / CAB).', 'Bankkoordinaten des Kunden fehlen (ABI / CAB).', 'Coordonnées bancaires du client manquantes (ABI / CAB).'],
            'missing_debtor_fiscal_id' => ['Partita IVA o codice fiscale del cliente mancante.', 'Customer VAT number or fiscal code missing.', 'MwSt- oder Steuernummer des Kunden fehlt.', 'N° TVA ou code fiscal du client manquant.'],
            'missing_active_mandate' => ['Il cliente non ha un mandato attivo.', 'The customer has no active mandate.', 'Der Kunde hat kein aktives Mandat.', 'Le client n’a pas de mandat actif.'],
            'mandate_not_signed' => ['Il mandato non è firmato.', 'The mandate is not signed.', 'Das Mandat ist nicht unterzeichnet.', 'Le mandat n’est pas signé.'],
            'scheme_not_sepa' => ['Il mandato non è un mandato SEPA.', 'The mandate is not a SEPA mandate.', 'Das Mandat ist kein SEPA-Mandat.', 'Le mandat n’est pas un mandat SEPA.'],
            'invalid_debtor_iban' => ['IBAN del debitore non valido.', 'Invalid debtor IBAN.', 'IBAN des Schuldners ungültig.', 'IBAN du débiteur invalide.'],
            'invalid_qrr_reference' => ['Riferimento QR non valido.', 'Invalid QR reference.', 'QR-Referenz ungültig.', 'Référence QR invalide.'],
            'ebill_direct_debit_active' => ['Addebito diretto eBill attivo: niente LSV+ / BDD.', 'eBill direct debit active: no LSV+ / BDD.', 'eBill-Direktbelastung aktiv: kein LSV+ / BDD.', 'Prélèvement eBill actif : pas de LSV+ / BDD.'],
            'b2b_requires_business_debtor' => ['Il mandato B2B è solo per debitori impresa.', 'A B2B mandate is for business debtors only.', 'Ein B2B-Mandat ist nur für Geschäftskunden.', 'Un mandat B2B est réservé aux professionnels.'],
            'b2b_bank_mandate_not_registered' => ['Il mandato B2B va registrato presso la banca del debitore.', 'The B2B mandate must be registered at the debtor bank.', 'Das B2B-Mandat muss bei der Bank des Schuldners registriert sein.', 'Le mandat B2B doit être enregistré auprès de la banque du débiteur.'],
            'mandate_single_use' => ['Un mandato singolo o finale si incassa una sola volta.', 'A one-off or final mandate is collected only once.', 'Ein einmaliges oder letztes Mandat wird nur einmal eingezogen.', 'Un mandat ponctuel ou final ne s’encaisse qu’une fois.'],
            'currency_mismatch' => ['La valuta del credito è diversa da quella del conto.', 'The receivable currency differs from the account currency.', 'Die Währung der Forderung weicht vom Konto ab.', 'La devise de la créance diffère de celle du compte.'],
        ];

        $definitions = [];

        foreach ($errors as $code => $tuple) {
            $definitions["collections.error.{$code}"] = $tuple;
        }

        return $definitions;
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
