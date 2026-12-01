<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the electronic F24 workflow (Entratel export, quietanza, credit register, prefill, ravvedimento), of the
 * CBI credit transfer payables selection and of the CBI SEPA Direct Debit workspace (mandates, SEDA, pre-notifications,
 * collection batches, returns), issue #288. Each entry is [it, en, de, fr]. Legal and technical acronyms (F24, INPS, IMU,
 * Entratel, SEDA, SDD, CORE, B2B, CBI, CUC, IBAN, BIC) stay untranslated. Prefixes: `tf24.`, `tsct.`, `tsdd.`.
 */
final class TreasuryF24CbiSddFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return self::f24() + self::f24Workflow() + self::credit() + self::mandates() + self::seda() + self::collections() + self::returns() + self::reasons();
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function f24(): array
    {
        return [
            'tf24.nav.credits' => ['Crediti F24', 'F24 credits', 'F24-Guthaben', 'Crédits F24'],
            'tf24.status.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'tf24.status.validated' => ['Validato', 'Validated', 'Validiert', 'Validé'],
            'tf24.status.generated' => ['Esportato', 'Exported', 'Exportiert', 'Exporté'],
            'tf24.status.submitted' => ['Inviato', 'Submitted', 'Übermittelt', 'Transmis'],
            'tf24.status.settled' => ['Quietanzato', 'Settled', 'Quittiert', 'Quittancé'],
            'tf24.status.rejected' => ['Respinto', 'Rejected', 'Zurückgewiesen', 'Rejeté'],
            'tf24.status.paid' => ['Pagato (manuale)', 'Paid (manual)', 'Bezahlt (manuell)', 'Payé (manuel)'],
            'tf24.lineKind.tax' => ['Imposta', 'Tax', 'Steuer', 'Impôt'],
            'tf24.lineKind.compensation' => ['Compensazione credito', 'Credit compensation', 'Guthabenverrechnung', 'Compensation de crédit'],
            'tf24.lineKind.ravvedimento_interest' => ['Interessi ravvedimento', 'Ravvedimento interest', 'Zinsen Ravvedimento', 'Intérêts ravvedimento'],
            'tf24.lineKind.ravvedimento_penalty' => ['Sanzione ravvedimento', 'Ravvedimento penalty', 'Strafe Ravvedimento', 'Pénalité ravvedimento'],
            'tf24.visto' => ['Visto di conformità apposto (crediti IVA oltre 5.000 €)', 'Compliance visto affixed (VAT credits above 5,000 €)', 'Konformitätsvermerk angebracht (MwSt-Guthaben über 5.000 €)', 'Visa de conformité apposé (crédits de TVA supérieurs à 5 000 €)'],
            'tf24.tools.add' => ['Aggiungi', 'Add', 'Hinzufügen', 'Ajouter'],
            'tf24.tools.addAll' => ['Aggiungi tutte le righe', 'Add all lines', 'Alle Zeilen hinzufügen', 'Ajouter toutes les lignes'],
            'tf24.prefill.title' => ['Precompila da contabilità', 'Prefill from accounting', 'Aus der Buchhaltung vorbefüllen', 'Préremplir depuis la comptabilité'],
            'tf24.prefill.year' => ['Anno di pagamento', 'Payment year', 'Zahlungsjahr', 'Année de paiement'],
            'tf24.prefill.month' => ['Mese di pagamento', 'Payment month', 'Zahlungsmonat', 'Mois de paiement'],
            'tf24.prefill.load' => ['Carica importi dovuti', 'Load amounts due', 'Fällige Beträge laden', 'Charger les montants dus'],
            'tf24.prefill.empty' => ['Nessun importo dovuto per il mese.', 'Nothing is due for the month.', 'Für den Monat ist nichts fällig.', 'Rien n\'est dû pour le mois.'],
            'tf24.prefill.source' => ['Origine', 'Source', 'Herkunft', 'Origine'],
            'tf24.prefill.addAll' => ['Aggiungi tutte alle righe F24', 'Add all to the F24 lines', 'Alle zu den F24-Zeilen hinzufügen', 'Tout ajouter aux lignes F24'],
            'tf24.prefill.sources.vat_settlement' => ['Liquidazione IVA', 'VAT settlement', 'MwSt-Abrechnung', 'Liquidation TVA'],
            'tf24.prefill.sources.withholding_settlement' => ['Ritenute d\'acconto', 'Withholding taxes', 'Quellensteuern', 'Retenues à la source'],
            'tf24.prefill.sources.payroll_irpef' => ['Paghe: ritenute IRPEF', 'Payroll: IRPEF withholdings', 'Lohn: IRPEF-Einbehalte', 'Paie : retenues IRPEF'],
            'tf24.prefill.sources.payroll_regional_surtax' => ['Paghe: addizionale regionale', 'Payroll: regional surtax', 'Lohn: Regionalzuschlag', 'Paie : surtaxe régionale'],
            'tf24.prefill.sources.payroll_municipal_surtax' => ['Paghe: addizionale comunale', 'Payroll: municipal surtax', 'Lohn: Gemeindezuschlag', 'Paie : surtaxe communale'],
            'tf24.prefill.sources.payroll_inps' => ['Paghe: contributi INPS', 'Payroll: INPS contributions', 'Lohn: INPS-Beiträge', 'Paie : cotisations INPS'],
            'tf24.prefill.sources.manual' => ['Manuale', 'Manual', 'Manuell', 'Manuel'],
            'tf24.ravvedimento.title' => ['Ravvedimento operoso', 'Ravvedimento operoso', 'Ravvedimento operoso', 'Ravvedimento operoso'],
            'tf24.ravvedimento.hint' => ['Calcola sanzione ridotta e interessi legali di un versamento tardivo. Le percentuali sono indicative: verificale con il consulente fiscale.', 'Computes the reduced penalty and legal interest of a late payment. The percentages are indicative: check them with your tax advisor.', 'Berechnet die reduzierte Strafe und die gesetzlichen Zinsen einer verspäteten Zahlung. Die Prozentsätze sind indikativ: Prüfe sie mit deinem Steuerberater.', 'Calcule la pénalité réduite et les intérêts légaux d\'un paiement tardif. Les pourcentages sont indicatifs : vérifie-les avec ton conseiller fiscal.'],
            'tf24.ravvedimento.amount' => ['Imposta dovuta', 'Tax due', 'Geschuldete Steuer', 'Impôt dû'],
            'tf24.ravvedimento.dueDate' => ['Scadenza originaria', 'Original due date', 'Ursprüngliche Fälligkeit', 'Échéance initiale'],
            'tf24.ravvedimento.paymentDate' => ['Data del versamento', 'Payment date', 'Zahlungsdatum', 'Date de paiement'],
            'tf24.ravvedimento.rate' => ['Tasso interesse legale %', 'Legal interest rate %', 'Gesetzlicher Zinssatz %', 'Taux d\'intérêt légal %'],
            'tf24.ravvedimento.compute' => ['Calcola', 'Compute', 'Berechnen', 'Calculer'],
            'tf24.ravvedimento.kind' => ['Tipo', 'Kind', 'Art', 'Type'],
            'tf24.ravvedimento.notLate' => ['Il versamento non è in ritardo: nessuna sanzione né interessi.', 'The payment is not late: no penalty or interest.', 'Die Zahlung ist nicht verspätet: keine Strafe und keine Zinsen.', 'Le paiement n\'est pas en retard : ni pénalité ni intérêts.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function f24Workflow(): array
    {
        return [
            'tf24.actions.validateEntratel' => ['Verifica formale Entratel', 'Entratel formal check', 'Formelle Entratel-Prüfung', 'Contrôle formel Entratel'],
            'tf24.actions.exportEntratel' => ['Esporta flusso Entratel', 'Export Entratel flow', 'Entratel-Datei exportieren', 'Exporter le flux Entratel'],
            'tf24.actions.downloadFlow' => ['Scarica flusso', 'Download flow', 'Datei herunterladen', 'Télécharger le flux'],
            'tf24.actions.submit' => ['Segna come inviato', 'Mark as submitted', 'Als übermittelt markieren', 'Marquer comme transmis'],
            'tf24.actions.quietanza' => ['Registra quietanza', 'Record quietanza', 'Quittung erfassen', 'Enregistrer la quittance'],
            'tf24.actions.reject' => ['Segna come respinto', 'Mark as rejected', 'Als zurückgewiesen markieren', 'Marquer comme rejeté'],
            'tf24.actions.reopen' => ['Riapri in bozza', 'Reopen as draft', 'Als Entwurf wieder öffnen', 'Rouvrir en brouillon'],
            'tf24.actions.downloadReceipt' => ['Scarica ricevuta', 'Download receipt', 'Beleg herunterladen', 'Télécharger le justificatif'],
            'tf24.actions.failed' => ['Operazione non riuscita', 'The operation failed', 'Der Vorgang ist fehlgeschlagen', 'L\'opération a échoué'],
            'tf24.submit.title' => ['Invio del flusso F24', 'F24 flow submission', 'Übermittlung des F24-Datenflusses', 'Transmission du flux F24'],
            'tf24.submit.reference' => ['Riferimento del canale (facoltativo)', 'Channel reference (optional)', 'Referenz des Kanals (optional)', 'Référence du canal (facultatif)'],
            'tf24.quietanza.title' => ['Quietanza di pagamento F24', 'F24 payment quietanza', 'F24-Zahlungsquittung', 'Quittance de paiement F24'],
            'tf24.quietanza.hint' => ['Confermando, vengono generate le scritture di prima nota: chiusura dei debiti tributari e previdenziali, storno dei crediti compensati e uscita di banca.', 'On confirmation the journal entries are posted: tax and social security liabilities are closed, compensated credits offset and the bank outflow booked.', 'Mit der Bestätigung werden die Buchungen erzeugt: Steuer- und Sozialversicherungsschulden werden geschlossen, verrechnete Guthaben ausgebucht und der Bankabgang erfasst.', 'À la confirmation, les écritures sont générées : dettes fiscales et sociales soldées, crédits compensés extournés et sortie de banque comptabilisée.'],
            'tf24.quietanza.date' => ['Data di pagamento', 'Payment date', 'Zahlungsdatum', 'Date de paiement'],
            'tf24.quietanza.protocol' => ['Protocollo telematico', 'Telematic protocol', 'Telematisches Protokoll', 'Protocole télématique'],
            'tf24.quietanza.bankReference' => ['Riferimento addebito banca', 'Bank debit reference', 'Referenz der Bankbelastung', 'Référence du débit bancaire'],
            'tf24.quietanza.receipt' => ['Ricevuta (PDF o XML)', 'Receipt (PDF or XML)', 'Beleg (PDF oder XML)', 'Justificatif (PDF ou XML)'],
            'tf24.quietanza.confirm' => ['Conferma e contabilizza', 'Confirm and post', 'Bestätigen und buchen', 'Confirmer et comptabiliser'],
            'tf24.quietanza.settledAt' => ['Contabilizzata il', 'Posted on', 'Gebucht am', 'Comptabilisée le'],
            'tf24.quietanza.journal' => ['Scrittura di pagamento', 'Payment journal entry', 'Zahlungsbuchung', 'Écriture de paiement'],
            'tf24.quietanza.compensationJournal' => ['Scrittura di compensazione', 'Compensation journal entry', 'Verrechnungsbuchung', 'Écriture de compensation'],
            'tf24.reject.title' => ['Rifiuto del flusso F24', 'F24 flow rejection', 'Zurückweisung des F24-Datenflusses', 'Rejet du flux F24'],
            'tf24.reject.reason' => ['Motivo indicato dal canale o dalla banca', 'Reason given by the channel or the bank', 'Vom Kanal oder der Bank genannter Grund', 'Motif indiqué par le canal ou la banque'],
            'tf24.rejected.title' => ['Flusso respinto', 'Flow rejected', 'Datenfluss zurückgewiesen', 'Flux rejeté'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function credit(): array
    {
        return [
            'tf24.credits.title' => ['Registro crediti per compensazione', 'Credit register for compensation', 'Guthabenregister für die Verrechnung', 'Registre des crédits à compenser'],
            'tf24.credits.available' => ['Importo disponibile', 'Available amount', 'Verfügbarer Betrag', 'Montant disponible'],
            'tf24.credits.used' => ['Utilizzato', 'Used', 'Verwendet', 'Utilisé'],
            'tf24.credits.remaining' => ['Residuo', 'Remaining', 'Rest', 'Solde'],
            'tf24.credits.origin' => ['Origine del credito', 'Origin of the credit', 'Herkunft des Guthabens', 'Origine du crédit'],
            'tsct.payables.load' => ['Carica fatture fornitori aperte', 'Load open supplier invoices', 'Offene Lieferantenrechnungen laden', 'Charger les factures fournisseurs ouvertes'],
            'tsct.payables.invoice' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'tsct.payables.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'tsct.payables.dueDate' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'tsct.payables.amount' => ['Residuo da pagare', 'Open amount', 'Offener Betrag', 'Montant ouvert'],
            'tsct.payables.noIban' => ['IBAN mancante', 'IBAN missing', 'IBAN fehlt', 'IBAN manquant'],
            'tsct.payables.addSelected' => ['Aggiungi ai pagamenti', 'Add to the payments', 'Zu den Zahlungen hinzufügen', 'Ajouter aux paiements'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function mandates(): array
    {
        return [
            'tsdd.nav.mandates' => ['Mandati SDD', 'SDD mandates', 'SDD-Mandate', 'Mandats SDD'],
            'tsdd.nav.collections' => ['Incassi SDD', 'SDD collections', 'SDD-Einzüge', 'Encaissements SDD'],
            'tsdd.status.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'tsdd.status.suspended' => ['Sospeso', 'Suspended', 'Gesperrt', 'Suspendu'],
            'tsdd.status.revoked' => ['Revocato', 'Revoked', 'Widerrufen', 'Révoqué'],
            'tsdd.status.expired' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
            'tsdd.filter.status' => ['Filtra per stato', 'Filter by status', 'Nach Status filtern', 'Filtrer par statut'],
            'tsdd.filter.scheme' => ['Filtra per schema', 'Filter by scheme', 'Nach Schema filtern', 'Filtrer par schéma'],
            'tsdd.mandates.title' => ['Mandati di addebito diretto SEPA', 'SEPA Direct Debit mandates', 'SEPA-Lastschriftmandate', 'Mandats de prélèvement SEPA'],
            'tsdd.mandates.new' => ['Nuovo mandato', 'New mandate', 'Neues Mandat', 'Nouveau mandat'],
            'tsdd.mandates.expire' => ['Scadenza mandati inutilizzati', 'Expire unused mandates', 'Ungenutzte Mandate ablaufen lassen', 'Expirer les mandats inutilisés'],
            'tsdd.mandates.expired' => ['Mandati scaduti', 'Expired mandates', 'Abgelaufene Mandate', 'Mandats expirés'],
            'tsdd.mandate.detail' => ['Dettaglio mandato', 'Mandate detail', 'Mandatsdetail', 'Détail du mandat'],
            'tsdd.mandate.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'tsdd.mandate.reference' => ['Riferimento mandato (RUM)', 'Mandate reference (RUM)', 'Mandatsreferenz (RUM)', 'Référence du mandat (RUM)'],
            'tsdd.mandate.scheme' => ['Schema', 'Scheme', 'Schema', 'Schéma'],
            'tsdd.mandate.sequenceMode' => ['Tipo di mandato', 'Mandate type', 'Mandatsart', 'Type de mandat'],
            'tsdd.mandate.recurrent' => ['Ricorrente', 'Recurrent', 'Wiederkehrend', 'Récurrent'],
            'tsdd.mandate.oneOff' => ['Singolo incasso', 'One-off', 'Einmalig', 'Ponctuel'],
            'tsdd.mandate.signatureDate' => ['Data di sottoscrizione', 'Signature date', 'Unterschriftsdatum', 'Date de signature'],
            'tsdd.mandate.validUntil' => ['Valido fino al', 'Valid until', 'Gültig bis', 'Valide jusqu\'au'],
            'tsdd.mandate.debtor' => ['Debitore', 'Debtor', 'Schuldner', 'Débiteur'],
            'tsdd.mandate.creditorId' => ['Identificativo creditore (CID)', 'Creditor identifier (CID)', 'Gläubiger-ID (CID)', 'Identifiant créancier (CID)'],
            'tsdd.mandate.noticeDays' => ['Giorni di preavviso', 'Notice days', 'Tage Vorabinformation', 'Jours de préavis'],
            'tsdd.mandate.bankAccount' => ['Conto di incasso', 'Collection account', 'Einzugskonto', 'Compte d\'encaissement'],
            'tsdd.mandate.nextSequence' => ['Prossima sequenza', 'Next sequence', 'Nächste Sequenz', 'Prochaine séquence'],
            'tsdd.mandate.collections' => ['Incassi presentati', 'Collections submitted', 'Eingereichte Einzüge', 'Encaissements présentés'],
            'tsdd.mandate.sedaStatus' => ['Allineamento SEDA', 'SEDA alignment', 'SEDA-Abgleich', 'Alignement SEDA'],
            'tsdd.mandate.previous' => ['Valori precedenti', 'Previous values', 'Vorherige Werte', 'Valeurs précédentes'],
            'tsdd.mandate.revocationReason' => ['Motivo della revoca', 'Revocation reason', 'Widerrufsgrund', 'Motif de la révocation'],
            'tsdd.actions.amend' => ['Modifica mandato', 'Amend mandate', 'Mandat ändern', 'Modifier le mandat'],
            'tsdd.actions.amendHint' => ['Una modifica di IBAN o riferimento va riallineata con la banca del debitore (SEDA).', 'A change of IBAN or reference must be aligned again with the debtor bank (SEDA).', 'Eine Änderung von IBAN oder Referenz muss erneut mit der Schuldnerbank abgeglichen werden (SEDA).', 'Un changement d\'IBAN ou de référence doit être aligné à nouveau avec la banque du débiteur (SEDA).'],
            'tsdd.actions.suspend' => ['Sospendi', 'Suspend', 'Sperren', 'Suspendre'],
            'tsdd.actions.reactivate' => ['Riattiva', 'Reactivate', 'Reaktivieren', 'Réactiver'],
            'tsdd.actions.revoke' => ['Revoca', 'Revoke', 'Widerrufen', 'Révoquer'],
            'tsdd.actions.reason' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'tsdd.actions.attachDocument' => ['Allega mandato firmato', 'Attach signed mandate', 'Unterzeichnetes Mandat anhängen', 'Joindre le mandat signé'],
            'tsdd.actions.downloadDocument' => ['Scarica mandato firmato', 'Download signed mandate', 'Unterzeichnetes Mandat herunterladen', 'Télécharger le mandat signé'],
            'tsdd.log.title' => ['Registro dei consensi (non modificabile)', 'Consent log (immutable)', 'Einwilligungsprotokoll (unveränderlich)', 'Journal des consentements (immuable)'],
            'tsdd.log.when' => ['Quando', 'When', 'Wann', 'Quand'],
            'tsdd.log.event' => ['Evento', 'Event', 'Ereignis', 'Événement'],
            'tsdd.log.detail' => ['Dettaglio', 'Detail', 'Detail', 'Détail'],
            'tsdd.log.events.consent' => ['Consenso e sottoscrizione', 'Consent and signature', 'Einwilligung und Unterschrift', 'Consentement et signature'],
            'tsdd.log.events.amended' => ['Modifica del mandato', 'Mandate amended', 'Mandat geändert', 'Mandat modifié'],
            'tsdd.log.events.suspended' => ['Sospensione', 'Suspension', 'Sperrung', 'Suspension'],
            'tsdd.log.events.reactivated' => ['Riattivazione', 'Reactivation', 'Reaktivierung', 'Réactivation'],
            'tsdd.log.events.revoked' => ['Revoca', 'Revocation', 'Widerruf', 'Révocation'],
            'tsdd.log.events.expired' => ['Scadenza', 'Expiry', 'Ablauf', 'Expiration'],
            'tsdd.log.events.document_attached' => ['Documento allegato', 'Document attached', 'Dokument angehängt', 'Document joint'],
            'tsdd.log.events.seda_sent' => ['Richiesta SEDA inviata', 'SEDA request sent', 'SEDA-Anfrage gesendet', 'Demande SEDA envoyée'],
            'tsdd.log.events.seda_response' => ['Risposta SEDA', 'SEDA response', 'SEDA-Antwort', 'Réponse SEDA'],
            'tsdd.log.events.first_collection' => ['Primo incasso presentato', 'First collection submitted', 'Erster Einzug eingereicht', 'Premier encaissement présenté'],
            'tsdd.log.events.returned' => ['Insoluto o storno', 'Unpaid or returned', 'Rückläufer oder Storno', 'Impayé ou retour'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function seda(): array
    {
        return [
            'tsdd.seda.title' => ['Allineamento elettronico SEDA', 'SEDA electronic alignment', 'Elektronischer SEDA-Abgleich', 'Alignement électronique SEDA'],
            'tsdd.seda.status.not_sent' => ['Non inviato', 'Not sent', 'Nicht gesendet', 'Non envoyé'],
            'tsdd.seda.status.pending' => ['In attesa della banca', 'Waiting for the bank', 'Wartet auf die Bank', 'En attente de la banque'],
            'tsdd.seda.status.confirmed' => ['Confermato', 'Confirmed', 'Bestätigt', 'Confirmé'],
            'tsdd.seda.status.rejected' => ['Respinto', 'Rejected', 'Abgelehnt', 'Rejeté'],
            'tsdd.seda.request.activation' => ['Richiedi attivazione', 'Request activation', 'Aktivierung anfordern', 'Demander l\'activation'],
            'tsdd.seda.request.modification' => ['Richiedi modifica', 'Request modification', 'Änderung anfordern', 'Demander la modification'],
            'tsdd.seda.request.cancellation' => ['Richiedi cancellazione', 'Request cancellation', 'Löschung anfordern', 'Demander l\'annulation'],
            'tsdd.seda.import' => ['Importa risposte della banca', 'Import bank responses', 'Antworten der Bank importieren', 'Importer les réponses de la banque'],
            'tsdd.seda.reference' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'tsdd.seda.typeLabel' => ['Tipo', 'Type', 'Art', 'Type'],
            'tsdd.seda.directionLabel' => ['Direzione', 'Direction', 'Richtung', 'Sens'],
            'tsdd.seda.type.activation' => ['Attivazione', 'Activation', 'Aktivierung', 'Activation'],
            'tsdd.seda.type.modification' => ['Modifica', 'Modification', 'Änderung', 'Modification'],
            'tsdd.seda.type.cancellation' => ['Cancellazione', 'Cancellation', 'Löschung', 'Annulation'],
            'tsdd.seda.type.response' => ['Risposta', 'Response', 'Antwort', 'Réponse'],
            'tsdd.seda.direction.outbound' => ['Inviato', 'Outgoing', 'Ausgehend', 'Sortant'],
            'tsdd.seda.direction.inbound' => ['Ricevuto', 'Incoming', 'Eingehend', 'Entrant'],
            'tsdd.seda.messageStatus.pending' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'tsdd.seda.messageStatus.accepted' => ['Accettato', 'Accepted', 'Akzeptiert', 'Accepté'],
            'tsdd.seda.messageStatus.rejected' => ['Respinto', 'Rejected', 'Abgelehnt', 'Rejeté'],
            'tsdd.seda.download' => ['Scarica XML', 'Download XML', 'XML herunterladen', 'Télécharger le XML'],
            'tsdd.seda.accept' => ['Registra accettazione', 'Record acceptance', 'Akzeptanz erfassen', 'Enregistrer l\'acceptation'],
            'tsdd.seda.reject' => ['Registra rifiuto', 'Record rejection', 'Ablehnung erfassen', 'Enregistrer le rejet'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function collections(): array
    {
        return [
            'tsdd.collections.title' => ['Incassi con addebito diretto SEPA', 'SEPA Direct Debit collections', 'SEPA-Lastschrifteinzüge', 'Encaissements par prélèvement SEPA'],
            'tsdd.tab.prepare' => ['Preparazione e preavvisi', 'Preparation and notices', 'Vorbereitung und Vorabinformation', 'Préparation et préavis'],
            'tsdd.tab.batches' => ['Distinte di incasso', 'Collection batches', 'Einzugssammler', 'Lots d\'encaissement'],
            'tsdd.tab.returns' => ['Insoluti e storni', 'Unpaid and returns', 'Rückläufer und Stornos', 'Impayés et retours'],
            'tsdd.prepare.load' => ['Carica scadenze incassabili', 'Load collectable receivables', 'Einziehbare Forderungen laden', 'Charger les créances encaissables'],
            'tsdd.prepare.notifyAll' => ['Invia i preavvisi mancanti', 'Send the missing notices', 'Fehlende Vorabinformationen senden', 'Envoyer les préavis manquants'],
            'tsdd.prepare.document' => ['Documento', 'Document', 'Beleg', 'Document'],
            'tsdd.prepare.dueDate' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'tsdd.prepare.amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'tsdd.prepare.notice' => ['Preavviso', 'Advance notice', 'Vorabinformation', 'Préavis'],
            'tsdd.prepare.noticeOk' => ['Valido', 'Valid', 'Gültig', 'Valide'],
            'tsdd.prepare.noticeMissing' => ['Mancante', 'Missing', 'Fehlt', 'Manquant'],
            'tsdd.prepare.sendNotice' => ['Invia preavviso', 'Send notice', 'Vorabinformation senden', 'Envoyer le préavis'],
            'tsdd.batch.bankAccount' => ['Conto di accredito', 'Credit account', 'Gutschriftkonto', 'Compte de crédit'],
            'tsdd.batch.creditorId' => ['Identificativo creditore SEPA', 'SEPA creditor identifier', 'SEPA-Gläubiger-ID', 'Identifiant créancier SEPA'],
            'tsdd.batch.cuc' => ['CUC CBI', 'CBI CUC', 'CBI-CUC', 'CUC CBI'],
            'tsdd.batch.waive' => ['Procedi senza preavviso valido', 'Proceed without a valid advance notice', 'Ohne gültige Vorabinformation fortfahren', 'Continuer sans préavis valide'],
            'tsdd.batch.waiveWarning' => ['Gli addebiti senza preavviso valido possono essere contestati dal debitore: la deroga resta registrata sulla distinta.', 'Debits without a valid advance notice can be disputed by the debtor: the waiver stays recorded on the batch.', 'Lastschriften ohne gültige Vorabinformation kann der Schuldner anfechten: Die Ausnahme bleibt im Sammler vermerkt.', 'Les prélèvements sans préavis valide peuvent être contestés par le débiteur : la dérogation reste enregistrée sur le lot.'],
            'tsdd.batch.create' => ['Crea distinta di incasso', 'Create collection batch', 'Einzugssammler erstellen', 'Créer le lot d\'encaissement'],
            'tsdd.batch.detail' => ['Dettaglio distinta', 'Batch detail', 'Sammlerdetail', 'Détail du lot'],
            'tsdd.batch.reference' => ['Riferimento distinta', 'Batch reference', 'Sammlerreferenz', 'Référence du lot'],
            'tsdd.batch.collectionDate' => ['Data di incasso', 'Collection date', 'Einzugsdatum', 'Date d\'encaissement'],
            'tsdd.batch.items' => ['Addebiti', 'Debits', 'Lastschriften', 'Prélèvements'],
            'tsdd.batch.sequence' => ['Sequenza', 'Sequence', 'Sequenz', 'Séquence'],
            'tsdd.batch.export' => ['Esporta file pain.008', 'Export pain.008 file', 'pain.008-Datei exportieren', 'Exporter le fichier pain.008'],
            'tsdd.batch.download' => ['Scarica file', 'Download file', 'Datei herunterladen', 'Télécharger le fichier'],
            'tsdd.batch.submit' => ['Segna come inviata alla banca', 'Mark as sent to the bank', 'Als an die Bank gesendet markieren', 'Marquer comme envoyé à la banque'],
            'tsdd.batch.settle' => ['Contabilizza incasso', 'Book the collection', 'Einzug buchen', 'Comptabiliser l\'encaissement'],
            'tsdd.batch.cancel' => ['Annulla distinta', 'Cancel batch', 'Sammler stornieren', 'Annuler le lot'],
            'tsdd.batch.status.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'tsdd.batch.status.exported' => ['Esportata', 'Exported', 'Exportiert', 'Exporté'],
            'tsdd.batch.status.submitted' => ['Inviata', 'Submitted', 'Eingereicht', 'Transmis'],
            'tsdd.batch.status.settled' => ['Incassata', 'Settled', 'Eingezogen', 'Encaissé'],
            'tsdd.batch.status.partially_returned' => ['Parzialmente insoluta', 'Partially returned', 'Teilweise zurückgegeben', 'Partiellement retourné'],
            'tsdd.batch.status.returned' => ['Insoluta', 'Returned', 'Zurückgegeben', 'Retourné'],
            'tsdd.batch.status.cancelled' => ['Annullata', 'Cancelled', 'Storniert', 'Annulé'],
            'tsdd.item.status.pending' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'tsdd.item.status.collected' => ['Incassato', 'Collected', 'Eingezogen', 'Encaissé'],
            'tsdd.item.status.returned' => ['Stornato', 'Returned', 'Zurückgegeben', 'Retourné'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function returns(): array
    {
        return [
            'tsdd.returns.import' => ['Importa file insoluti (pain.002)', 'Import unpaid file (pain.002)', 'Rückläuferdatei importieren (pain.002)', 'Importer le fichier d\'impayés (pain.002)'],
            'tsdd.returns.fee' => ['Commissioni della banca', 'Bank fee', 'Bankgebühr', 'Frais de la banque'],
            'tsdd.returns.processed' => ['Elaborati', 'Processed', 'Verarbeitet', 'Traités'],
            'tsdd.returns.alreadyProcessed' => ['Già elaborati', 'Already processed', 'Bereits verarbeitet', 'Déjà traités'],
            'tsdd.returns.unmatched' => ['Non riconosciuti', 'Unmatched', 'Nicht zugeordnet', 'Non rapprochés'],
            'tsdd.returns.when' => ['Elaborato il', 'Processed on', 'Verarbeitet am', 'Traité le'],
            'tsdd.returns.code' => ['Codice motivo', 'Reason code', 'Grundcode', 'Code motif'],
            'tsdd.returns.reason' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'tsdd.returns.mandateAction' => ['Effetto sul mandato', 'Effect on the mandate', 'Wirkung auf das Mandat', 'Effet sur le mandat'],
            'tsdd.returns.action.revoke' => ['Mandato revocato', 'Mandate revoked', 'Mandat widerrufen', 'Mandat révoqué'],
            'tsdd.returns.action.suspend' => ['Mandato sospeso', 'Mandate suspended', 'Mandat gesperrt', 'Mandat suspendu'],
            'tsdd.returns.record' => ['Registra insoluto', 'Record return', 'Rückläufer erfassen', 'Enregistrer l\'impayé'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function reasons(): array
    {
        return [
            'tsdd.reason.AC01' => ['Conto estinto o non corretto', 'Account closed or incorrect', 'Konto aufgelöst oder fehlerhaft', 'Compte clôturé ou incorrect'],
            'tsdd.reason.AC04' => ['Conto chiuso', 'Account closed', 'Konto geschlossen', 'Compte clôturé'],
            'tsdd.reason.AC06' => ['Conto bloccato', 'Account blocked', 'Konto gesperrt', 'Compte bloqué'],
            'tsdd.reason.AG01' => ['Nessuna riscossione autorizzata sul conto', 'No collection authorised on the account', 'Kein Einzug auf dem Konto zugelassen', 'Aucun encaissement autorisé sur le compte'],
            'tsdd.reason.AM04' => ['Fondi insufficienti', 'Insufficient funds', 'Unzureichende Deckung', 'Provision insuffisante'],
            'tsdd.reason.AM05' => ['Incasso duplicato', 'Duplicate collection', 'Doppelter Einzug', 'Encaissement en double'],
            'tsdd.reason.BE05' => ['Identificativo del creditore errato', 'Wrong creditor identifier', 'Falsche Gläubiger-ID', 'Identifiant créancier erroné'],
            'tsdd.reason.FF01' => ['Formato non valido', 'Invalid format', 'Ungültiges Format', 'Format invalide'],
            'tsdd.reason.MD01' => ['Mandato inesistente o non valido', 'Mandate does not exist or is not valid', 'Mandat nicht vorhanden oder ungültig', 'Mandat inexistant ou non valide'],
            'tsdd.reason.MD02' => ['Dati del mandato mancanti o errati', 'Mandate data missing or incorrect', 'Mandatsdaten fehlen oder sind falsch', 'Données du mandat manquantes ou erronées'],
            'tsdd.reason.MD06' => ['Rimborso richiesto dal debitore', 'Refund requested by the debtor', 'Vom Schuldner angeforderte Rückerstattung', 'Remboursement demandé par le débiteur'],
            'tsdd.reason.MD07' => ['Debitore deceduto', 'Debtor deceased', 'Schuldner verstorben', 'Débiteur décédé'],
            'tsdd.reason.MS02' => ['Motivo non specificato dal debitore', 'Reason not specified by the debtor', 'Vom Schuldner nicht angegebener Grund', 'Motif non précisé par le débiteur'],
            'tsdd.reason.MS03' => ['Motivo non specificato dalla banca', 'Reason not specified by the bank', 'Von der Bank nicht angegebener Grund', 'Motif non précisé par la banque'],
            'tsdd.reason.RC01' => ['Identificativo della banca errato', 'Bank identifier incorrect', 'Bankkennung fehlerhaft', 'Identifiant de banque erroné'],
            'tsdd.reason.RR01' => ['Motivo regolamentare: conto o identificazione del debitore mancanti', 'Regulatory reason: debtor account or identification missing', 'Regulatorischer Grund: Konto oder Identifikation des Schuldners fehlt', 'Motif réglementaire : compte ou identification du débiteur manquants'],
            'tsdd.reason.SL01' => ['Servizio specifico della banca del debitore', 'Specific service offered by the debtor bank', 'Spezifischer Dienst der Schuldnerbank', 'Service spécifique de la banque du débiteur'],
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
