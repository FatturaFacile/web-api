<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the self-billing part of the supplier portal (fatturazione per conto del fornitore, Gutschriftsverfahren):
 * agreements, billing runs, the run wizard, statuses, tooltips and the supplier area. Keys start with SELF_BILLING.
 * Each entry is [it, en, de, fr]. Legal acronyms (SDI, UID, MWST, IVA, LIVA, TD01, TD20, SAL, CF, P/IVA) stay untranslated.
 */
final class SelfBillingFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            // Back office additions (issue #453, frontend back office screens).
            'SELF_BILLING.FIELD.ACCEPTANCE_SOURCE' => ['Tipo di accettazione', 'Type of acceptance', 'Art der Zustimmung', 'Type d’acceptation'],
            'SELF_BILLING.FIELD.SDI_SENT_AT' => ['Inviato a SDI il', 'Sent to SDI on', 'An SDI gesendet am', 'Envoyé au SDI le'],
            'SELF_BILLING.LANGUAGE.IT' => ['Italiano', 'Italian', 'Italienisch', 'Italien'],
            'SELF_BILLING.LANGUAGE.DE' => ['Tedesco', 'German', 'Deutsch', 'Allemand'],
            'SELF_BILLING.LANGUAGE.FR' => ['Francese', 'French', 'Französisch', 'Français'],
            'SELF_BILLING.LANGUAGE.EN' => ['Inglese', 'English', 'Englisch', 'Anglais'],
            'SELF_BILLING.LANGUAGE_DEFAULT' => ['Lingua del fornitore', 'Language of the supplier', 'Sprache des Lieferanten', 'Langue du fournisseur'],
            'SELF_BILLING.MESSAGE.ACTION_DONE' => ['Operazione eseguita.', 'Done.', 'Vorgang ausgeführt.', 'Opération effectuée.'],
            'SELF_BILLING.MESSAGE.AGREEMENT_SAVED' => ['Accordo salvato.', 'Agreement saved.', 'Vereinbarung gespeichert.', 'Accord enregistré.'],
            'SELF_BILLING.MESSAGE.AGREEMENT_DELETED' => ['Accordo eliminato.', 'Agreement deleted.', 'Vereinbarung gelöscht.', 'Accord supprimé.'],
            'SELF_BILLING.MESSAGE.DELETE_CONFIRM' => ['Eliminare l’accordo in bozza?', 'Delete the draft agreement?', 'Entwurf der Vereinbarung löschen?', 'Supprimer l’accord en brouillon ?'],
            'SELF_BILLING.TITLE' => ['Fatturazione per conto del fornitore', 'Self-billing on behalf of the supplier', 'Gutschriftsverfahren im Namen des Lieferanten', 'Facturation pour le compte du fournisseur'],
            'SELF_BILLING.NAV.AGREEMENTS' => ['Accordi di autofatturazione', 'Self-billing agreements', 'Gutschriftsvereinbarungen', 'Conventions de facturation pour compte'],
            'SELF_BILLING.NAV.RUNS' => ['Run di fatturazione', 'Billing runs', 'Abrechnungsläufe', 'Traitements de facturation'],
            'SELF_BILLING.NAV.SOURCES' => ['Fonti da fatturare', 'Sources to bill', 'Abzurechnende Quellen', 'Sources à facturer'],
            'SELF_BILLING.PAGE_TITLE.AGREEMENTS' => ['Accordi di fatturazione per conto del fornitore', 'Self-billing agreements with suppliers', 'Gutschriftsvereinbarungen mit Lieferanten', 'Conventions de facturation pour le compte des fournisseurs'],
            'SELF_BILLING.PAGE_TITLE.AGREEMENT_DETAIL' => ['Dettaglio accordo', 'Agreement detail', 'Vereinbarung im Detail', 'Détail de la convention'],
            'SELF_BILLING.PAGE_TITLE.RUNS' => ['Run di fatturazione per conto del fornitore', 'Self-billing runs', 'Abrechnungsläufe im Namen des Lieferanten', 'Traitements de facturation pour compte'],
            'SELF_BILLING.PAGE_TITLE.RUN_DETAIL' => ['Dettaglio run', 'Run detail', 'Lauf im Detail', 'Détail du traitement'],
            'SELF_BILLING.PAGE_TITLE.SOURCES' => ['Fonti non ancora fatturate', 'Sources not billed yet', 'Noch nicht abgerechnete Quellen', 'Sources pas encore facturées'],
            'SELF_BILLING.PAGE_TITLE.NEW_RUN' => ['Nuovo run di fatturazione', 'New billing run', 'Neuer Abrechnungslauf', 'Nouveau traitement de facturation'],
            'SELF_BILLING.PAGE_TITLE.PORTAL_AGREEMENTS' => ['I miei accordi di fatturazione per conto', 'My self-billing agreements', 'Meine Gutschriftsvereinbarungen', 'Mes conventions de facturation pour compte'],
            'SELF_BILLING.PAGE_TITLE.PORTAL_DOCUMENTS' => ['Documenti emessi per mio conto', 'Documents issued on my behalf', 'In meinem Namen ausgestellte Belege', 'Documents établis pour mon compte'],

            'SELF_BILLING.AGREEMENT_STATUS.DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'SELF_BILLING.AGREEMENT_STATUS.PENDING_APPROVAL' => ['In approvazione', 'Pending approval', 'In Genehmigung', "En cours d'approbation"],
            'SELF_BILLING.AGREEMENT_STATUS.ACTIVE' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'SELF_BILLING.AGREEMENT_STATUS.SUSPENDED' => ['Sospeso', 'Suspended', 'Ausgesetzt', 'Suspendu'],
            'SELF_BILLING.AGREEMENT_STATUS.EXPIRED' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
            'SELF_BILLING.AGREEMENT_STATUS.TERMINATED' => ['Terminato', 'Terminated', 'Beendet', 'Résilié'],
            'SELF_BILLING.RUN_STATUS.DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'SELF_BILLING.RUN_STATUS.GENERATED' => ['Generato', 'Generated', 'Erzeugt', 'Généré'],
            'SELF_BILLING.RUN_STATUS.ISSUED' => ['Emesso', 'Issued', 'Ausgestellt', 'Émis'],
            'SELF_BILLING.RUN_STATUS.CANCELLED' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            'SELF_BILLING.SDI_STATUS.SENT' => ['Inviato a SDI', 'Sent to SDI', 'An SDI gesendet', 'Envoyé au SDI'],
            'SELF_BILLING.SDI_STATUS.DELIVERED' => ['Consegnato da SDI', 'Delivered by SDI', 'Vom SDI zugestellt', 'Remis par le SDI'],
            'SELF_BILLING.SDI_STATUS.ACCEPTED' => ['Accettato da SDI', 'Accepted by SDI', 'Vom SDI akzeptiert', 'Accepté par le SDI'],
            'SELF_BILLING.SDI_STATUS.REJECTED' => ['Scartato da SDI', 'Rejected by SDI', 'Vom SDI abgewiesen', 'Rejeté par le SDI'],
            'SELF_BILLING.SDI_STATUS.FAILED' => ['Trasmissione fallita', 'Transmission failed', 'Übermittlung fehlgeschlagen', 'Transmission échouée'],
            'SELF_BILLING.REGIME.IT' => ['Italia - fattura elettronica (FatturaPA)', 'Italy - electronic invoice (FatturaPA)', 'Italien - elektronische Rechnung (FatturaPA)', 'Italie - facture électronique (FatturaPA)'],
            'SELF_BILLING.REGIME.CH' => ['Svizzera - procedura di accredito (Gutschriftsverfahren)', 'Switzerland - credit procedure (Gutschriftsverfahren)', 'Schweiz - Gutschriftsverfahren', 'Suisse - procédure de note de crédit (Gutschriftsverfahren)'],
            'SELF_BILLING.DOCUMENT_TYPE.TD01' => ['TD01 - Fattura', 'TD01 - Invoice', 'TD01 - Rechnung', 'TD01 - Facture'],
            'SELF_BILLING.DOCUMENT_TYPE.TD20' => ['TD20 - Autofattura per regolarizzazione e integrazione', 'TD20 - Self-invoice for regularisation and integration', 'TD20 - Eigenrechnung zur Regularisierung und Ergänzung', 'TD20 - Autofacture de régularisation et d\'intégration'],
            'SELF_BILLING.SOURCE_TYPE.RECEIPTS' => ['Ricevimenti merci approvati', 'Approved goods receipts', 'Genehmigte Wareneingänge', 'Réceptions de marchandises approuvées'],
            'SELF_BILLING.SOURCE_TYPE.SAL' => ['Stati avanzamento lavori (SAL) certificati', 'Certified work progress statements (SAL)', 'Bestätigte Baufortschrittsabrechnungen (SAL)', "États d'avancement des travaux (SAL) certifiés"],
            'SELF_BILLING.FREQUENCY.MANUAL' => ['Solo su richiesta', 'On demand only', 'Nur auf Abruf', 'Sur demande uniquement'],
            'SELF_BILLING.FREQUENCY.WEEKLY' => ['Settimanale', 'Weekly', 'Wöchentlich', 'Hebdomadaire'],
            'SELF_BILLING.FREQUENCY.MONTHLY' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuelle'],
            'SELF_BILLING.FREQUENCY.QUARTERLY' => ['Trimestrale', 'Quarterly', 'Vierteljährlich', 'Trimestrielle'],
            'SELF_BILLING.TRIGGER.MANUAL' => ['Manuale', 'Manual', 'Manuell', 'Manuel'],
            'SELF_BILLING.TRIGGER.SCHEDULED' => ['Pianificato', 'Scheduled', 'Geplant', 'Planifié'],
            'SELF_BILLING.ACCEPTANCE_SOURCE.MANUAL' => ['Documento firmato', 'Signed document', 'Unterzeichnetes Dokument', 'Document signé'],
            'SELF_BILLING.ACCEPTANCE_SOURCE.PORTAL' => ['Accettazione elettronica sul portale', 'Electronic acceptance on the portal', 'Elektronische Zustimmung im Portal', 'Acceptation électronique sur le portail'],
            'SELF_BILLING.ACTOR_TYPE.USER' => ['Utente', 'User', 'Benutzer', 'Utilisateur'],
            'SELF_BILLING.ACTOR_TYPE.SUPPLIER' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'SELF_BILLING.ACTOR_TYPE.SYSTEM' => ['Sistema', 'System', 'System', 'Système'],

            'SELF_BILLING.EVENT.AGREEMENT_CREATED' => ['Accordo creato', 'Agreement created', 'Vereinbarung erstellt', 'Convention créée'],
            'SELF_BILLING.EVENT.AGREEMENT_UPDATED' => ['Accordo modificato', 'Agreement updated', 'Vereinbarung geändert', 'Convention modifiée'],
            'SELF_BILLING.EVENT.AGREEMENT_DELETED' => ['Accordo eliminato', 'Agreement deleted', 'Vereinbarung gelöscht', 'Convention supprimée'],
            'SELF_BILLING.EVENT.AGREEMENT_SUBMITTED' => ['Accordo inviato in approvazione', 'Agreement submitted for approval', 'Vereinbarung zur Genehmigung eingereicht', "Convention soumise à l'approbation"],
            'SELF_BILLING.EVENT.AGREEMENT_APPROVED' => ['Accordo approvato', 'Agreement approved', 'Vereinbarung genehmigt', 'Convention approuvée'],
            'SELF_BILLING.EVENT.AGREEMENT_REJECTED' => ['Accordo respinto', 'Agreement rejected', 'Vereinbarung abgelehnt', 'Convention rejetée'],
            'SELF_BILLING.EVENT.AGREEMENT_SUSPENDED' => ['Accordo sospeso', 'Agreement suspended', 'Vereinbarung ausgesetzt', 'Convention suspendue'],
            'SELF_BILLING.EVENT.AGREEMENT_RESUMED' => ['Accordo riattivato', 'Agreement resumed', 'Vereinbarung wieder aktiviert', 'Convention réactivée'],
            'SELF_BILLING.EVENT.AGREEMENT_TERMINATED' => ['Accordo terminato', 'Agreement terminated', 'Vereinbarung beendet', 'Convention résiliée'],
            'SELF_BILLING.EVENT.AGREEMENT_EXPIRED' => ['Accordo scaduto', 'Agreement expired', 'Vereinbarung abgelaufen', 'Convention expirée'],
            'SELF_BILLING.EVENT.ACCEPTANCE_RECORDED' => ['Accettazione del fornitore registrata', 'Supplier acceptance recorded', 'Zustimmung des Lieferanten erfasst', 'Acceptation du fournisseur enregistrée'],
            'SELF_BILLING.EVENT.ACCEPTANCE_ELECTRONIC' => ['Accettazione elettronica del fornitore', 'Electronic acceptance by the supplier', 'Elektronische Zustimmung des Lieferanten', 'Acceptation électronique du fournisseur'],
            'SELF_BILLING.EVENT.RUN_CREATED' => ['Run creato', 'Run created', 'Lauf erstellt', 'Traitement créé'],
            'SELF_BILLING.EVENT.RUN_GENERATED' => ['Documento generato', 'Document generated', 'Beleg erzeugt', 'Document généré'],
            'SELF_BILLING.EVENT.RUN_REGENERATED' => ['Documento rigenerato', 'Document regenerated', 'Beleg neu erzeugt', 'Document régénéré'],
            'SELF_BILLING.EVENT.RUN_ISSUED' => ['Documento emesso', 'Document issued', 'Beleg ausgestellt', 'Document émis'],
            'SELF_BILLING.EVENT.RUN_CANCELLED' => ['Run annullato', 'Run cancelled', 'Lauf storniert', 'Traitement annulé'],
            'SELF_BILLING.EVENT.SDI_FAILED' => ['Trasmissione a SDI fallita', 'Transmission to SDI failed', 'Übermittlung an SDI fehlgeschlagen', 'Transmission au SDI échouée'],
            'SELF_BILLING.EVENT.SDI_DELIVERED' => ['Consegna SDI registrata', 'SDI delivery recorded', 'SDI-Zustellung erfasst', 'Remise SDI enregistrée'],
            'SELF_BILLING.EVENT.SDI_ACCEPTED' => ['Accettazione SDI registrata', 'SDI acceptance recorded', 'SDI-Akzeptanz erfasst', 'Acceptation SDI enregistrée'],
            'SELF_BILLING.EVENT.SDI_REJECTED' => ['Scarto SDI registrato', 'SDI rejection recorded', 'SDI-Abweisung erfasst', 'Rejet SDI enregistré'],

            'SELF_BILLING.FIELD.SUPPLIER' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'SELF_BILLING.FIELD.AGREEMENT_NUMBER' => ['Numero accordo', 'Agreement number', 'Vereinbarungsnummer', 'Numéro de convention'],
            'SELF_BILLING.FIELD.FISCAL_REGIME' => ['Procedura fiscale', 'Fiscal procedure', 'Steuerverfahren', 'Procédure fiscale'],
            'SELF_BILLING.FIELD.DOCUMENT_TYPE' => ['Tipo documento', 'Document type', 'Dokumenttyp', 'Type de document'],
            'SELF_BILLING.FIELD.SOURCE_TYPE' => ['Fonte da fatturare', 'Billed source', 'Abzurechnende Quelle', 'Source facturée'],
            'SELF_BILLING.FIELD.FREQUENCY' => ['Frequenza di fatturazione', 'Billing frequency', 'Abrechnungshäufigkeit', 'Fréquence de facturation'],
            'SELF_BILLING.FIELD.EFFECTIVE_FROM' => ['Valido dal', 'Valid from', 'Gültig ab', 'Valable dès le'],
            'SELF_BILLING.FIELD.EFFECTIVE_TO' => ['Valido fino al', 'Valid until', 'Gültig bis', "Valable jusqu'au"],
            'SELF_BILLING.FIELD.SERIES_PREFIX' => ['Prefisso di numerazione', 'Numbering prefix', 'Nummernpräfix', 'Préfixe de numérotation'],
            'SELF_BILLING.FIELD.SERIES_START_NUMBER' => ['Primo numero della serie', 'First number of the series', 'Erste Nummer der Serie', 'Premier numéro de la série'],
            'SELF_BILLING.FIELD.SERIES_NEXT_NUMBER' => ['Prossimo numero', 'Next number', 'Nächste Nummer', 'Prochain numéro'],
            'SELF_BILLING.FIELD.SERIES_YEARLY_RESET' => ['Riparti da 1 ogni anno', 'Restart at 1 every year', 'Jährlich bei 1 beginnen', 'Recommencer à 1 chaque année'],
            'SELF_BILLING.FIELD.SERIES_PADDING' => ['Cifre del progressivo', 'Digits of the sequence', 'Stellen der Laufnummer', 'Chiffres du numéro séquentiel'],
            'SELF_BILLING.FIELD.CURRENCY' => ['Valuta', 'Currency', 'Währung', 'Monnaie'],
            'SELF_BILLING.FIELD.DOCUMENT_LANGUAGE' => ['Lingua dei documenti', 'Document language', 'Belegsprache', 'Langue des documents'],
            'SELF_BILLING.FIELD.SUPPLIER_FISCAL_REGIME' => ['Regime fiscale del fornitore', 'Fiscal regime of the supplier', 'Steuerregime des Lieferanten', 'Régime fiscal du fournisseur'],
            'SELF_BILLING.FIELD.DEFAULT_VAT_RATE' => ['Aliquota IVA predefinita', 'Default VAT rate', 'Standard-MWST-Satz', 'Taux de TVA par défaut'],
            'SELF_BILLING.FIELD.DEFAULT_VAT_NATURE' => ['Natura IVA predefinita', 'Default VAT nature', 'Standard-MWST-Natur', 'Nature de TVA par défaut'],
            'SELF_BILLING.FIELD.VAT_LEGAL_REFERENCE' => ['Riferimento normativo', 'Legal reference', 'Rechtsgrundlage', 'Référence légale'],
            'SELF_BILLING.FIELD.PAYMENT_TERMS_DAYS' => ['Giorni di pagamento', 'Payment days', 'Zahlungsfrist in Tagen', 'Jours de paiement'],
            'SELF_BILLING.FIELD.PAYMENT_TERMS_CODE' => ['Codice condizioni di pagamento', 'Payment terms code', 'Zahlungsbedingungscode', 'Code des conditions de paiement'],
            'SELF_BILLING.FIELD.NOTES' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'SELF_BILLING.FIELD.ACCEPTANCE_SIGNED_ON' => ['Data di firma', 'Date signed', 'Datum der Unterzeichnung', 'Date de signature'],
            'SELF_BILLING.FIELD.ACCEPTANCE_REFERENCE' => ['Riferimento della firma', 'Signature reference', 'Referenz der Unterzeichnung', 'Référence de la signature'],
            'SELF_BILLING.FIELD.ACCEPTANCE_DOCUMENT' => ['Documento firmato (PDF, JPG, PNG)', 'Signed document (PDF, JPG, PNG)', 'Unterzeichnetes Dokument (PDF, JPG, PNG)', 'Document signé (PDF, JPG, PNG)'],
            'SELF_BILLING.FIELD.ACCEPTED_AT' => ['Accettato il', 'Accepted on', 'Angenommen am', 'Accepté le'],
            'SELF_BILLING.FIELD.ACCEPTED_IP' => ['Indirizzo IP di accettazione', 'IP address of the acceptance', 'IP-Adresse der Zustimmung', "Adresse IP de l'acceptation"],
            'SELF_BILLING.FIELD.REASON' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'SELF_BILLING.FIELD.PERIOD_FROM' => ['Periodo dal', 'Period from', 'Zeitraum von', 'Période du'],
            'SELF_BILLING.FIELD.PERIOD_TO' => ['Periodo al', 'Period to', 'Zeitraum bis', "Période jusqu'au"],
            'SELF_BILLING.FIELD.DOCUMENT_NUMBER' => ['Numero documento', 'Document number', 'Belegnummer', 'Numéro du document'],
            'SELF_BILLING.FIELD.DOCUMENT_DATE' => ['Data documento', 'Document date', 'Belegdatum', 'Date du document'],
            'SELF_BILLING.FIELD.TOTAL_NET' => ['Totale netto', 'Total net', 'Total netto', 'Total net'],
            'SELF_BILLING.FIELD.TOTAL_TAX' => ['Totale IVA', 'Total VAT', 'Total MWST', 'Total TVA'],
            'SELF_BILLING.FIELD.TOTAL_GROSS' => ['Totale documento', 'Document total', 'Belegtotal', 'Total du document'],
            'SELF_BILLING.FIELD.VAT_RATE' => ['Aliquota IVA', 'VAT rate', 'MWST-Satz', 'Taux de TVA'],
            'SELF_BILLING.FIELD.VAT_NATURE' => ['Natura IVA', 'VAT nature', 'MWST-Natur', 'Nature de TVA'],
            'SELF_BILLING.FIELD.TAXABLE' => ['Imponibile', 'Taxable amount', 'Steuerbarer Betrag', 'Montant imposable'],
            'SELF_BILLING.FIELD.TAX' => ['Imposta', 'Tax', 'Steuer', 'Taxe'],
            'SELF_BILLING.FIELD.QUANTITY' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'SELF_BILLING.FIELD.UOM' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'SELF_BILLING.FIELD.UNIT_PRICE' => ['Prezzo unitario', 'Unit price', 'Einzelpreis', 'Prix unitaire'],
            'SELF_BILLING.FIELD.NET_AMOUNT' => ['Importo netto', 'Net amount', 'Nettobetrag', 'Montant net'],
            'SELF_BILLING.FIELD.DESCRIPTION' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'SELF_BILLING.FIELD.REFERENCE' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'SELF_BILLING.FIELD.PERFORMANCE_DATE' => ['Data della prestazione', 'Performance date', 'Leistungsdatum', 'Date de la prestation'],
            'SELF_BILLING.FIELD.PAYMENT_REFERENCE' => ['Riferimento di pagamento', 'Payment reference', 'Zahlungsreferenz', 'Référence de paiement'],
            'SELF_BILLING.FIELD.PAYMENT_DUE_DATE' => ['Scadenza pagamento', 'Payment due date', 'Zahlungsfälligkeit', 'Échéance de paiement'],
            'SELF_BILLING.FIELD.SDI_FILE_NAME' => ['File SDI', 'SDI file', 'SDI-Datei', 'Fichier SDI'],
            'SELF_BILLING.FIELD.SDI_STATUS' => ['Stato SDI', 'SDI status', 'SDI-Status', 'Statut SDI'],
            'SELF_BILLING.FIELD.SDI_ERROR' => ['Errore SDI', 'SDI error', 'SDI-Fehler', 'Erreur SDI'],
            'SELF_BILLING.FIELD.OUTCOME' => ['Esito', 'Outcome', 'Ergebnis', 'Résultat'],
            'SELF_BILLING.FIELD.MESSAGE' => ['Messaggio', 'Message', 'Meldung', 'Message'],
            'SELF_BILLING.FIELD.LAST_RUN' => ['Ultimo run', 'Last run', 'Letzter Lauf', 'Dernier traitement'],
            'SELF_BILLING.FIELD.NEXT_RUN' => ['Prossimo run', 'Next run', 'Nächster Lauf', 'Prochain traitement'],
            'SELF_BILLING.FIELD.CREATED_BY' => ['Creato da', 'Created by', 'Erstellt von', 'Créé par'],
            'SELF_BILLING.FIELD.GENERATE_NOW' => ['Genera subito il documento', 'Generate the document now', 'Beleg sofort erzeugen', 'Générer le document maintenant'],
            'SELF_BILLING.FIELD.SELECT_SOURCES' => ['Fatturare solo le fonti selezionate', 'Bill only the selected sources', 'Nur die gewählten Quellen abrechnen', 'Facturer uniquement les sources choisies'],

            'SELF_BILLING.ACTION.CREATE_AGREEMENT' => ['Nuovo accordo', 'New agreement', 'Neue Vereinbarung', 'Nouvelle convention'],
            'SELF_BILLING.ACTION.EDIT' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'SELF_BILLING.ACTION.DELETE' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'SELF_BILLING.ACTION.SUBMIT' => ['Invia in approvazione', 'Submit for approval', 'Zur Genehmigung einreichen', "Soumettre à l'approbation"],
            'SELF_BILLING.ACTION.APPROVE' => ['Approva', 'Approve', 'Genehmigen', 'Approuver'],
            'SELF_BILLING.ACTION.REJECT' => ['Respingi', 'Reject', 'Ablehnen', 'Rejeter'],
            'SELF_BILLING.ACTION.SUSPEND' => ['Sospendi', 'Suspend', 'Aussetzen', 'Suspendre'],
            'SELF_BILLING.ACTION.RESUME' => ['Riattiva', 'Resume', 'Wieder aktivieren', 'Réactiver'],
            'SELF_BILLING.ACTION.TERMINATE' => ['Termina', 'Terminate', 'Beenden', 'Résilier'],
            'SELF_BILLING.ACTION.RECORD_ACCEPTANCE' => ['Registra accettazione del fornitore', 'Record supplier acceptance', 'Zustimmung des Lieferanten erfassen', "Enregistrer l'acceptation du fournisseur"],
            'SELF_BILLING.ACTION.DOWNLOAD_ACCEPTANCE' => ['Scarica accordo firmato', 'Download signed agreement', 'Unterzeichnete Vereinbarung herunterladen', 'Télécharger la convention signée'],
            'SELF_BILLING.ACTION.ACCEPT_ONLINE' => ['Accetto la procedura', 'I accept the procedure', 'Ich stimme dem Verfahren zu', "J'accepte la procédure"],
            'SELF_BILLING.ACTION.PREVIEW' => ['Anteprima (simulazione)', 'Preview (dry run)', 'Vorschau (Simulation)', 'Aperçu (simulation)'],
            'SELF_BILLING.ACTION.CREATE_RUN' => ['Crea run', 'Create run', 'Lauf erstellen', 'Créer le traitement'],
            'SELF_BILLING.ACTION.GENERATE' => ['Genera documento', 'Generate document', 'Beleg erzeugen', 'Générer le document'],
            'SELF_BILLING.ACTION.REGENERATE' => ['Rigenera documento', 'Regenerate document', 'Beleg neu erzeugen', 'Régénérer le document'],
            'SELF_BILLING.ACTION.ISSUE' => ['Emetti', 'Issue', 'Ausstellen', 'Émettre'],
            'SELF_BILLING.ACTION.CANCEL_RUN' => ['Annulla run', 'Cancel run', 'Lauf stornieren', 'Annuler le traitement'],
            'SELF_BILLING.ACTION.RECORD_SDI_OUTCOME' => ['Registra esito SDI', 'Record SDI outcome', 'SDI-Ergebnis erfassen', 'Enregistrer le résultat SDI'],
            'SELF_BILLING.ACTION.DOWNLOAD_XML' => ['Scarica XML', 'Download XML', 'XML herunterladen', 'Télécharger le XML'],
            'SELF_BILLING.ACTION.DOWNLOAD_PDF' => ['Scarica PDF', 'Download PDF', 'PDF herunterladen', 'Télécharger le PDF'],
            'SELF_BILLING.ACTION.DOWNLOAD_JSON' => ['Scarica JSON', 'Download JSON', 'JSON herunterladen', 'Télécharger le JSON'],
            'SELF_BILLING.ACTION.HISTORY' => ['Storico', 'History', 'Verlauf', 'Historique'],
            'SELF_BILLING.ACTION.CONFIRM' => ['Conferma', 'Confirm', 'Bestätigen', 'Confirmer'],
            'SELF_BILLING.ACTION.BACK' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'SELF_BILLING.ACTION.NEXT' => ['Avanti', 'Next', 'Weiter', 'Suivant'],

            'SELF_BILLING.WIZARD.STEP_AGREEMENT' => ['Accordo e periodo', 'Agreement and period', 'Vereinbarung und Zeitraum', 'Convention et période'],
            'SELF_BILLING.WIZARD.STEP_SOURCES' => ['Fonti da fatturare', 'Sources to bill', 'Abzurechnende Quellen', 'Sources à facturer'],
            'SELF_BILLING.WIZARD.STEP_PREVIEW' => ['Anteprima e totali per aliquota', 'Preview and totals by rate', 'Vorschau und Totale je Satz', 'Aperçu et totaux par taux'],
            'SELF_BILLING.WIZARD.STEP_GENERATE' => ['Generazione del documento', 'Document generation', 'Belegerzeugung', 'Génération du document'],
            'SELF_BILLING.WIZARD.STEP_ISSUE' => ['Emissione', 'Issue', 'Ausstellung', 'Émission'],

            'SELF_BILLING.TOOLTIP.SERIES_PREFIX' => ['Fino a 8 lettere o cifre, univoco in azienda. Il numero del documento è prefisso, anno e progressivo.', 'Up to 8 letters or digits, unique in the company. The document number is prefix, year and sequence.', 'Bis zu 8 Buchstaben oder Ziffern, im Unternehmen eindeutig. Die Belegnummer besteht aus Präfix, Jahr und Laufnummer.', "Jusqu'à 8 lettres ou chiffres, unique dans l'entreprise. Le numéro du document est le préfixe, l'année et le numéro séquentiel."],
            'SELF_BILLING.TOOLTIP.SERIES_YEARLY_RESET' => ['Il progressivo riparte da 1 nel primo documento di ogni anno.', 'The sequence restarts at 1 in the first document of each year.', 'Die Laufnummer beginnt im ersten Beleg jedes Jahres bei 1.', 'Le numéro séquentiel recommence à 1 dans le premier document de chaque année.'],
            'SELF_BILLING.TOOLTIP.DOCUMENT_TYPE' => ['TD01 è la fattura ordinaria emessa per conto del fornitore; TD20 è l\'autofattura di regolarizzazione. In entrambi i casi il soggetto emittente è il cessionario/committente (CC).', 'TD01 is the ordinary invoice issued on behalf of the supplier; TD20 is the regularisation self-invoice. In both cases the issuer is the buyer (CC).', 'TD01 ist die ordentliche im Namen des Lieferanten ausgestellte Rechnung; TD20 die Eigenrechnung zur Regularisierung. In beiden Fällen ist der Aussteller der Leistungsempfänger (CC).', "TD01 est la facture ordinaire émise pour le compte du fournisseur ; TD20 est l'autofacture de régularisation. Dans les deux cas l'émetteur est le destinataire (CC)."],
            'SELF_BILLING.TOOLTIP.DEFAULT_VAT_NATURE' => ['Codice natura FatturaPA (per esempio N2.2) per le righe senza IVA.', 'FatturaPA nature code (for example N2.2) for lines without VAT.', 'FatturaPA-Natur-Code (zum Beispiel N2.2) für Zeilen ohne MWST.', 'Code nature FatturaPA (par exemple N2.2) pour les lignes sans TVA.'],
            'SELF_BILLING.TOOLTIP.MAKER_CHECKER' => ['Chi ha scritto o inviato l\'accordo non può approvarlo né respingerlo.', 'Whoever wrote or submitted the agreement cannot approve or reject it.', 'Wer die Vereinbarung verfasst oder eingereicht hat, kann sie weder genehmigen noch ablehnen.', "Celui qui a rédigé ou soumis la convention ne peut ni l'approuver ni la rejeter."],
            'SELF_BILLING.TOOLTIP.ACCEPTANCE' => ['L\'accettazione del fornitore (documento firmato o accettazione elettronica) è necessaria per approvare l\'accordo.', 'The supplier acceptance (signed document or electronic acceptance) is required to approve the agreement.', 'Die Zustimmung des Lieferanten (unterzeichnetes Dokument oder elektronische Zustimmung) ist zur Genehmigung nötig.', "L'acceptation du fournisseur (document signé ou acceptation électronique) est nécessaire pour approuver la convention."],
            'SELF_BILLING.TOOLTIP.DRY_RUN' => ['L\'anteprima non scrive nulla e non riserva le fonti.', 'The preview writes nothing and does not reserve the sources.', 'Die Vorschau schreibt nichts und reserviert keine Quellen.', "L'aperçu n'écrit rien et ne réserve pas les sources."],
            'SELF_BILLING.TOOLTIP.CANCEL_AFTER_SDI' => ['Una fattura ricevuta da SDI non si annulla: va corretta con una nota di credito.', 'An invoice received by SDI cannot be cancelled: correct it with a credit note.', 'Eine vom SDI empfangene Rechnung kann nicht storniert werden: mit einer Gutschrift korrigieren.', 'Une facture reçue par le SDI ne peut pas être annulée : la corriger par une note de crédit.'],
            'SELF_BILLING.TOOLTIP.PAYMENT_REFERENCE' => ['Riferimento QR (QRR) con QR-IBAN oppure riferimento creditore ISO 11649 (SCOR) con IBAN.', 'QR reference (QRR) with a QR-IBAN, or ISO 11649 creditor reference (SCOR) with an IBAN.', 'QR-Referenz (QRR) mit QR-IBAN oder Creditor Reference ISO 11649 (SCOR) mit IBAN.', 'Référence QR (QRR) avec un QR-IBAN, ou référence créancier ISO 11649 (SCOR) avec un IBAN.'],

            'SELF_BILLING.MESSAGE.ACCEPT_CONFIRM' => ['Dichiaro di accettare che l\'azienda emetta fatture o note di accredito per mio conto, con numerazione propria, secondo le condizioni di questo accordo.', 'I declare that I accept that the company issues invoices or credit notes on my behalf, with its own numbering, under the terms of this agreement.', 'Ich erkläre mich damit einverstanden, dass das Unternehmen im Rahmen dieser Vereinbarung in meinem Namen Rechnungen oder Gutschriften mit eigener Nummerierung ausstellt.', "Je déclare accepter que l'entreprise établisse des factures ou des notes de crédit pour mon compte, avec sa propre numérotation, selon les conditions de cette convention."],
            'SELF_BILLING.MESSAGE.ACCEPT_DONE' => ['Accettazione registrata con data, ora e indirizzo IP.', 'Acceptance recorded with date, time and IP address.', 'Zustimmung mit Datum, Uhrzeit und IP-Adresse erfasst.', 'Acceptation enregistrée avec la date, l\'heure et l\'adresse IP.'],
            'SELF_BILLING.MESSAGE.ISSUE_CONFIRM_IT' => ['Il file FatturaPA sarà trasmesso a SDI. L\'operazione non è annullabile dopo la ricezione da parte di SDI.', 'The FatturaPA file will be sent to SDI. It cannot be cancelled once SDI has received it.', 'Die FatturaPA-Datei wird an das SDI übermittelt. Nach Empfang durch das SDI kann sie nicht storniert werden.', 'Le fichier FatturaPA sera transmis au SDI. Il ne pourra plus être annulé après réception par le SDI.'],
            'SELF_BILLING.MESSAGE.ISSUE_CONFIRM_CH' => ['La nota di accredito sarà pubblicata al fornitore sul suo portale.', 'The credit note will be published to the supplier on its portal.', 'Die Gutschrift wird dem Lieferanten in seinem Portal bereitgestellt.', 'La note de crédit sera publiée pour le fournisseur sur son portail.'],
            'SELF_BILLING.MESSAGE.CANCEL_CONFIRM' => ['Annullare il run? Le fonti tornano disponibili per un nuovo run.', 'Cancel the run? Its sources become available for a new run.', 'Lauf stornieren? Die Quellen stehen für einen neuen Lauf wieder zur Verfügung.', 'Annuler le traitement ? Ses sources redeviennent disponibles pour un nouveau traitement.'],
            'SELF_BILLING.MESSAGE.EMPTY_AGREEMENTS' => ['Nessun accordo di fatturazione per conto del fornitore.', 'No self-billing agreement.', 'Keine Gutschriftsvereinbarung.', 'Aucune convention de facturation pour compte.'],
            'SELF_BILLING.MESSAGE.EMPTY_RUNS' => ['Nessun run di fatturazione.', 'No billing run.', 'Kein Abrechnungslauf.', 'Aucun traitement de facturation.'],
            'SELF_BILLING.MESSAGE.EMPTY_SOURCES' => ['Nessuna fonte approvata e non ancora fatturata nel periodo.', 'No approved, unbilled source in the period.', 'Keine genehmigte, nicht abgerechnete Quelle im Zeitraum.', 'Aucune source approuvée et non facturée sur la période.'],
            'SELF_BILLING.MESSAGE.EMPTY_DOCUMENTS' => ['Nessun documento emesso per suo conto.', 'No document issued on your behalf yet.', 'Noch kein in Ihrem Namen ausgestellter Beleg.', 'Aucun document établi pour votre compte pour le moment.'],
            'SELF_BILLING.MESSAGE.NUMBER_ASSIGNED_AT_GENERATION' => ['Il numero è assegnato alla generazione del documento.', 'The number is assigned when the document is generated.', 'Die Nummer wird bei der Belegerzeugung vergeben.', 'Le numéro est attribué à la génération du document.'],
            'SELF_BILLING.MESSAGE.ISSUED_ON_BEHALF' => ['Documento emesso per suo conto in base all\'accordo di fatturazione per conto del fornitore.', 'Document issued on your behalf under the self-billing agreement.', 'In Ihrem Namen aufgrund der Gutschriftsvereinbarung ausgestellter Beleg.', 'Document établi pour votre compte en vertu de la convention de facturation pour compte.'],

            'SELF_BILLING.VALIDATION.SERIES_PREFIX' => ['Il prefisso ha al massimo 8 lettere o cifre.', 'The prefix has up to 8 letters or digits.', 'Das Präfix hat höchstens 8 Buchstaben oder Ziffern.', 'Le préfixe comporte 8 lettres ou chiffres au plus.'],
            'SELF_BILLING.VALIDATION.DOCUMENT_TYPE_REQUIRED' => ['Scegliere TD01 o TD20.', 'Choose TD01 or TD20.', 'TD01 oder TD20 wählen.', 'Choisir TD01 ou TD20.'],
            'SELF_BILLING.VALIDATION.DEFAULT_VAT_RATE_REQUIRED' => ['Indicare l\'aliquota IVA per i SAL.', 'Enter the VAT rate for SAL.', 'MWST-Satz für SAL angeben.', 'Indiquer le taux de TVA pour les SAL.'],
            'SELF_BILLING.VALIDATION.REASON_REQUIRED' => ['Il motivo è obbligatorio.', 'The reason is required.', 'Der Grund ist erforderlich.', 'Le motif est obligatoire.'],
            'SELF_BILLING.VALIDATION.ACCEPT_REQUIRED' => ['Per proseguire occorre confermare l\'accettazione.', 'To continue you must confirm the acceptance.', 'Zum Fortfahren muss die Zustimmung bestätigt werden.', "Pour continuer, vous devez confirmer l'acceptation."],
            'SELF_BILLING.VALIDATION.PERIOD' => ['La data iniziale non può seguire quella finale.', 'The start date cannot be after the end date.', 'Das Anfangsdatum darf nicht nach dem Enddatum liegen.', 'La date de début ne peut pas être postérieure à la date de fin.'],

            'SELF_BILLING.ERROR.GENERIC' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', "L'opération a échoué."],
            'SELF_BILLING.ERROR.FORBIDDEN' => ['Il suo ruolo non consente questa operazione.', 'Your role does not allow this operation.', 'Ihre Rolle erlaubt diesen Vorgang nicht.', 'Votre rôle ne permet pas cette opération.'],
            'SELF_BILLING.ERROR.NOT_FOUND' => ['Elemento non trovato.', 'Item not found.', 'Eintrag nicht gefunden.', 'Élément introuvable.'],
            'SELF_BILLING.ERROR.DOWNLOAD_FAILED' => ['Il file non è disponibile.', 'The file is not available.', 'Die Datei ist nicht verfügbar.', "Le fichier n'est pas disponible."],
            'SELF_BILLING.ERROR.MAKER_CHECKER' => ['L\'autore o chi ha inviato l\'accordo non può approvarlo.', 'The author or submitter of the agreement cannot approve it.', 'Wer die Vereinbarung verfasst oder eingereicht hat, kann sie nicht genehmigen.', "L'auteur ou la personne qui a soumis la convention ne peut pas l'approuver."],
            'SELF_BILLING.ERROR.SOURCE_ALREADY_BILLED' => ['Una delle fonti è già stata fatturata.', 'One of the sources was already billed.', 'Eine der Quellen wurde bereits abgerechnet.', 'Une des sources a déjà été facturée.'],
            'SELF_BILLING.ERROR.CANCEL_AFTER_SDI' => ['Fattura già ricevuta da SDI: emettere una nota di credito.', 'Invoice already received by SDI: issue a credit note.', 'Rechnung vom SDI bereits empfangen: Gutschrift ausstellen.', 'Facture déjà reçue par le SDI : émettre une note de crédit.'],
            'SELF_BILLING.ERROR.NO_BILLABLE_SOURCES' => ['Nulla da fatturare nel periodo.', 'Nothing to bill in the period.', 'Im Zeitraum nichts abzurechnen.', 'Rien à facturer sur la période.'],
            'SELF_BILLING.ERROR.ACCEPTANCE_REQUIRED' => ['Manca l\'accettazione del fornitore.', 'The supplier acceptance is missing.', 'Die Zustimmung des Lieferanten fehlt.', "L'acceptation du fournisseur est manquante."],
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
