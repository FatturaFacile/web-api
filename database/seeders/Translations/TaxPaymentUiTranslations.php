<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * Labels of the Angular screens of the tax payment compliance module (Mod 165, issue 411) in it / en / de / fr: navigation (NAV.TAXPAY*), page titles
 * (PAGE_TITLE.TAXPAY*), interface texts (TAXPAY.UI), the period and regime labels (TAXPAY.V). Each entry is [it, en, de, fr]. Legal acronyms (F24, IVA, IRPEF,
 * IRES, IRAP, INPS, INAIL, CBI, Entratel, IFD, ESTV, MWST, QR, pain.001) stay untranslated. Placeholders are written {name}. These keys are served by the
 * frontend dictionary only.
 */
final class TaxPaymentUiTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(self::navigation(), self::common(), self::f24(), self::credits(), self::ravvedimento(), self::swiss(), self::profile(), self::values());
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.TAXPAY' => ['Versamenti fiscali', 'Tax payments', 'Steuerzahlungen', 'Paiements fiscaux'],
            'NAV.TAXPAY_F24' => ['Deleghe F24', 'F24 delegations', 'F24-Vollmachten', 'Délégations F24'],
            'NAV.TAXPAY_F24_EDITOR' => ['Modello F24', 'F24 form', 'F24-Formular', 'Formulaire F24'],
            'NAV.TAXPAY_RAVVEDIMENTO' => ['Ravvedimento operoso', 'Ravvedimento operoso', 'Regularisierung (Ravvedimento)', 'Régularisation (ravvedimento)'],
            'NAV.TAXPAY_CREDITS' => ['Crediti in compensazione', 'Credits for offset', 'Verrechnungsguthaben', 'Crédits en compensation'],
            'NAV.TAXPAY_SWISS' => ['Acconti imposte svizzere', 'Swiss tax installments', 'Schweizer Steuer-Akonti', 'Acomptes d’impôts suisses'],
            'NAV.TAXPAY_PROFILE' => ['Profilo fiscale', 'Taxpayer profile', 'Steuerprofil', 'Profil fiscal'],
            'PAGE_TITLE.TAXPAY_F24' => ['Deleghe F24 e versamenti fiscali', 'F24 delegations and tax payments', 'F24-Vollmachten und Steuerzahlungen', 'Délégations F24 et paiements fiscaux'],
            'PAGE_TITLE.TAXPAY_F24_EDITOR' => ['Modello F24', 'F24 form', 'F24-Formular', 'Formulaire F24'],
            'PAGE_TITLE.TAXPAY_RAVVEDIMENTO' => ['Calcolatore del ravvedimento operoso', 'Ravvedimento operoso calculator', 'Rechner für die Regularisierung (Ravvedimento)', 'Calculateur de régularisation (ravvedimento)'],
            'PAGE_TITLE.TAXPAY_CREDITS' => ['Cassetto crediti tributari in compensazione', 'Tax credits available for offset', 'Für die Verrechnung verfügbare Steuerguthaben', 'Crédits d’impôt disponibles en compensation'],
            'PAGE_TITLE.TAXPAY_SWISS' => ['Acconti IFD, imposte cantonali, IVA ESTV e imposta preventiva', 'IFD, cantonal, ESTV VAT and withholding tax installments', 'Akonti DBSt, Kantonssteuern, MWST ESTV und Verrechnungssteuer', 'Acomptes IFD, impôts cantonaux, TVA AFC et impôt anticipé'],
            'PAGE_TITLE.TAXPAY_PROFILE' => ['Profilo fiscale', 'Taxpayer profile', 'Steuerprofil', 'Profil fiscal'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function common(): array
    {
        return [
            'TAXPAY.UI.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'TAXPAY.UI.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'TAXPAY.UI.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'TAXPAY.UI.saved' => ['Salvato.', 'Saved.', 'Gespeichert.', 'Enregistré.'],
            'TAXPAY.UI.save_failed' => ['Salvataggio non riuscito.', 'Saving failed.', 'Speichern fehlgeschlagen.', 'Échec de l’enregistrement.'],
            'TAXPAY.UI.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'TAXPAY.UI.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'TAXPAY.UI.deleted' => ['Eliminato.', 'Deleted.', 'Gelöscht.', 'Supprimé.'],
            'TAXPAY.UI.delete_failed' => ['Eliminazione non riuscita.', 'Deleting failed.', 'Löschen fehlgeschlagen.', 'Échec de la suppression.'],
            'TAXPAY.UI.confirm_delete' => ['Eliminare definitivamente?', 'Delete permanently?', 'Endgültig löschen?', 'Supprimer définitivement ?'],
            'TAXPAY.UI.load_error' => ['Impossibile caricare i dati.', 'The data could not be loaded.', 'Die Daten konnten nicht geladen werden.', 'Impossible de charger les données.'],
            'TAXPAY.UI.issues_title' => ['Segnalazioni da correggere', 'Issues to fix', 'Zu korrigierende Hinweise', 'Anomalies à corriger'],
            'TAXPAY.UI.col_actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'TAXPAY.UI.col_status' => ['Stato', 'Status', 'Status', 'Statut'],
            'TAXPAY.UI.col_year' => ['Anno', 'Year', 'Jahr', 'Année'],
            'TAXPAY.UI.col_amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'TAXPAY.UI.f_from' => ['Dal', 'From', 'Von', 'Du'],
            'TAXPAY.UI.f_to' => ['Al', 'To', 'Bis', 'Au'],
            'TAXPAY.UI.f_status' => ['Stato', 'Status', 'Status', 'Statut'],
            'TAXPAY.UI.f_channel' => ['Canale di trasmissione', 'Transmission channel', 'Übermittlungskanal', 'Canal de transmission'],
            'TAXPAY.UI.f_tax_code' => ['Codice tributo', 'Tax code', 'Steuercode', 'Code tribut'],
            'TAXPAY.UI.f_amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function f24(): array
    {
        return [
            'TAXPAY.UI.list_hint' => ['Deleghe F24 compilate dall’ERP o inserite a mano, con canale di trasmissione, compensazioni e saldo.', 'F24 delegations compiled from the ERP or keyed in, with transmission channel, offsets and balance.', 'Aus dem ERP erstellte oder manuell erfasste F24-Vollmachten mit Übermittlungskanal, Verrechnungen und Saldo.', 'Délégations F24 compilées depuis l’ERP ou saisies, avec canal de transmission, compensations et solde.'],
            'TAXPAY.UI.new_f24' => ['Nuovo F24', 'New F24', 'Neues F24', 'Nouveau F24'],
            'TAXPAY.UI.compile_from_erp' => ['Compila F24 periodico dall’ERP', 'Compile periodic F24 from ERP', 'Periodisches F24 aus dem ERP erstellen', 'Compiler le F24 périodique depuis l’ERP'],
            'TAXPAY.UI.kpi_open_total' => ['Da versare', 'To be paid', 'Zu zahlen', 'À payer'],
            'TAXPAY.UI.kpi_overdue' => ['Deleghe scadute', 'Overdue delegations', 'Überfällige Vollmachten', 'Délégations échues'],
            'TAXPAY.UI.col_reference' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'TAXPAY.UI.col_due_date' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'TAXPAY.UI.col_model' => ['Modello', 'Model', 'Modell', 'Modèle'],
            'TAXPAY.UI.col_channel' => ['Canale', 'Channel', 'Kanal', 'Canal'],
            'TAXPAY.UI.col_debit' => ['Debito', 'Debit', 'Soll', 'Débit'],
            'TAXPAY.UI.col_credit' => ['Credito compensato', 'Credit offset', 'Verrechnetes Guthaben', 'Crédit compensé'],
            'TAXPAY.UI.col_net' => ['Saldo', 'Balance', 'Saldo', 'Solde'],
            'TAXPAY.UI.compile_title' => ['Compila F24 dai moduli ERP', 'Compile F24 from the ERP modules', 'F24 aus den ERP-Modulen erstellen', 'Compiler le F24 depuis les modules ERP'],
            'TAXPAY.UI.compile_hint' => ['Raccoglie debiti e crediti del periodo da liquidazione IVA, ritenute e paghe e genera la scrittura contabile.', 'Collects the liabilities and credits of the period from the VAT settlement, withholdings and payroll and posts the journal entry.', 'Sammelt Verbindlichkeiten und Guthaben der Periode aus MWST-Abrechnung, Quellensteuer und Lohn und verbucht den Buchungssatz.', 'Rassemble les dettes et crédits de la période issus de la liquidation de TVA, des retenues et de la paie et comptabilise l’écriture.'],
            'TAXPAY.UI.compile_year' => ['Anno', 'Year', 'Jahr', 'Année'],
            'TAXPAY.UI.compile_period_type' => ['Periodicità', 'Frequency', 'Periodizität', 'Périodicité'],
            'TAXPAY.UI.compile_period' => ['Periodo', 'Period', 'Periode', 'Période'],
            'TAXPAY.UI.compile_due_date' => ['Data di versamento', 'Payment date', 'Zahlungsdatum', 'Date de versement'],
            'TAXPAY.UI.compile_sources' => ['Moduli da includere', 'Modules to include', 'Einzubeziehende Module', 'Modules à inclure'],
            'TAXPAY.UI.compile_apply_credits' => ['Applica i crediti disponibili in compensazione', 'Apply the available credits as offsets', 'Verfügbare Guthaben verrechnen', 'Appliquer les crédits disponibles en compensation'],
            'TAXPAY.UI.compile_submit' => ['Compila', 'Compile', 'Erstellen', 'Compiler'],
            'TAXPAY.UI.compile_no_sources' => ['Selezionare almeno un modulo.', 'Select at least one module.', 'Mindestens ein Modul wählen.', 'Sélectionner au moins un module.'],
            'TAXPAY.UI.compile_failed' => ['Compilazione non riuscita.', 'Compilation failed.', 'Erstellung fehlgeschlagen.', 'Échec de la compilation.'],
            'TAXPAY.UI.compile_offsets_blocked' => ['Compensazioni non applicate: ruoli scaduti oltre la soglia (Art. 37 DL 223/2006).', 'Offsets not applied: overdue tax rolls above the threshold (Art. 37 DL 223/2006).', 'Verrechnungen nicht angewendet: fällige Steuerrollen über dem Schwellenwert (Art. 37 DL 223/2006).', 'Compensations non appliquées : rôles échus au-dessus du seuil (art. 37 DL 223/2006).'],
            'TAXPAY.UI.editor_hint' => ['Modello F24 con le sezioni Erario, INPS, Regioni, IMU e tributi locali, INAIL.', 'F24 form with the Treasury, INPS, Regions, IMU and local taxes, and INAIL sections.', 'F24-Formular mit den Abschnitten Staatskasse, INPS, Regionen, IMU und lokale Steuern, INAIL.', 'Formulaire F24 avec les sections Trésor, INPS, Régions, IMU et impôts locaux, INAIL.'],
            'TAXPAY.UI.f_model' => ['Modello', 'Model', 'Modell', 'Modèle'],
            'TAXPAY.UI.f_due_date' => ['Data di versamento', 'Payment date', 'Zahlungsdatum', 'Date de versement'],
            'TAXPAY.UI.add_row' => ['Aggiungi rigo', 'Add row', 'Zeile hinzufügen', 'Ajouter une ligne'],
            'TAXPAY.UI.entratel_notice' => ['Con crediti in compensazione il pagamento va trasmesso con il canale Entratel / Fisconline: il canale è stato impostato automaticamente.', 'With credits offset the payment must be sent through Entratel / Fisconline: the channel was set automatically.', 'Bei verrechneten Guthaben muss die Zahlung über Entratel / Fisconline übermittelt werden: der Kanal wurde automatisch gesetzt.', 'Avec des crédits compensés, le paiement doit être transmis via Entratel / Fisconline : le canal a été défini automatiquement.'],
            'TAXPAY.UI.rolls_blocked_notice' => ['Compensazione vietata: i ruoli scaduti superano la soglia di 1.500 euro (Art. 37 DL 223/2006). Pagare prima i ruoli.', 'Offset forbidden: overdue tax rolls exceed the EUR 1,500 threshold (Art. 37 DL 223/2006). Pay the rolls first.', 'Verrechnung verboten: fällige Steuerrollen übersteigen die Schwelle von 1.500 Euro (Art. 37 DL 223/2006). Zuerst die Rollen bezahlen.', 'Compensation interdite : les rôles échus dépassent le seuil de 1 500 euros (art. 37 DL 223/2006). Payer d’abord les rôles.'],
            'TAXPAY.UI.btn_credits' => ['Crediti disponibili', 'Available credits', 'Verfügbare Guthaben', 'Crédits disponibles'],
            'TAXPAY.UI.btn_ravvedimento' => ['Ravvedimento operoso', 'Ravvedimento operoso', 'Regularisierung (Ravvedimento)', 'Régularisation (ravvedimento)'],
            'TAXPAY.UI.btn_validate' => ['Valida', 'Validate', 'Validieren', 'Valider'],
            'TAXPAY.UI.btn_export' => ['Genera PDF e file telematico', 'Generate PDF and telematic file', 'PDF und Telematikdatei erzeugen', 'Générer le PDF et le fichier télématique'],
            'TAXPAY.UI.btn_pdf' => ['Scarica PDF', 'Download PDF', 'PDF herunterladen', 'Télécharger le PDF'],
            'TAXPAY.UI.btn_telematic' => ['Scarica file CBI / Entratel', 'Download CBI / Entratel file', 'CBI- / Entratel-Datei herunterladen', 'Télécharger le fichier CBI / Entratel'],
            'TAXPAY.UI.btn_quietanza' => ['Registra quietanza', 'Register receipt', 'Quittung erfassen', 'Enregistrer la quittance'],
            'TAXPAY.UI.btn_quietanza_pdf' => ['Scarica quietanza', 'Download receipt', 'Quittung herunterladen', 'Télécharger la quittance'],
            'TAXPAY.UI.validated_ok' => ['Delega validata.', 'Delegation validated.', 'Vollmacht validiert.', 'Délégation validée.'],
            'TAXPAY.UI.validated_issues' => ['La delega non supera i controlli: correggere le segnalazioni.', 'The delegation fails the checks: fix the issues.', 'Die Vollmacht besteht die Prüfungen nicht: Hinweise korrigieren.', 'La délégation échoue aux contrôles : corriger les anomalies.'],
            'TAXPAY.UI.validate_failed' => ['Validazione non riuscita.', 'Validation failed.', 'Validierung fehlgeschlagen.', 'Échec de la validation.'],
            'TAXPAY.UI.exported_ok' => ['PDF e file telematico generati.', 'PDF and telematic file generated.', 'PDF und Telematikdatei erzeugt.', 'PDF et fichier télématique générés.'],
            'TAXPAY.UI.export_failed' => ['Esportazione non riuscita.', 'Export failed.', 'Export fehlgeschlagen.', 'Échec de l’exportation.'],
            'TAXPAY.UI.download_failed' => ['Download non riuscito.', 'Download failed.', 'Download fehlgeschlagen.', 'Échec du téléchargement.'],
            'TAXPAY.UI.quietanza_title' => ['Quietanza di pagamento F24', 'F24 payment receipt', 'F24-Zahlungsquittung', 'Quittance de paiement F24'],
            'TAXPAY.UI.quietanza_hint' => ['Carica la ricevuta: protocollo e data si leggono dal file se testuale, altrimenti vanno indicati. Il pagamento viene contabilizzato in banca.', 'Upload the receipt: protocol and date are read from a text file, otherwise enter them. The payment is posted to the bank.', 'Quittung hochladen: Protokoll und Datum werden aus einer Textdatei gelesen, sonst erfassen. Die Zahlung wird bei der Bank verbucht.', 'Téléverser la quittance : protocole et date sont lus dans un fichier texte, sinon les saisir. Le paiement est comptabilisé en banque.'],
            'TAXPAY.UI.quietanza_protocol' => ['Protocollo telematico', 'Telematic protocol', 'Telematisches Protokoll', 'Protocole télématique'],
            'TAXPAY.UI.quietanza_paid_on' => ['Data di pagamento', 'Payment date', 'Zahlungsdatum', 'Date de paiement'],
            'TAXPAY.UI.quietanza_file' => ['Ricevuta (PDF, TXT, XML)', 'Receipt (PDF, TXT, XML)', 'Quittung (PDF, TXT, XML)', 'Quittance (PDF, TXT, XML)'],
            'TAXPAY.UI.quietanza_submit' => ['Registra e contabilizza', 'Register and post', 'Erfassen und verbuchen', 'Enregistrer et comptabiliser'],
            'TAXPAY.UI.reconciled_ok' => ['Quietanza registrata, pagamento contabilizzato.', 'Receipt registered, payment posted.', 'Quittung erfasst, Zahlung verbucht.', 'Quittance enregistrée, paiement comptabilisé.'],
            'TAXPAY.UI.reconcile_failed' => ['Registrazione della quietanza non riuscita.', 'Registering the receipt failed.', 'Erfassen der Quittung fehlgeschlagen.', 'Échec de l’enregistrement de la quittance.'],
            'TAXPAY.UI.credit_inserted' => ['Credito inserito come compensazione.', 'Credit inserted as an offset.', 'Guthaben als Verrechnung eingefügt.', 'Crédit inséré en compensation.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function credits(): array
    {
        return [
            'TAXPAY.UI.credits_title' => ['Cassetto crediti tributari in compensazione', 'Tax credits available for offset', 'Für die Verrechnung verfügbare Steuerguthaben', 'Crédits d’impôt disponibles en compensation'],
            'TAXPAY.UI.credits_hint' => ['Crediti maturati, già compensati e residui per codice tributo e anno; inserisci un credito nell’F24 aperto con un clic.', 'Accrued, already offset and residual credits by tax code and year; insert a credit into the open F24 with one click.', 'Entstandene, bereits verrechnete und verbleibende Guthaben nach Steuercode und Jahr; ein Guthaben mit einem Klick in das offene F24 einfügen.', 'Crédits constitués, déjà compensés et résiduels par code tribut et année ; insérer un crédit dans le F24 ouvert en un clic.'],
            'TAXPAY.UI.credits_empty' => ['Nessun credito disponibile.', 'No credit available.', 'Kein Guthaben verfügbar.', 'Aucun crédit disponible.'],
            'TAXPAY.UI.credit_original' => ['Maturato', 'Accrued', 'Entstanden', 'Constitué'],
            'TAXPAY.UI.credit_used' => ['Compensato', 'Offset', 'Verrechnet', 'Compensé'],
            'TAXPAY.UI.credit_residual' => ['Residuo', 'Residual', 'Rest', 'Résiduel'],
            'TAXPAY.UI.credit_amount_to_use' => ['Importo da compensare', 'Amount to offset', 'Zu verrechnender Betrag', 'Montant à compenser'],
            'TAXPAY.UI.credit_insert' => ['Inserisci nell’F24', 'Insert into the F24', 'In das F24 einfügen', 'Insérer dans le F24'],
            'TAXPAY.UI.add_credit' => ['Aggiungi credito', 'Add credit', 'Guthaben hinzufügen', 'Ajouter un crédit'],
            'TAXPAY.UI.f_credit_type' => ['Tipo di credito', 'Credit type', 'Guthabentyp', 'Type de crédit'],
            'TAXPAY.UI.f_credit_year' => ['Anno del credito', 'Credit year', 'Guthabenjahr', 'Année du crédit'],
            'TAXPAY.UI.f_original_amount' => ['Importo maturato', 'Accrued amount', 'Entstandener Betrag', 'Montant constitué'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function ravvedimento(): array
    {
        return [
            'TAXPAY.UI.ravv_title' => ['Ravvedimento operoso', 'Ravvedimento operoso', 'Regularisierung (Ravvedimento)', 'Régularisation (ravvedimento)'],
            'TAXPAY.UI.ravv_hint' => ['Indica codice tributo, importo, scadenza originaria e data di pagamento: ottieni sanzione ridotta e interessi legali giorno per giorno.', 'Enter the tax code, amount, original due date and payment date: you get the reduced penalty and the day by day legal interest.', 'Steuercode, Betrag, ursprüngliche Fälligkeit und Zahlungsdatum angeben: Sie erhalten die reduzierte Strafe und die gesetzlichen Zinsen tagesgenau.', 'Indiquer le code tribut, le montant, l’échéance d’origine et la date de paiement : vous obtenez la sanction réduite et les intérêts légaux jour par jour.'],
            'TAXPAY.UI.ravv_page_hint' => ['Simulatore autonomo: dopo il calcolo scegli la delega F24 in bozza a cui aggiungere imposta, sanzione e interessi.', 'Standalone simulator: after the calculation choose the draft F24 that receives the tax, penalty and interest.', 'Eigenständiger Simulator: nach der Berechnung das F24-Entwurf wählen, das Steuer, Strafe und Zinsen erhält.', 'Simulateur autonome : après le calcul, choisir le F24 brouillon qui reçoit impôt, sanction et intérêts.'],
            'TAXPAY.UI.f_original_due_date' => ['Scadenza originaria', 'Original due date', 'Ursprüngliche Fälligkeit', 'Échéance d’origine'],
            'TAXPAY.UI.f_planned_payment_date' => ['Data di pagamento prevista', 'Planned payment date', 'Geplantes Zahlungsdatum', 'Date de paiement prévue'],
            'TAXPAY.UI.ravv_simulate' => ['Calcola', 'Calculate', 'Berechnen', 'Calculer'],
            'TAXPAY.UI.ravv_fill_all' => ['Compilare codice, importo e date.', 'Fill in the code, amount and dates.', 'Code, Betrag und Daten ausfüllen.', 'Renseigner le code, le montant et les dates.'],
            'TAXPAY.UI.ravv_failed' => ['Calcolo non riuscito.', 'Calculation failed.', 'Berechnung fehlgeschlagen.', 'Échec du calcul.'],
            'TAXPAY.UI.ravv_tier' => ['Fascia di ravvedimento', 'Ravvedimento band', 'Regularisierungsband', 'Tranche de régularisation'],
            'TAXPAY.UI.ravv_regime' => ['Regime sanzionatorio', 'Sanction regime', 'Sanktionsregime', 'Régime de sanctions'],
            'TAXPAY.UI.ravv_delay_days' => ['Giorni di ritardo', 'Days late', 'Verzugstage', 'Jours de retard'],
            'TAXPAY.UI.ravv_penalty_percent' => ['Sanzione ridotta', 'Reduced penalty', 'Reduzierte Strafe', 'Sanction réduite'],
            'TAXPAY.UI.ravv_penalty' => ['Importo sanzione', 'Penalty amount', 'Strafbetrag', 'Montant de la sanction'],
            'TAXPAY.UI.ravv_interest' => ['Interessi legali', 'Legal interest', 'Gesetzliche Zinsen', 'Intérêts légaux'],
            'TAXPAY.UI.ravv_interest_added' => ['sommati all’imposta (nessun codice autonomo)', 'added to the tax (no code of its own)', 'zur Steuer addiert (kein eigener Code)', 'ajoutés à l’impôt (pas de code propre)'],
            'TAXPAY.UI.ravv_total' => ['Totale da versare', 'Total to pay', 'Total zu zahlen', 'Total à payer'],
            'TAXPAY.UI.ravv_breakdown_title' => ['Interessi giorno per giorno per anno e tasso', 'Day by day interest by year and rate', 'Zinsen tagesgenau nach Jahr und Satz', 'Intérêts jour par jour par année et taux'],
            'TAXPAY.UI.ravv_apply' => ['Applica all’F24', 'Apply to F24', 'Auf F24 anwenden', 'Appliquer au F24'],
            'TAXPAY.UI.ravv_applied' => ['Imposta, sanzione e interessi aggiunti all’F24.', 'Tax, penalty and interest added to the F24.', 'Steuer, Strafe und Zinsen zum F24 hinzugefügt.', 'Impôt, sanction et intérêts ajoutés au F24.'],
            'TAXPAY.UI.ravv_target' => ['Delega F24 di destinazione', 'Target F24 delegation', 'Ziel-F24-Vollmacht', 'Délégation F24 cible'],
            'TAXPAY.UI.col_period' => ['Periodo', 'Period', 'Periode', 'Période'],
            'TAXPAY.UI.col_days' => ['Giorni', 'Days', 'Tage', 'Jours'],
            'TAXPAY.UI.col_rate' => ['Tasso annuo', 'Annual rate', 'Jahressatz', 'Taux annuel'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function swiss(): array
    {
        return [
            'TAXPAY.UI.swiss_hint' => ['Acconti e conguaglio di IVA ESTV, IFD, imposte cantonali e comunali e imposta preventiva, con interessi e ordine di pagamento pain.001.', 'Installments and final settlement of ESTV VAT, IFD, cantonal and municipal taxes and withholding tax, with interest and the pain.001 payment order.', 'Akonti und Schlussabrechnung von MWST ESTV, DBSt, Kantons- und Gemeindesteuern und Verrechnungssteuer, mit Zinsen und Zahlungsauftrag pain.001.', 'Acomptes et décompte final de la TVA AFC, de l’IFD, des impôts cantonaux et communaux et de l’impôt anticipé, avec intérêts et ordre de paiement pain.001.'],
            'TAXPAY.UI.f_tax_year' => ['Anno fiscale', 'Tax year', 'Steuerjahr', 'Année fiscale'],
            'TAXPAY.UI.f_canton' => ['Cantone', 'Canton', 'Kanton', 'Canton'],
            'TAXPAY.UI.f_vat_method' => ['Metodo IVA', 'VAT method', 'MWST-Methode', 'Méthode TVA'],
            'TAXPAY.UI.f_estimated_amount' => ['Imposta preventiva stimata', 'Estimated withholding tax', 'Geschätzte Verrechnungssteuer', 'Impôt anticipé estimé'],
            'TAXPAY.UI.sync_schedule' => ['Genera / aggiorna piano', 'Build / update plan', 'Plan erstellen / aktualisieren', 'Générer / mettre à jour le plan'],
            'TAXPAY.UI.synced' => ['Piano aggiornato.', 'Plan updated.', 'Plan aktualisiert.', 'Plan mis à jour.'],
            'TAXPAY.UI.sync_failed' => ['Aggiornamento del piano non riuscito.', 'Updating the plan failed.', 'Aktualisierung des Plans fehlgeschlagen.', 'Échec de la mise à jour du plan.'],
            'TAXPAY.UI.no_schedule' => ['Nessun piano per questo anno: usa «Genera / aggiorna piano».', 'No plan for this year: use “Build / update plan”.', 'Kein Plan für dieses Jahr: «Plan erstellen / aktualisieren» verwenden.', 'Aucun plan pour cette année : utiliser « Générer / mettre à jour le plan ».'],
            'TAXPAY.UI.kpi_paid_advances' => ['Acconti pagati', 'Advances paid', 'Bezahlte Akonti', 'Acomptes payés'],
            'TAXPAY.UI.kpi_estimate' => ['Imposta stimata a fine anno', 'Estimated year-end tax', 'Geschätzte Steuer per Jahresende', 'Impôt estimé en fin d’année'],
            'TAXPAY.UI.kpi_balance' => ['Conguaglio previsto', 'Projected settlement', 'Voraussichtliche Schlussabrechnung', 'Décompte final prévu'],
            'TAXPAY.UI.kpi_remunerative' => ['Interessi rimuneratori', 'Remunerative interest', 'Vergütungszins', 'Intérêts rémunératoires'],
            'TAXPAY.UI.kpi_default' => ['Interessi moratori', 'Default interest', 'Verzugszins', 'Intérêts moratoires'],
            'TAXPAY.UI.balance_payable' => ['Da versare al conguaglio', 'Payable at the settlement', 'Bei der Schlussabrechnung zu zahlen', 'À payer lors du décompte'],
            'TAXPAY.UI.balance_receivable' => ['Credito: gli acconti superano l’imposta stimata', 'Receivable: the advances exceed the estimated tax', 'Guthaben: die Akonti übersteigen die geschätzte Steuer', 'Créance : les acomptes dépassent l’impôt estimé'],
            'TAXPAY.UI.balance_balanced' => ['In pareggio', 'Balanced', 'Ausgeglichen', 'Équilibré'],
            'TAXPAY.UI.comparison_title' => ['Acconti pagati e imposta provvisoria sull’utile da inizio anno', 'Paid advances versus provisional tax on year-to-date profit', 'Bezahlte Akonti gegenüber provisorischer Steuer auf dem Gewinn seit Jahresbeginn', 'Acomptes payés et impôt provisoire sur le bénéfice depuis le début de l’année'],
            'TAXPAY.UI.comparison_paid' => ['Acconti pagati', 'Advances paid', 'Bezahlte Akonti', 'Acomptes payés'],
            'TAXPAY.UI.comparison_accrual' => ['Imposta provvisoria maturata', 'Provisional tax accrued', 'Aufgelaufene provisorische Steuer', 'Impôt provisoire couru'],
            'TAXPAY.UI.ytd_profit' => ['Utile da inizio anno', 'Year-to-date profit', 'Gewinn seit Jahresbeginn', 'Bénéfice depuis le début de l’année'],
            'TAXPAY.UI.ytd_capital' => ['Capitale', 'Capital', 'Kapital', 'Capital'],
            'TAXPAY.UI.col_installment_no' => ['N.', 'No.', 'Nr.', 'N°'],
            'TAXPAY.UI.col_due' => ['Scadenza', 'Due', 'Fällig', 'Échéance'],
            'TAXPAY.UI.col_billed' => ['Fatturato', 'Billed', 'Verrechnet', 'Facturé'],
            'TAXPAY.UI.col_paid' => ['Pagato', 'Paid', 'Bezahlt', 'Payé'],
            'TAXPAY.UI.col_open' => ['Aperto', 'Open', 'Offen', 'Ouvert'],
            'TAXPAY.UI.col_qr' => ['QR-bill', 'QR-bill', 'QR-Rechnung', 'QR-facture'],
            'TAXPAY.UI.qr_scan_title' => ['Leggi QR-bill', 'Read QR-bill', 'QR-Rechnung lesen', 'Lire la QR-facture'],
            'TAXPAY.UI.qr_scan_hint' => ['Incolla il contenuto del QR-bill (SPC) letto con lo scanner dalla fattura dell’autorità fiscale.', 'Paste the QR-bill content (SPC) read with the scanner from the tax authority invoice.', 'Den mit dem Scanner von der Rechnung der Steuerbehörde gelesenen Inhalt der QR-Rechnung (SPC) einfügen.', 'Coller le contenu de la QR-facture (SPC) lu au scanner sur la facture de l’autorité fiscale.'],
            'TAXPAY.UI.qr_paste' => ['SPC 0200 …', 'SPC 0200 …', 'SPC 0200 …', 'SPC 0200 …'],
            'TAXPAY.UI.qr_attach' => ['Associa all’acconto', 'Link to the installment', 'Dem Akonto zuordnen', 'Associer à l’acompte'],
            'TAXPAY.UI.qr_attached' => ['QR-bill associato.', 'QR-bill linked.', 'QR-Rechnung zugeordnet.', 'QR-facture associée.'],
            'TAXPAY.UI.qr_failed' => ['QR-bill non valido.', 'Invalid QR-bill.', 'Ungültige QR-Rechnung.', 'QR-facture invalide.'],
            'TAXPAY.UI.record_payment' => ['Registra pagamento', 'Record payment', 'Zahlung erfassen', 'Enregistrer le paiement'],
            'TAXPAY.UI.f_payment_amount' => ['Importo pagato', 'Amount paid', 'Bezahlter Betrag', 'Montant payé'],
            'TAXPAY.UI.f_payment_date' => ['Data di pagamento', 'Payment date', 'Zahlungsdatum', 'Date de paiement'],
            'TAXPAY.UI.payment_saved' => ['Pagamento registrato.', 'Payment recorded.', 'Zahlung erfasst.', 'Paiement enregistré.'],
            'TAXPAY.UI.payment_failed' => ['Registrazione del pagamento non riuscita.', 'Recording the payment failed.', 'Erfassen der Zahlung fehlgeschlagen.', 'Échec de l’enregistrement du paiement.'],
            'TAXPAY.UI.pain_version' => ['Versione pain.001', 'pain.001 version', 'pain.001-Version', 'Version pain.001'],
            'TAXPAY.UI.pain_execution_date' => ['Data di esecuzione', 'Execution date', 'Ausführungsdatum', 'Date d’exécution'],
            'TAXPAY.UI.generate_pain001' => ['Genera ordine pain.001', 'Generate pain.001 order', 'Auftrag pain.001 erzeugen', 'Générer l’ordre pain.001'],
            'TAXPAY.UI.pain_done' => ['Ordine pain.001 generato e scaricato.', 'pain.001 order generated and downloaded.', 'Auftrag pain.001 erzeugt und heruntergeladen.', 'Ordre pain.001 généré et téléchargé.'],
            'TAXPAY.UI.pain_failed' => ['Generazione dell’ordine pain.001 non riuscita.', 'Generating the pain.001 order failed.', 'Erzeugen des Auftrags pain.001 fehlgeschlagen.', 'Échec de la génération de l’ordre pain.001.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function profile(): array
    {
        return [
            'TAXPAY.UI.profile_hint' => ['Dati fiscali usati nell’intestazione dell’F24, nei piani svizzeri e nel controllo dei ruoli scaduti.', 'Fiscal data used in the F24 header, the Swiss plans and the overdue tax rolls check.', 'Steuerdaten für den F24-Kopf, die Schweizer Pläne und die Prüfung der fälligen Steuerrollen.', 'Données fiscales utilisées dans l’en-tête du F24, les plans suisses et le contrôle des rôles échus.'],
            'TAXPAY.UI.section_it' => ['Italia', 'Italy', 'Italien', 'Italie'],
            'TAXPAY.UI.section_ch' => ['Svizzera', 'Switzerland', 'Schweiz', 'Suisse'],
            'TAXPAY.UI.f_fiscal_code' => ['Codice fiscale', 'Fiscal code', 'Steuernummer', 'Code fiscal'],
            'TAXPAY.UI.f_vat_number' => ['Partita IVA', 'VAT number', 'MWST-Nummer', 'Numéro de TVA'],
            'TAXPAY.UI.f_taxpayer_name' => ['Cognome / denominazione', 'Surname / company name', 'Name / Firma', 'Nom / dénomination'],
            'TAXPAY.UI.f_inps_matricola' => ['Matricola INPS', 'INPS registration number', 'INPS-Matrikelnummer', 'Matricule INPS'],
            'TAXPAY.UI.f_inps_office' => ['Codice sede INPS', 'INPS office code', 'INPS-Stellencode', 'Code siège INPS'],
            'TAXPAY.UI.f_inail_office' => ['Codice sede INAIL', 'INAIL office code', 'INAIL-Stellencode', 'Code siège INAIL'],
            'TAXPAY.UI.f_inail_position' => ['Posizione assicurativa INAIL', 'INAIL insurance position', 'INAIL-Versicherungsposition', 'Position d’assurance INAIL'],
            'TAXPAY.UI.f_overdue_rolls' => ['Ruoli scaduti', 'Overdue tax rolls', 'Fällige Steuerrollen', 'Rôles échus'],
            'TAXPAY.UI.f_overdue_rolls_hint' => ['Oltre 1.500 euro la compensazione orizzontale è bloccata.', 'Above EUR 1,500 the horizontal offset is blocked.', 'Über 1.500 Euro ist die horizontale Verrechnung gesperrt.', 'Au-delà de 1 500 euros, la compensation horizontale est bloquée.'],
            'TAXPAY.UI.f_uid' => ['Numero UID / IDI', 'UID / IDI number', 'UID-/IDI-Nummer', 'Numéro IDE'],
            'TAXPAY.UI.f_debtor_iban' => ['IBAN di addebito', 'Debit IBAN', 'Belastungs-IBAN', 'IBAN de débit'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        $months = [
            1 => ['gennaio', 'January', 'Januar', 'janvier'], 2 => ['febbraio', 'February', 'Februar', 'février'], 3 => ['marzo', 'March', 'März', 'mars'],
            4 => ['aprile', 'April', 'April', 'avril'], 5 => ['maggio', 'May', 'Mai', 'mai'], 6 => ['giugno', 'June', 'Juni', 'juin'],
            7 => ['luglio', 'July', 'Juli', 'juillet'], 8 => ['agosto', 'August', 'August', 'août'], 9 => ['settembre', 'September', 'September', 'septembre'],
            10 => ['ottobre', 'October', 'Oktober', 'octobre'], 11 => ['novembre', 'November', 'November', 'novembre'], 12 => ['dicembre', 'December', 'Dezember', 'décembre'],
        ];
        $values = [
            'TAXPAY.V.period_type.month' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuelle'],
            'TAXPAY.V.period_type.quarter' => ['Trimestrale', 'Quarterly', 'Quartalsweise', 'Trimestrielle'],
            'TAXPAY.V.quarter.1' => ['1° trimestre', '1st quarter', '1. Quartal', '1er trimestre'],
            'TAXPAY.V.quarter.2' => ['2° trimestre', '2nd quarter', '2. Quartal', '2e trimestre'],
            'TAXPAY.V.quarter.3' => ['3° trimestre', '3rd quarter', '3. Quartal', '3e trimestre'],
            'TAXPAY.V.quarter.4' => ['4° trimestre', '4th quarter', '4. Quartal', '4e trimestre'],
            'TAXPAY.V.regime.legacy_472_1997' => ['Art. 13 D.Lgs. 472/1997 (sanzione base 30%)', 'Art. 13 D.Lgs. 472/1997 (30% base penalty)', 'Art. 13 D.Lgs. 472/1997 (Grundstrafe 30%)', 'Art. 13 D.Lgs. 472/1997 (sanction de base 30 %)'],
            'TAXPAY.V.regime.dlgs_87_2024' => ['D.Lgs. 87/2024 (sanzione base 25%)', 'D.Lgs. 87/2024 (25% base penalty)', 'D.Lgs. 87/2024 (Grundstrafe 25%)', 'D.Lgs. 87/2024 (sanction de base 25 %)'],
            'TAXPAY.V.source.recipients' => ['Ritenute su professionisti e agenti', 'Withholdings on professionals and agents', 'Quellensteuern auf Freiberufler und Agenten', 'Retenues sur professionnels et agents'],
        ];

        foreach ($months as $number => $names) {
            $values['TAXPAY.V.month.'.$number] = $names;
        }

        return $values;
    }
}
