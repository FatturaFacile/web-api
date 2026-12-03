<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use Database\Seeders\Data\TaxPaymentReferenceData;
use InvalidArgumentException;

/**
 * Every text of the tax payment compliance module (Mod 165, issue 411) in it / en / de / fr: API errors (TAXPAY.ERR) and messages (TAXPAY.MSG), the
 * validation issues of the F24 (TAXPAY.ISSUE), the printed F24 (TAXPAY.DOC), the accounting descriptions (TAXPAY.ACCOUNT), the descriptions of the codici
 * tributo (TAXPAY.CODE), the sanction bands (TAXPAY.TIER), the Swiss authorities (TAXPAY.CH), the enumeration labels (TAXPAY.V) and, merged from
 * TaxPaymentUiTranslations, the labels of the Angular screens. Each entry is [it, en, de, fr]. Legal acronyms (F24, IVA, IRPEF, IRES, IRAP, IMU, INPS, INAIL,
 * CBI, Entratel, IFD, ESTV, MWST) stay untranslated. Placeholders are written {name}.
 */
final class TaxPaymentTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            TaxPaymentUiTranslations::definitions(),
            self::errors(),
            self::messages(),
            self::verrechnungssteuer(),
            self::issues(),
            self::documents(),
            self::codes(),
            self::tiersAndAuthorities(),
            self::values(),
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
    private static function codes(): array
    {
        $texts = [];

        foreach (TaxPaymentReferenceData::taxCodes() as $row) {
            $texts['TAXPAY.CODE.'.$row['code']] = $row['description'];
        }

        return $texts;
    }

    /**
     * Verrechnungssteuer (35%): messages and business-rule errors of the declaration (forms 103 / 102), the refund claim (form 25) and the deadlines.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function verrechnungssteuer(): array
    {
        return [
            'TAXPAY.MSG.vst_computed' => ['Imposta preventiva calcolata.', 'Withholding tax computed.', 'Verrechnungssteuer berechnet.', 'Impôt anticipé calculé.'],
            'TAXPAY.MSG.vst_declaration_created' => ['Dichiarazione dell’imposta preventiva creata.', 'Withholding tax declaration created.', 'Verrechnungssteuer-Deklaration erstellt.', 'Déclaration de l’impôt anticipé créée.'],
            'TAXPAY.MSG.vst_declared' => ['Dichiarazione inviata all’AFC.', 'Declaration filed with the ESTV.', 'Deklaration bei der ESTV eingereicht.', 'Déclaration déposée auprès de l’AFC.'],
            'TAXPAY.MSG.vst_paid' => ['Pagamento dell’imposta registrato.', 'Tax payment recorded.', 'Steuerzahlung erfasst.', 'Paiement de l’impôt enregistré.'],
            'TAXPAY.MSG.vst_claim_created' => ['Richiesta di rimborso preparata.', 'Refund claim prepared.', 'Rückerstattungsantrag vorbereitet.', 'Demande de remboursement préparée.'],
            'TAXPAY.MSG.vst_claim_filed' => ['Richiesta di rimborso inoltrata.', 'Refund claim filed.', 'Rückerstattungsantrag eingereicht.', 'Demande de remboursement déposée.'],
            'TAXPAY.MSG.vst_claim_refunded' => ['Rimborso registrato.', 'Refund recorded.', 'Rückerstattung erfasst.', 'Remboursement enregistré.'],
            'TAXPAY.ERR.VST_ALREADY_DECLARED' => ['La dichiarazione è già stata inviata.', 'The declaration has already been filed.', 'Die Deklaration wurde bereits eingereicht.', 'La déclaration a déjà été déposée.'],
            'TAXPAY.ERR.VST_NOT_DECLARED' => ['Invia prima la dichiarazione all’AFC.', 'File the declaration with the ESTV first.', 'Reichen Sie die Deklaration zuerst bei der ESTV ein.', 'Déposez d’abord la déclaration auprès de l’AFC.'],
            'TAXPAY.ERR.VST_ALREADY_PAID' => ['L’imposta è già stata pagata.', 'The tax has already been paid.', 'Die Steuer wurde bereits bezahlt.', 'L’impôt a déjà été payé.'],
            'TAXPAY.ERR.VST_PAYMENT_INSUFFICIENT' => ['Il pagamento è inferiore all’imposta dovuta ({due}).', 'The payment is below the tax due ({due}).', 'Die Zahlung liegt unter der geschuldeten Steuer ({due}).', 'Le paiement est inférieur à l’impôt dû ({due}).'],
            'TAXPAY.ERR.VST_CLAIM_ALREADY_FILED' => ['La richiesta di rimborso è già stata inoltrata.', 'The refund claim has already been filed.', 'Der Rückerstattungsantrag wurde bereits eingereicht.', 'La demande de remboursement a déjà été déposée.'],
            'TAXPAY.ERR.VST_CLAIM_EXPIRED' => ['Il diritto al rimborso è scaduto il {deadline}.', 'The right to the refund expired on {deadline}.', 'Der Rückerstattungsanspruch ist am {deadline} erloschen.', 'Le droit au remboursement s’est éteint le {deadline}.'],
            'TAXPAY.ERR.VST_CLAIM_NOT_FILED' => ['Inoltra prima la richiesta di rimborso.', 'File the refund claim first.', 'Reichen Sie den Rückerstattungsantrag zuerst ein.', 'Déposez d’abord la demande de remboursement.'],
            'TAXPAY.ERR.VST_CLAIM_ALREADY_REFUNDED' => ['Il rimborso è già stato registrato.', 'The refund has already been recorded.', 'Die Rückerstattung wurde bereits erfasst.', 'Le remboursement a déjà été enregistré.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'TAXPAY.ERR.INTEREST_RATE_MISSING' => ['Tasso di interesse legale non disponibile per il {date}.', 'No legal interest rate available for {date}.', 'Für den {date} ist kein gesetzlicher Zinssatz hinterlegt.', 'Aucun taux d’intérêt légal disponible pour le {date}.'],
            'TAXPAY.ERR.RAVV_AMOUNT_POSITIVE' => ['L’imposta originaria deve essere maggiore di zero.', 'The original tax must be greater than zero.', 'Die ursprüngliche Steuer muss grösser als null sein.', 'L’impôt d’origine doit être supérieur à zéro.'],
            'TAXPAY.ERR.RAVV_NOT_LATE' => ['La data di pagamento deve essere successiva alla scadenza: nessun ravvedimento necessario.', 'The payment date must be after the due date: no ravvedimento needed.', 'Das Zahlungsdatum muss nach der Fälligkeit liegen: keine Regularisierung nötig.', 'La date de paiement doit être postérieure à l’échéance : aucune régularisation nécessaire.'],
            'TAXPAY.ERR.RAVV_NO_TIER' => ['Nessuna fascia di ravvedimento per {days} giorni di ritardo.', 'No ravvedimento band for a delay of {days} days.', 'Kein Regularisierungsband für {days} Tage Verzug.', 'Aucune tranche de régularisation pour {days} jours de retard.'],
            'TAXPAY.ERR.RAVV_NO_REGIME' => ['Nessun regime sanzionatorio per le violazioni del {date}.', 'No sanction regime for violations dated {date}.', 'Kein Sanktionsregime für Verstösse vom {date}.', 'Aucun régime de sanctions pour les violations du {date}.'],
            'TAXPAY.ERR.TAX_CODE_UNKNOWN' => ['Codice tributo {code} non presente nel catalogo.', 'Tax code {code} is not in the catalogue.', 'Steuercode {code} ist nicht im Katalog.', 'Le code tribut {code} n’est pas dans le catalogue.'],
            'TAXPAY.ERR.QRBILL_INVALID' => ['QR-bill non valido: {reason}.', 'Invalid QR-bill: {reason}.', 'Ungültige QR-Rechnung: {reason}.', 'QR-facture invalide : {reason}.'],
            'TAXPAY.ERR.PAIN_REJECTED' => ['Ordine pain.001 rifiutato: {reason}', 'pain.001 order rejected: {reason}', 'pain.001-Auftrag abgelehnt: {reason}', 'Ordre pain.001 refusé : {reason}'],
            'TAXPAY.ERR.PAIN_REFERENCE_MISSING' => ['L’acconto {number} non ha un QR-bill associato.', 'Installment {number} has no linked QR-bill.', 'Akonto {number} hat keine verknüpfte QR-Rechnung.', 'L’acompte {number} n’a pas de QR-facture associée.'],
            'TAXPAY.ERR.CH_RULE_MISSING' => ['Nessuna regola per {authority} (cantone {canton}).', 'No rule for {authority} (canton {canton}).', 'Keine Regel für {authority} (Kanton {canton}).', 'Aucune règle pour {authority} (canton {canton}).'],
            'TAXPAY.ERR.F24_NOT_FOUND' => ['Delega F24 non trovata.', 'F24 delegation not found.', 'F24-Vollmacht nicht gefunden.', 'Délégation F24 introuvable.'],
            'TAXPAY.ERR.F24_NOT_EDITABLE' => ['La delega F24 non è più modificabile (stato {status}).', 'The F24 delegation can no longer be edited (status {status}).', 'Die F24-Vollmacht kann nicht mehr bearbeitet werden (Status {status}).', 'La délégation F24 n’est plus modifiable (statut {status}).'],
            'TAXPAY.ERR.F24_VALIDATION_FAILED' => ['La delega F24 non supera i controlli: {count} segnalazioni.', 'The F24 delegation fails the checks: {count} issues.', 'Die F24-Vollmacht besteht die Prüfungen nicht: {count} Hinweise.', 'La délégation F24 échoue aux contrôles : {count} anomalies.'],
            'TAXPAY.ERR.F24_NOT_VALIDATED' => ['Validare la delega F24 prima dell’esportazione.', 'Validate the F24 delegation before exporting it.', 'Die F24-Vollmacht vor dem Export validieren.', 'Valider la délégation F24 avant l’exportation.'],
            'TAXPAY.ERR.F24_NOT_EXPORTED' => ['Esportare la delega F24 prima di registrare la quietanza.', 'Export the F24 delegation before recording the receipt.', 'Die F24-Vollmacht vor der Quittung exportieren.', 'Exporter la délégation F24 avant d’enregistrer la quittance.'],
            'TAXPAY.ERR.F24_ALREADY_RECONCILED' => ['La delega F24 è già riconciliata.', 'The F24 delegation is already reconciled.', 'Die F24-Vollmacht ist bereits abgestimmt.', 'La délégation F24 est déjà rapprochée.'],
            'TAXPAY.ERR.NOTHING_TO_COMPILE' => ['Nessun debito o credito da compilare per il periodo selezionato.', 'No liabilities or credits to compile for the selected period.', 'Keine Verbindlichkeiten oder Guthaben für die gewählte Periode.', 'Aucune dette ou aucun crédit à compiler pour la période choisie.'],
            'TAXPAY.ERR.CREDIT_NOT_FOUND' => ['Credito tributario non trovato.', 'Tax credit not found.', 'Steuerguthaben nicht gefunden.', 'Crédit d’impôt introuvable.'],
            'TAXPAY.ERR.CREDIT_INSUFFICIENT' => ['Credito residuo insufficiente: richiesti {requested}, disponibili {available}.', 'Not enough residual credit: {requested} requested, {available} available.', 'Restguthaben ungenügend: {requested} verlangt, {available} verfügbar.', 'Crédit résiduel insuffisant : {requested} demandés, {available} disponibles.'],
            'TAXPAY.ERR.SCHEDULE_NOT_FOUND' => ['Piano di acconti non trovato.', 'Installment schedule not found.', 'Akontoplan nicht gefunden.', 'Plan d’acomptes introuvable.'],
            'TAXPAY.ERR.INSTALLMENT_NOT_FOUND' => ['Acconto non trovato.', 'Installment not found.', 'Akonto nicht gefunden.', 'Acompte introuvable.'],
            'TAXPAY.ERR.INSTALLMENT_PAYMENT_INVALID' => ['L’importo pagato deve essere maggiore di zero.', 'The paid amount must be greater than zero.', 'Der bezahlte Betrag muss grösser als null sein.', 'Le montant payé doit être supérieur à zéro.'],
            'TAXPAY.ERR.PAIN_NO_INSTALLMENTS' => ['Nessun acconto con QR-bill da pagare selezionato.', 'No installment with a QR-bill to pay selected.', 'Kein Akonto mit QR-Rechnung zur Zahlung gewählt.', 'Aucun acompte avec QR-facture à payer sélectionné.'],
            'TAXPAY.ERR.PAIN_NO_DEBTOR' => ['Indicare l’IBAN di addebito nel profilo fiscale.', 'Enter the debit IBAN in the taxpayer profile.', 'Die Belastungs-IBAN im Steuerprofil angeben.', 'Indiquer l’IBAN de débit dans le profil fiscal.'],
            'TAXPAY.ERR.PROFILE_MISSING' => ['Completare il profilo fiscale (codice fiscale / cantone).', 'Complete the taxpayer profile (fiscal code / canton).', 'Das Steuerprofil vervollständigen (Steuernummer / Kanton).', 'Compléter le profil fiscal (code fiscal / canton).'],
            'TAXPAY.ERR.QUIETANZA_INCOMPLETE' => ['Indicare protocollo e data di pagamento della quietanza (non leggibili dal file).', 'Enter the protocol and payment date of the receipt (not readable from the file).', 'Protokoll und Zahlungsdatum der Quittung angeben (aus der Datei nicht lesbar).', 'Indiquer le protocole et la date de paiement de la quittance (illisibles dans le fichier).'],
            'TAXPAY.ERR.CREDIT_IN_USE' => ['Il credito è usato da una delega F24 e non può essere eliminato.', 'The credit is used by an F24 delegation and cannot be deleted.', 'Das Guthaben wird von einer F24-Vollmacht verwendet und kann nicht gelöscht werden.', 'Le crédit est utilisé par une délégation F24 et ne peut pas être supprimé.'],
            'TAXPAY.ERR.EXPORT_FORMAT_UNKNOWN' => ['Formato di esportazione sconosciuto: {format}.', 'Unknown export format: {format}.', 'Unbekanntes Exportformat: {format}.', 'Format d’exportation inconnu : {format}.'],
            'TAXPAY.ERR.COUNTRY_UNSUPPORTED' => ['Giurisdizione non supportata: {country}.', 'Unsupported jurisdiction: {country}.', 'Nicht unterstützte Jurisdiktion: {country}.', 'Juridiction non prise en charge : {country}.'],
            'TAXPAY.ERR.PDF_UNAVAILABLE' => ['Il PDF della delega non è disponibile.', 'The delegation PDF is not available.', 'Das PDF der Vollmacht ist nicht verfügbar.', 'Le PDF de la délégation n’est pas disponible.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'TAXPAY.MSG.listed' => ['Elenco caricato.', 'List loaded.', 'Liste geladen.', 'Liste chargée.'],
            'TAXPAY.MSG.loaded' => ['Dati caricati.', 'Data loaded.', 'Daten geladen.', 'Données chargées.'],
            'TAXPAY.MSG.f24_saved' => ['Delega F24 salvata.', 'F24 delegation saved.', 'F24-Vollmacht gespeichert.', 'Délégation F24 enregistrée.'],
            'TAXPAY.MSG.f24_deleted' => ['Delega F24 eliminata.', 'F24 delegation deleted.', 'F24-Vollmacht gelöscht.', 'Délégation F24 supprimée.'],
            'TAXPAY.MSG.f24_compiled' => ['F24 compilato dai moduli ERP.', 'F24 compiled from the ERP modules.', 'F24 aus den ERP-Modulen erstellt.', 'F24 compilé à partir des modules ERP.'],
            'TAXPAY.MSG.f24_validated' => ['Delega F24 validata.', 'F24 delegation validated.', 'F24-Vollmacht validiert.', 'Délégation F24 validée.'],
            'TAXPAY.MSG.f24_exported' => ['Pacchetto F24 generato.', 'F24 package generated.', 'F24-Paket erzeugt.', 'Paquet F24 généré.'],
            'TAXPAY.MSG.f24_reconciled' => ['Quietanza registrata e pagamento contabilizzato.', 'Receipt recorded and payment posted.', 'Quittung erfasst und Zahlung verbucht.', 'Quittance enregistrée et paiement comptabilisé.'],
            'TAXPAY.MSG.ravvedimento_simulated' => ['Simulazione del ravvedimento calcolata.', 'Ravvedimento simulation calculated.', 'Regularisierungssimulation berechnet.', 'Simulation de la régularisation calculée.'],
            'TAXPAY.MSG.ravvedimento_applied' => ['Imposta, sanzione e interessi aggiunti alla delega F24.', 'Tax, penalty and interest added to the F24 delegation.', 'Steuer, Strafe und Zinsen zur F24-Vollmacht hinzugefügt.', 'Impôt, sanction et intérêts ajoutés à la délégation F24.'],
            'TAXPAY.MSG.credit_saved' => ['Credito tributario salvato.', 'Tax credit saved.', 'Steuerguthaben gespeichert.', 'Crédit d’impôt enregistré.'],
            'TAXPAY.MSG.credit_deleted' => ['Credito tributario eliminato.', 'Tax credit deleted.', 'Steuerguthaben gelöscht.', 'Crédit d’impôt supprimé.'],
            'TAXPAY.MSG.profile_saved' => ['Profilo fiscale salvato.', 'Taxpayer profile saved.', 'Steuerprofil gespeichert.', 'Profil fiscal enregistré.'],
            'TAXPAY.MSG.schedule_synced' => ['Piano degli acconti aggiornato.', 'Installment schedule updated.', 'Akontoplan aktualisiert.', 'Plan d’acomptes mis à jour.'],
            'TAXPAY.MSG.installment_paid' => ['Pagamento dell’acconto registrato.', 'Installment payment recorded.', 'Akontozahlung erfasst.', 'Paiement de l’acompte enregistré.'],
            'TAXPAY.MSG.qr_parsed' => ['QR-bill letto e associato all’acconto.', 'QR-bill read and linked to the installment.', 'QR-Rechnung gelesen und dem Akonto zugeordnet.', 'QR-facture lue et associée à l’acompte.'],
            'TAXPAY.MSG.pain001_generated' => ['Ordine di pagamento pain.001 generato.', 'pain.001 payment order generated.', 'Zahlungsauftrag pain.001 erzeugt.', 'Ordre de paiement pain.001 généré.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function issues(): array
    {
        return [
            'TAXPAY.ISSUE.F24_NO_LINES' => ['Inserire almeno una riga.', 'Enter at least one line.', 'Mindestens eine Zeile erfassen.', 'Saisir au moins une ligne.'],
            'TAXPAY.ISSUE.F24_UNKNOWN_TAX_CODE' => ['Codice tributo {code} sconosciuto.', 'Unknown tax code {code}.', 'Unbekannter Steuercode {code}.', 'Code tribut {code} inconnu.'],
            'TAXPAY.ISSUE.F24_SECTION_NOT_ALLOWED' => ['La sezione {section} non è ammessa nel modello scelto.', 'The section {section} is not allowed in the chosen model.', 'Der Abschnitt {section} ist im gewählten Modell nicht zulässig.', 'La section {section} n’est pas admise dans le modèle choisi.'],
            'TAXPAY.ISSUE.F24_CODE_WRONG_SECTION' => ['Il codice {code} va indicato nella sezione {section}.', 'Code {code} belongs in the section {section}.', 'Der Code {code} gehört in den Abschnitt {section}.', 'Le code {code} doit figurer dans la section {section}.'],
            'TAXPAY.ISSUE.F24_LINE_EMPTY' => ['Il codice {code} non ha importi.', 'Code {code} has no amount.', 'Der Code {code} hat keinen Betrag.', 'Le code {code} n’a aucun montant.'],
            'TAXPAY.ISSUE.F24_LINE_DEBIT_AND_CREDIT' => ['Il codice {code} non può avere debito e credito sulla stessa riga.', 'Code {code} cannot have debit and credit on the same line.', 'Der Code {code} kann nicht Soll und Haben in derselben Zeile haben.', 'Le code {code} ne peut avoir débit et crédit sur la même ligne.'],
            'TAXPAY.ISSUE.F24_DEBIT_NOT_ALLOWED' => ['Il codice {code} non ammette importi a debito.', 'Code {code} does not allow debit amounts.', 'Der Code {code} lässt keine Sollbeträge zu.', 'Le code {code} n’admet pas de montants à débit.'],
            'TAXPAY.ISSUE.F24_CREDIT_NOT_ALLOWED' => ['Il codice {code} non ammette importi a credito.', 'Code {code} does not allow credit amounts.', 'Der Code {code} lässt keine Habenbeträge zu.', 'Le code {code} n’admet pas de montants à crédit.'],
            'TAXPAY.ISSUE.F24_FIELD_REQUIRED' => ['Il codice {code} richiede il campo {field}.', 'Code {code} requires the field {field}.', 'Der Code {code} erfordert das Feld {field}.', 'Le code {code} exige le champ {field}.'],
            'TAXPAY.ISSUE.F24_YEAR_FORMAT' => ['L’anno di riferimento del codice {code} deve avere 4 cifre.', 'The reference year of code {code} must have 4 digits.', 'Das Bezugsjahr des Codes {code} muss vierstellig sein.', 'L’année de référence du code {code} doit comporter 4 chiffres.'],
            'TAXPAY.ISSUE.F24_MODEL_NO_OFFSETS' => ['Il modello {model} non ammette compensazioni.', 'The model {model} does not allow offsets.', 'Das Modell {model} lässt keine Verrechnung zu.', 'Le modèle {model} n’admet pas de compensations.'],
            'TAXPAY.ISSUE.F24_NEGATIVE_BALANCE' => ['Il saldo finale non può essere negativo ({net}).', 'The final balance cannot be negative ({net}).', 'Der Endsaldo darf nicht negativ sein ({net}).', 'Le solde final ne peut pas être négatif ({net}).'],
            'TAXPAY.ISSUE.F24_OFFSET_REQUIRES_ENTRATEL' => ['Con compensazioni il pagamento va trasmesso via Entratel / Fisconline.', 'With offsets the payment must be sent through Entratel / Fisconline.', 'Bei Verrechnungen muss die Zahlung über Entratel / Fisconline übermittelt werden.', 'Avec des compensations, le paiement doit être transmis via Entratel / Fisconline.'],
            'TAXPAY.ISSUE.F24_OFFSET_BLOCKED_OVERDUE_ROLLS' => ['Compensazione bloccata: ruoli scaduti per {overdue} (Art. 37 DL 223/2006).', 'Offset blocked: overdue tax rolls of {overdue} (Art. 37 DL 223/2006).', 'Verrechnung gesperrt: fällige Steuerrollen über {overdue} (Art. 37 DL 223/2006).', 'Compensation bloquée : rôles échus de {overdue} (art. 37 DL 223/2006).'],
            'TAXPAY.ISSUE.CH_INSTALLMENT_OVERDUE' => ['L’acconto {number} era scaduto il {due} ed è ancora aperto.', 'Installment {number} was due on {due} and is still open.', 'Das Akonto {number} war am {due} fällig und ist noch offen.', 'L’acompte {number} était échu le {due} et reste ouvert.'],
            'TAXPAY.ISSUE.CH_QR_BILL_MISSING' => ['All’acconto {number} manca il QR-bill dell’autorità fiscale.', 'Installment {number} has no QR-bill of the tax authority.', 'Dem Akonto {number} fehlt die QR-Rechnung der Steuerbehörde.', 'L’acompte {number} n’a pas la QR-facture de l’autorité fiscale.'],
            'TAXPAY.ISSUE.F24_PROFILE_FISCAL_CODE' => ['Il codice fiscale del contribuente è obbligatorio.', 'The taxpayer fiscal code is required.', 'Die Steuernummer des Steuerpflichtigen ist erforderlich.', 'Le code fiscal du contribuable est obligatoire.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function documents(): array
    {
        return [
            'TAXPAY.DOC.TITLE' => ['MODELLO DI PAGAMENTO UNIFICATO F24', 'UNIFIED PAYMENT FORM F24', 'EINHEITLICHES ZAHLUNGSFORMULAR F24', 'FORMULAIRE DE PAIEMENT UNIFIÉ F24'],
            'TAXPAY.DOC.TAXPAYER' => ['CONTRIBUENTE', 'TAXPAYER', 'STEUERPFLICHTIGER', 'CONTRIBUABLE'],
            'TAXPAY.DOC.FISCAL_CODE' => ['Codice fiscale', 'Fiscal code', 'Steuernummer', 'Code fiscal'],
            'TAXPAY.DOC.VAT_NUMBER' => ['Partita IVA', 'VAT number', 'MWST-Nummer', 'Numéro de TVA'],
            'TAXPAY.DOC.NAME' => ['Cognome / denominazione', 'Surname / company name', 'Name / Firma', 'Nom / dénomination'],
            'TAXPAY.DOC.SECTION.erario' => ['SEZIONE ERARIO', 'TREASURY SECTION', 'ABSCHNITT STAATSKASSE', 'SECTION TRÉSOR'],
            'TAXPAY.DOC.SECTION.inps' => ['SEZIONE INPS', 'INPS SECTION', 'ABSCHNITT INPS', 'SECTION INPS'],
            'TAXPAY.DOC.SECTION.regioni' => ['SEZIONE REGIONI', 'REGIONS SECTION', 'ABSCHNITT REGIONEN', 'SECTION RÉGIONS'],
            'TAXPAY.DOC.SECTION.imu_local' => ['SEZIONE IMU E ALTRI TRIBUTI LOCALI', 'IMU AND OTHER LOCAL TAXES SECTION', 'ABSCHNITT IMU UND ÜBRIGE LOKALE STEUERN', 'SECTION IMU ET AUTRES IMPÔTS LOCAUX'],
            'TAXPAY.DOC.SECTION.inail' => ['SEZIONE INAIL', 'INAIL SECTION', 'ABSCHNITT INAIL', 'SECTION INAIL'],
            'TAXPAY.DOC.COL_CODE' => ['Codice tributo', 'Tax code', 'Steuercode', 'Code tribut'],
            'TAXPAY.DOC.COL_ENTITY' => ['Codice ente / sede', 'Entity / office code', 'Amts- / Stellencode', 'Code organisme / siège'],
            'TAXPAY.DOC.COL_INSTALLMENT' => ['Rateazione / mese', 'Installment / month', 'Rate / Monat', 'Échelonnement / mois'],
            'TAXPAY.DOC.COL_REFERENCE' => ['Matricola / riferimento', 'Registration / reference', 'Matrikel / Referenz', 'Matricule / référence'],
            'TAXPAY.DOC.COL_YEAR' => ['Anno di riferimento', 'Reference year', 'Bezugsjahr', 'Année de référence'],
            'TAXPAY.DOC.COL_DEBIT' => ['Importi a debito versati', 'Debit amounts paid', 'Bezahlte Sollbeträge', 'Montants à débit versés'],
            'TAXPAY.DOC.COL_CREDIT' => ['Importi a credito compensati', 'Credit amounts offset', 'Verrechnete Habenbeträge', 'Montants à crédit compensés'],
            'TAXPAY.DOC.SUBTOTAL' => ['Totale sezione', 'Section total', 'Abschnittssumme', 'Total de la section'],
            'TAXPAY.DOC.TOTAL_DEBIT' => ['Totale A', 'Total A', 'Total A', 'Total A'],
            'TAXPAY.DOC.TOTAL_CREDIT' => ['Totale B', 'Total B', 'Total B', 'Total B'],
            'TAXPAY.DOC.NET' => ['Saldo finale (A - B)', 'Final balance (A - B)', 'Endsaldo (A - B)', 'Solde final (A - B)'],
            'TAXPAY.DOC.PAYMENT_DATE' => ['Data di versamento', 'Payment date', 'Zahlungsdatum', 'Date de versement'],
            'TAXPAY.DOC.CHANNEL' => ['Canale di trasmissione', 'Transmission channel', 'Übermittlungskanal', 'Canal de transmission'],
            'TAXPAY.DOC.REFERENCE' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'TAXPAY.ACCOUNT.ENTRY' => ['Giroconto debiti tributari per F24 {reference}', 'Transfer of tax payables to F24 {reference}', 'Umbuchung der Steuerschulden auf F24 {reference}', 'Virement des dettes fiscales vers F24 {reference}'],
            'TAXPAY.ACCOUNT.PAYMENT' => ['Pagamento F24 {reference}', 'F24 payment {reference}', 'F24-Zahlung {reference}', 'Paiement F24 {reference}'],
            'TAXPAY.ACCOUNT.PENALTY' => ['Sanzioni e interessi da ravvedimento F24 {reference}', 'Ravvedimento penalties and interest F24 {reference}', 'Strafen und Zinsen aus Regularisierung F24 {reference}', 'Sanctions et intérêts de régularisation F24 {reference}'],
            'TAXPAY.DOC.PAIN_REMITTANCE' => ['{authority} {year} acconto {number}', '{authority} {year} installment {number}', '{authority} {year} Akonto {number}', '{authority} {year} acompte {number}'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function tiersAndAuthorities(): array
    {
        return [
            'TAXPAY.TIER.SPRINT' => ['Ravvedimento sprint (entro 14 giorni)', 'Sprint ravvedimento (within 14 days)', 'Sprint-Regularisierung (innert 14 Tagen)', 'Régularisation sprint (sous 14 jours)'],
            'TAXPAY.TIER.BREVE' => ['Ravvedimento breve (15-30 giorni)', 'Short ravvedimento (15-30 days)', 'Kurze Regularisierung (15-30 Tage)', 'Régularisation courte (15-30 jours)'],
            'TAXPAY.TIER.INTERMEDIO' => ['Ravvedimento intermedio (31-90 giorni)', 'Intermediate ravvedimento (31-90 days)', 'Mittlere Regularisierung (31-90 Tage)', 'Régularisation intermédiaire (31-90 jours)'],
            'TAXPAY.TIER.LUNGO' => ['Ravvedimento lungo (entro un anno)', 'Long ravvedimento (within one year)', 'Lange Regularisierung (innert eines Jahres)', 'Régularisation longue (dans l’année)'],
            'TAXPAY.TIER.LUNGHISSIMO_2Y' => ['Ravvedimento lunghissimo (entro due anni)', 'Very long ravvedimento (within two years)', 'Sehr lange Regularisierung (innert zwei Jahren)', 'Régularisation très longue (sous deux ans)'],
            'TAXPAY.TIER.LUNGHISSIMO_OVER_2Y' => ['Ravvedimento lunghissimo (oltre due anni)', 'Very long ravvedimento (over two years)', 'Sehr lange Regularisierung (über zwei Jahre)', 'Régularisation très longue (plus de deux ans)'],
            'TAXPAY.CH.AUTHORITY.IFD' => ['Imposta federale diretta (IFD)', 'Direct federal tax (IFD)', 'Direkte Bundessteuer (DBSt)', 'Impôt fédéral direct (IFD)'],
            'TAXPAY.CH.AUTHORITY.CANTONAL' => ['Imposte cantonali e comunali', 'Cantonal and municipal taxes', 'Kantons- und Gemeindesteuern', 'Impôts cantonaux et communaux'],
            'TAXPAY.CH.AUTHORITY.MWST_Q' => ['IVA ESTV — metodo effettivo trimestrale', 'ESTV VAT — effective method, quarterly', 'MWST ESTV — effektive Methode, quartalsweise', 'TVA AFC — méthode effective, trimestrielle'],
            'TAXPAY.CH.AUTHORITY.MWST_S' => ['IVA ESTV — aliquote saldo semestrali', 'ESTV VAT — net tax rates, semi-annual', 'MWST ESTV — Saldosteuersätze, halbjährlich', 'TVA AFC — taux de la dette fiscale nette, semestriel'],
            'TAXPAY.CH.AUTHORITY.VST' => ['Imposta preventiva 35% (Verrechnungssteuer)', 'Withholding tax 35% (Verrechnungssteuer)', 'Verrechnungssteuer 35%', 'Impôt anticipé 35%'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'TAXPAY.V.status.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'TAXPAY.V.status.validated' => ['Validata', 'Validated', 'Validiert', 'Validée'],
            'TAXPAY.V.status.exported' => ['Esportata', 'Exported', 'Exportiert', 'Exportée'],
            'TAXPAY.V.status.paid_reconciled' => ['Pagata e riconciliata', 'Paid and reconciled', 'Bezahlt und abgestimmt', 'Payée et rapprochée'],
            'TAXPAY.V.model.ordinario' => ['F24 Ordinario', 'F24 Ordinary', 'F24 Ordentlich', 'F24 Ordinaire'],
            'TAXPAY.V.model.semplificato' => ['F24 Semplificato', 'F24 Simplified', 'F24 Vereinfacht', 'F24 Simplifié'],
            'TAXPAY.V.model.accise' => ['F24 Accise', 'F24 Excise', 'F24 Verbrauchssteuern', 'F24 Accises'],
            'TAXPAY.V.channel.cbi_home_banking' => ['CBI Home Banking', 'CBI Home Banking', 'CBI Home Banking', 'CBI Home Banking'],
            'TAXPAY.V.channel.ade_f24_entratel' => ['Agenzia Entrate F24 / Entratel', 'Agenzia Entrate F24 / Entratel', 'Agenzia Entrate F24 / Entratel', 'Agenzia Entrate F24 / Entratel'],
            'TAXPAY.V.section.erario' => ['Erario', 'Treasury', 'Staatskasse', 'Trésor'],
            'TAXPAY.V.section.inps' => ['INPS', 'INPS', 'INPS', 'INPS'],
            'TAXPAY.V.section.regioni' => ['Regioni', 'Regions', 'Regionen', 'Régions'],
            'TAXPAY.V.section.imu_local' => ['IMU e tributi locali', 'IMU and local taxes', 'IMU und lokale Steuern', 'IMU et impôts locaux'],
            'TAXPAY.V.section.inail' => ['INAIL', 'INAIL', 'INAIL', 'INAIL'],
            'TAXPAY.V.tier.sprint_within_14_days' => ['Sprint (entro 14 giorni)', 'Sprint (within 14 days)', 'Sprint (innert 14 Tagen)', 'Sprint (sous 14 jours)'],
            'TAXPAY.V.tier.breve_15_30_days' => ['Breve (15-30 giorni)', 'Short (15-30 days)', 'Kurz (15-30 Tage)', 'Court (15-30 jours)'],
            'TAXPAY.V.tier.intermedio_31_90_days' => ['Intermedio (31-90 giorni)', 'Intermediate (31-90 days)', 'Mittel (31-90 Tage)', 'Intermédiaire (31-90 jours)'],
            'TAXPAY.V.tier.lungo_within_1_year' => ['Lungo (entro un anno)', 'Long (within one year)', 'Lang (innert eines Jahres)', 'Long (dans l’année)'],
            'TAXPAY.V.tier.lunghissimo_over_1_year' => ['Lunghissimo (oltre un anno)', 'Very long (over one year)', 'Sehr lang (über ein Jahr)', 'Très long (plus d’un an)'],
            'TAXPAY.V.authority.federal_direct_tax_ifd' => ['Imposta federale diretta (IFD)', 'Direct federal tax (IFD)', 'Direkte Bundessteuer (DBSt)', 'Impôt fédéral direct (IFD)'],
            'TAXPAY.V.authority.cantonal_and_municipal_tax' => ['Imposte cantonali e comunali', 'Cantonal and municipal taxes', 'Kantons- und Gemeindesteuern', 'Impôts cantonaux et communaux'],
            'TAXPAY.V.authority.estv_mwst' => ['IVA ESTV / AFC', 'ESTV / AFC VAT', 'MWST ESTV / EStV', 'TVA AFC'],
            'TAXPAY.V.authority.withholding_tax_verrechnungssteuer_35' => ['Imposta preventiva 35%', 'Withholding tax 35%', 'Verrechnungssteuer 35%', 'Impôt anticipé 35%'],
            'TAXPAY.V.vat.effective_quarterly' => ['Metodo effettivo (trimestrale)', 'Effective method (quarterly)', 'Effektive Methode (quartalsweise)', 'Méthode effective (trimestrielle)'],
            'TAXPAY.V.vat.saldo_net_tax_rate_semi_annual' => ['Aliquote saldo (semestrale)', 'Net tax rate (semi-annual)', 'Saldosteuersatz (halbjährlich)', 'Taux de la dette fiscale nette (semestriel)'],
            'TAXPAY.V.vat.not_applicable' => ['Non applicabile', 'Not applicable', 'Nicht anwendbar', 'Non applicable'],
            'TAXPAY.V.installment.planned' => ['Pianificato', 'Planned', 'Geplant', 'Planifié'],
            'TAXPAY.V.installment.billed' => ['Fatturato', 'Billed', 'Verrechnet', 'Facturé'],
            'TAXPAY.V.installment.partially_paid' => ['Pagato in parte', 'Partially paid', 'Teilweise bezahlt', 'Partiellement payé'],
            'TAXPAY.V.installment.paid' => ['Pagato', 'Paid', 'Bezahlt', 'Payé'],
            'TAXPAY.V.installment.overdue' => ['Scaduto', 'Overdue', 'Überfällig', 'En retard'],
            'TAXPAY.V.source.manual' => ['Manuale', 'Manual', 'Manuell', 'Manuel'],
            'TAXPAY.V.source.vat' => ['Liquidazione IVA', 'VAT settlement', 'MWST-Abrechnung', 'Liquidation de TVA'],
            'TAXPAY.V.source.withholding' => ['Ritenute d’acconto', 'Withholding taxes', 'Quellensteuern', 'Retenues à la source'],
            'TAXPAY.V.source.payroll' => ['Paghe e contributi', 'Payroll and contributions', 'Lohn und Beiträge', 'Paie et cotisations'],
            'TAXPAY.V.source.ravvedimento' => ['Ravvedimento operoso', 'Ravvedimento operoso', 'Regularisierung (Ravvedimento)', 'Régularisation (ravvedimento)'],
            'TAXPAY.V.source.credit' => ['Credito in compensazione', 'Credit offset', 'Verrechnungsguthaben', 'Crédit en compensation'],
            'TAXPAY.V.credit_type.vat_annual' => ['Credito IVA annuale', 'Annual VAT credit', 'Jährliches MWST-Guthaben', 'Crédit de TVA annuel'],
            'TAXPAY.V.credit_type.vat_quarterly' => ['Credito IVA infrannuale', 'Infra-annual VAT credit', 'Unterjähriges MWST-Guthaben', 'Crédit de TVA infra-annuel'],
            'TAXPAY.V.credit_type.income_advance' => ['Acconti IRPEF / IRES / IRAP', 'IRPEF / IRES / IRAP advances', 'IRPEF- / IRES- / IRAP-Akonti', 'Acomptes IRPEF / IRES / IRAP'],
            'TAXPAY.V.credit_type.research_development' => ['Credito ricerca e sviluppo', 'Research and development credit', 'Forschungs- und Entwicklungsguthaben', 'Crédit recherche et développement'],
            'TAXPAY.V.credit_type.tax_bonus' => ['Bonus fiscali', 'Tax bonuses', 'Steuerboni', 'Bonus fiscaux'],
            'TAXPAY.V.credit_type.other' => ['Altro credito', 'Other credit', 'Anderes Guthaben', 'Autre crédit'],
        ];
    }
}
