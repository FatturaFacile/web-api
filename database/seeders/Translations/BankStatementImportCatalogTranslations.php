<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Catalogue texts of the universal bank statement import (Mod 210): the label of every enumeration value (BANK_IMPORT.V.<ENUM>.<value>), the statement
 * fields of the column mapper (BANK_IMPORT.V.FIELD.<field>), the system rule names (BANK_IMPORT.RULE.<key>), the description of every system preset
 * (BANK_IMPORT.PRESET.<CODE>.DESC), the import warnings (BANK_IMPORT.WARN.<code>) and the API messages and error texts (BANK_IMPORT.MSG.<code>,
 * BANK_IMPORT.ERR.<code>, taken from lang/{locale}/bank_statement_import.php). Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT,
 * the German text de-CH and the French text fr-CH. Format and provider names and legal acronyms (MT940, BAI2, OFX, QIF, CSV, IBAN, QR-Reference, SCOR)
 * stay untranslated. Placeholders are written {name}. The screen texts are in BankStatementImportUiFrontendTranslations.
 */
final class BankStatementImportCatalogTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(self::values(), self::fields(), self::rules(), self::presets(), self::warnings());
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

        foreach (['messages' => 'BANK_IMPORT.MSG.', 'errors' => 'BANK_IMPORT.ERR.'] as $group => $prefix) {
            /** @var array<string, array<string, string>> $lang */
            $lang = require dirname(__DIR__, 3).'/lang/'.$locale.'/bank_statement_import.php';

            foreach ($lang[$group] as $code => $text) {
                // The API texts use :name placeholders, the clients {name}.
                $resolved[$prefix.$code] = (string) preg_replace('/:([a-z_]+)/', '{$1}', $text);
            }
        }

        return $resolved;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'BANK_IMPORT.V.FILE_FORMAT.mt940' => ['SWIFT MT940', 'SWIFT MT940', 'SWIFT MT940', 'SWIFT MT940'],
            'BANK_IMPORT.V.FILE_FORMAT.mt942' => ['SWIFT MT942', 'SWIFT MT942', 'SWIFT MT942', 'SWIFT MT942'],
            'BANK_IMPORT.V.FILE_FORMAT.bai2' => ['BAI2', 'BAI2', 'BAI2', 'BAI2'],
            'BANK_IMPORT.V.FILE_FORMAT.ofx' => ['OFX', 'OFX', 'OFX', 'OFX'],
            'BANK_IMPORT.V.FILE_FORMAT.qif' => ['QIF', 'QIF', 'QIF', 'QIF'],
            'BANK_IMPORT.V.FILE_FORMAT.csv' => ['CSV', 'CSV', 'CSV', 'CSV'],
            'BANK_IMPORT.V.FILE_FORMAT.xlsx' => ['Excel (xlsx, xls, ods)', 'Excel (xlsx, xls, ods)', 'Excel (xlsx, xls, ods)', 'Excel (xlsx, xls, ods)'],

            'BANK_IMPORT.V.PROVIDER_TYPE.bank' => ['Banca', 'Bank', 'Bank', 'Banque'],
            'BANK_IMPORT.V.PROVIDER_TYPE.credit_card' => ['Carta di credito', 'Credit card', 'Kreditkarte', 'Carte de crédit'],
            'BANK_IMPORT.V.PROVIDER_TYPE.fintech' => ['Fintech', 'Fintech', 'Fintech', 'Fintech'],
            'BANK_IMPORT.V.PROVIDER_TYPE.psp' => ['Acquirer / PSP', 'Acquirer / PSP', 'Acquirer / PSP', 'Acquéreur / PSP'],

            'BANK_IMPORT.V.AMOUNT_MODE.single_signed' => ['Importo unico con segno', 'Single signed amount', 'Ein Betrag mit Vorzeichen', 'Montant unique signé'],
            'BANK_IMPORT.V.AMOUNT_MODE.separate_debit_credit' => ['Colonne dare e avere separate', 'Separate debit and credit columns', 'Getrennte Soll- und Haben-Spalten', 'Colonnes débit et crédit séparées'],
            'BANK_IMPORT.V.AMOUNT_MODE.sign_column' => ['Importo più colonna segno (CR/DR, +/-)', 'Amount plus sign column (CR/DR, +/-)', 'Betrag plus Vorzeichenspalte (CR/DR, +/-)', 'Montant plus colonne de signe (CR/DR, +/-)'],

            'BANK_IMPORT.V.MATCH_FIELD.description' => ['Causale', 'Description', 'Verwendungszweck', 'Libellé'],
            'BANK_IMPORT.V.MATCH_FIELD.reference' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'BANK_IMPORT.V.MATCH_FIELD.counterparty_name' => ['Controparte', 'Counterparty', 'Gegenpartei', 'Contrepartie'],
            'BANK_IMPORT.V.MATCH_FIELD.counterparty_iban' => ['IBAN della controparte', 'Counterparty IBAN', 'IBAN der Gegenpartei', 'IBAN de la contrepartie'],
            'BANK_IMPORT.V.MATCH_FIELD.any' => ['Tutti i campi', 'Any field', 'Alle Felder', 'Tous les champs'],

            'BANK_IMPORT.V.ACTION_TYPE.extract_invoice_ref' => ['Estrai il numero fattura', 'Extract the invoice number', 'Rechnungsnummer extrahieren', 'Extraire le numéro de facture'],
            'BANK_IMPORT.V.ACTION_TYPE.extract_qr_scor_ref' => ['Estrai il riferimento QR / SCOR', 'Extract the QR / SCOR reference', 'QR- / SCOR-Referenz extrahieren', 'Extraire la référence QR / SCOR'],
            'BANK_IMPORT.V.ACTION_TYPE.extract_customer_code' => ['Estrai il codice cliente', 'Extract the customer code', 'Kundencode extrahieren', 'Extraire le code client'],
            'BANK_IMPORT.V.ACTION_TYPE.direct_gl_posting' => ['Registra direttamente sul conto', 'Post directly to the ledger account', 'Direkt auf das Sachkonto buchen', 'Comptabiliser directement sur le compte'],
            'BANK_IMPORT.V.ACTION_TYPE.extract_bank_fee' => ['Estrai la commissione bancaria', 'Extract the bank fee', 'Bankgebühr extrahieren', 'Extraire les frais bancaires'],
            'BANK_IMPORT.V.ACTION_TYPE.fx_difference' => ['Differenza cambio', 'FX difference', 'Kursdifferenz', 'Écart de change'],
            'BANK_IMPORT.V.ACTION_TYPE.ignore_line' => ['Ignora la riga', 'Ignore the line', 'Zeile ignorieren', 'Ignorer la ligne'],

            'BANK_IMPORT.V.POSTING_MODE.reconciliation_queue' => ['Coda di riconciliazione (Mod 012)', 'Reconciliation queue (Mod 012)', 'Abstimmungswarteschlange (Mod 012)', 'File de rapprochement (Mod 012)'],
            'BANK_IMPORT.V.POSTING_MODE.direct_gl' => ['Registrazione diretta in contabilità', 'Direct ledger posting', 'Direkte Hauptbuchbuchung', 'Écriture comptable directe'],
            'BANK_IMPORT.V.POSTING_MODE.ignored' => ['Ignorata', 'Ignored', 'Ignoriert', 'Ignorée'],

            'BANK_IMPORT.V.RECON_STATUS.pending' => ['Da riconciliare', 'Pending', 'Offen', 'En attente'],
            'BANK_IMPORT.V.RECON_STATUS.auto_matched' => ['Riconciliata automaticamente', 'Matched automatically', 'Automatisch abgestimmt', 'Rapprochée automatiquement'],
            'BANK_IMPORT.V.RECON_STATUS.manually_matched' => ['Riconciliata manualmente', 'Matched manually', 'Manuell abgestimmt', 'Rapprochée manuellement'],
            'BANK_IMPORT.V.RECON_STATUS.posted_direct' => ['Registrata direttamente', 'Posted directly', 'Direkt gebucht', 'Comptabilisée directement'],
            'BANK_IMPORT.V.RECON_STATUS.ignored' => ['Ignorata', 'Ignored', 'Ignoriert', 'Ignorée'],

            'BANK_IMPORT.V.BATCH_STATUS.imported' => ['Importato', 'Imported', 'Importiert', 'Importé'],
            'BANK_IMPORT.V.BATCH_STATUS.partially_imported' => ['Importato in parte', 'Partially imported', 'Teilweise importiert', 'Partiellement importé'],
            'BANK_IMPORT.V.BATCH_STATUS.failed' => ['Non riuscito', 'Failed', 'Fehlgeschlagen', 'Échoué'],
            'BANK_IMPORT.V.BATCH_STATUS.reconciled' => ['Riconciliato', 'Reconciled', 'Abgestimmt', 'Rapproché'],

            'BANK_IMPORT.V.BALANCE_STATUS.verified' => ['Quadratura verificata', 'Balance verified', 'Saldo geprüft', 'Solde vérifié'],
            'BANK_IMPORT.V.BALANCE_STATUS.mismatch' => ['Differenza di saldo', 'Balance mismatch', 'Saldodifferenz', 'Écart de solde'],
            'BANK_IMPORT.V.BALANCE_STATUS.not_verifiable' => ['Non verificabile', 'Not verifiable', 'Nicht prüfbar', 'Non vérifiable'],

            'BANK_IMPORT.V.FEE_MODE.net_in_amount' => ['L\'importo è già al netto della commissione', 'The amount is already net of the fee', 'Der Betrag ist bereits abzüglich der Gebühr', 'Le montant est déjà net des frais'],
            'BANK_IMPORT.V.FEE_MODE.gross_in_amount' => ['L\'importo è lordo: la commissione viene dedotta', 'The amount is gross: the fee is deducted', 'Der Betrag ist brutto: die Gebühr wird abgezogen', 'Le montant est brut : les frais sont déduits'],

            'BANK_IMPORT.V.DIRECTION.credit' => ['Avere (entrata)', 'Credit (money in)', 'Haben (Eingang)', 'Crédit (entrée)'],
            'BANK_IMPORT.V.DIRECTION.debit' => ['Dare (uscita)', 'Debit (money out)', 'Soll (Ausgang)', 'Débit (sortie)'],
            'BANK_IMPORT.V.DIRECTION.any' => ['Entrambe', 'Both', 'Beide', 'Les deux'],

            'BANK_IMPORT.V.ENCODING.auto' => ['Rilevamento automatico', 'Detect automatically', 'Automatisch erkennen', 'Détection automatique'],
            'BANK_IMPORT.V.ENCODING.UTF-8' => ['UTF-8', 'UTF-8', 'UTF-8', 'UTF-8'],
            'BANK_IMPORT.V.ENCODING.ISO-8859-1' => ['ISO-8859-1', 'ISO-8859-1', 'ISO-8859-1', 'ISO-8859-1'],
            'BANK_IMPORT.V.ENCODING.Windows-1252' => ['Windows-1252', 'Windows-1252', 'Windows-1252', 'Windows-1252'],

            'BANK_IMPORT.V.DELIMITER.auto' => ['Rilevamento automatico', 'Detect automatically', 'Automatisch erkennen', 'Détection automatique'],
            'BANK_IMPORT.V.DELIMITER.comma' => ['Virgola ( , )', 'Comma ( , )', 'Komma ( , )', 'Virgule ( , )'],
            'BANK_IMPORT.V.DELIMITER.semicolon' => ['Punto e virgola ( ; )', 'Semicolon ( ; )', 'Strichpunkt ( ; )', 'Point-virgule ( ; )'],
            'BANK_IMPORT.V.DELIMITER.tab' => ['Tabulazione', 'Tab', 'Tabulator', 'Tabulation'],
            'BANK_IMPORT.V.DELIMITER.pipe' => ['Barra verticale ( | )', 'Pipe ( | )', 'Senkrechter Strich ( | )', 'Barre verticale ( | )'],

            'BANK_IMPORT.V.NUMBER_FORMAT.swiss' => ['Svizzero (1\'234.56)', 'Swiss (1\'234.56)', 'Schweizer Format (1\'234.56)', 'Format suisse (1\'234.56)'],
            'BANK_IMPORT.V.NUMBER_FORMAT.european' => ['Europeo / italiano (1.234,56)', 'European / Italian (1.234,56)', 'Europäisch / italienisch (1.234,56)', 'Européen / italien (1.234,56)'],
            'BANK_IMPORT.V.NUMBER_FORMAT.us' => ['Anglosassone (1,234.56)', 'US / UK (1,234.56)', 'Angelsächsisch (1,234.56)', 'Anglo-saxon (1,234.56)'],
            'BANK_IMPORT.V.NUMBER_FORMAT.plain_comma' => ['Senza migliaia, virgola (1234,56)', 'No thousands, comma (1234,56)', 'Ohne Tausender, Komma (1234,56)', 'Sans milliers, virgule (1234,56)'],
            'BANK_IMPORT.V.NUMBER_FORMAT.plain_dot' => ['Senza migliaia, punto (1234.56)', 'No thousands, dot (1234.56)', 'Ohne Tausender, Punkt (1234.56)', 'Sans milliers, point (1234.56)'],

            'BANK_IMPORT.V.DATE_FORMAT.auto' => ['Rilevamento automatico', 'Detect automatically', 'Automatisch erkennen', 'Détection automatique'],
            'BANK_IMPORT.V.DATE_FORMAT.iso' => ['ISO 8601 (data o data e ora)', 'ISO 8601 (date or timestamp)', 'ISO 8601 (Datum oder Zeitstempel)', 'ISO 8601 (date ou horodatage)'],
            'BANK_IMPORT.V.DATE_FORMAT.excel_serial' => ['Numero seriale di Excel', 'Excel serial number', 'Excel-Seriennummer', 'Numéro de série Excel'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'BANK_IMPORT.V.FIELD.booking_date' => ['Data contabile', 'Booking date', 'Buchungsdatum', 'Date comptable'],
            'BANK_IMPORT.V.FIELD.value_date' => ['Data valuta', 'Value date', 'Valutadatum', 'Date de valeur'],
            'BANK_IMPORT.V.FIELD.amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'BANK_IMPORT.V.FIELD.debit_amount' => ['Importo dare', 'Debit amount', 'Sollbetrag', 'Montant débit'],
            'BANK_IMPORT.V.FIELD.credit_amount' => ['Importo avere', 'Credit amount', 'Habenbetrag', 'Montant crédit'],
            'BANK_IMPORT.V.FIELD.sign' => ['Segno (CR/DR)', 'Sign (CR/DR)', 'Vorzeichen (CR/DR)', 'Signe (CR/DR)'],
            'BANK_IMPORT.V.FIELD.currency' => ['Divisa', 'Currency', 'Währung', 'Devise'],
            'BANK_IMPORT.V.FIELD.description' => ['Causale', 'Description', 'Verwendungszweck', 'Libellé'],
            'BANK_IMPORT.V.FIELD.reference' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'BANK_IMPORT.V.FIELD.counterparty_name' => ['Controparte', 'Counterparty', 'Gegenpartei', 'Contrepartie'],
            'BANK_IMPORT.V.FIELD.counterparty_iban' => ['IBAN della controparte', 'Counterparty IBAN', 'IBAN der Gegenpartei', 'IBAN de la contrepartie'],
            'BANK_IMPORT.V.FIELD.fee_amount' => ['Commissione', 'Fee', 'Gebühr', 'Frais'],
            'BANK_IMPORT.V.FIELD.original_amount' => ['Importo originale', 'Original amount', 'Originalbetrag', 'Montant d\'origine'],
            'BANK_IMPORT.V.FIELD.original_currency' => ['Divisa originale', 'Original currency', 'Originalwährung', 'Devise d\'origine'],
            'BANK_IMPORT.V.FIELD.exchange_rate' => ['Tasso di cambio', 'Exchange rate', 'Wechselkurs', 'Taux de change'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function rules(): array
    {
        return [
            'BANK_IMPORT.RULE.BANK_FEES' => ['Commissioni e spese di banca e di carta', 'Bank and card fees', 'Bank- und Kartengebühren', 'Frais bancaires et de carte'],
            'BANK_IMPORT.RULE.INVOICE_REFERENCE' => ['Numero fattura nella causale', 'Invoice number in the narrative', 'Rechnungsnummer im Verwendungszweck', 'Numéro de facture dans le libellé'],
            'BANK_IMPORT.RULE.CUSTOMER_CODE' => ['Codice cliente nella causale', 'Customer code in the narrative', 'Kundencode im Verwendungszweck', 'Code client dans le libellé'],
            'BANK_IMPORT.RULE.FX_DIFFERENCE' => ['Differenza cambio (assegna il conto, poi attiva)', 'FX difference (assign the ledger account, then activate)', 'Kursdifferenz (Sachkonto zuweisen, dann aktivieren)', 'Écart de change (attribuer le compte, puis activer)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function presets(): array
    {
        $note = [
            'Le intestazioni vanno verificate con un export reale prima del primo import: duplica il preset per correggerle.',
            'Check the headers against a real export before the first import: clone the preset to correct them.',
            'Die Spaltenüberschriften vor dem ersten Import mit einem echten Export prüfen: Vorlage duplizieren, um sie zu korrigieren.',
            'Vérifiez les en-têtes avec un export réel avant le premier import : dupliquez le modèle pour les corriger.',
        ];
        $describe = static fn (array $text): array => [$text[0].' '.$note[0], $text[1].' '.$note[1], $text[2].' '.$note[2], $text[3].' '.$note[3]];

        return [
            'BANK_IMPORT.PRESET.VISECA.DESC' => $describe(['Estratto conto della carta Viseca in CSV (separatore punto e virgola, date gg.mm.aaaa, importi svizzeri).', 'Viseca card statement as CSV (semicolon, dd.mm.yyyy dates, Swiss amounts).', 'Viseca-Kartenabrechnung als CSV (Strichpunkt, Daten tt.mm.jjjj, Schweizer Beträge).', 'Relevé de carte Viseca en CSV (point-virgule, dates jj.mm.aaaa, montants suisses).']),
            'BANK_IMPORT.PRESET.CORNERCARD.DESC' => $describe(['Estratto conto della carta Cornèr in CSV (importi svizzeri, spese positive).', 'Cornèr card statement as CSV (Swiss amounts, purchases shown positive).', 'Cornèr-Kartenabrechnung als CSV (Schweizer Beträge, Belastungen positiv).', 'Relevé de carte Cornèr en CSV (montants suisses, achats positifs).']),
            'BANK_IMPORT.PRESET.SWISSCARD.DESC' => $describe(['Estratto conto Swisscard in CSV con colonne dare e avere separate.', 'Swisscard statement as CSV with separate debit and credit columns.', 'Swisscard-Abrechnung als CSV mit getrennten Soll- und Haben-Spalten.', 'Relevé Swisscard en CSV avec colonnes débit et crédit séparées.']),
            'BANK_IMPORT.PRESET.TWINT_ACQUIRING.DESC' => $describe(['Liquidazione commercianti TWINT in CSV: importo netto e commissione TWINT, importo lordo = netto + commissione.', 'TWINT merchant settlement as CSV: net amount and TWINT fee, gross = net + fee.', 'TWINT-Händlerabrechnung als CSV: Nettobetrag und TWINT-Gebühr, brutto = netto + Gebühr.', 'Décompte marchand TWINT en CSV : montant net et frais TWINT, brut = net + frais.']),
            'BANK_IMPORT.PRESET.NEXI.DESC' => $describe(['Estratto conto Nexi (carta aziendale e acquiring POS) in CSV, importi all\'italiana.', 'Nexi statement (corporate card and POS acquiring) as CSV, Italian number format.', 'Nexi-Abrechnung (Firmenkarte und POS-Acquiring) als CSV, italienisches Zahlenformat.', 'Relevé Nexi (carte d\'entreprise et acquiring TPE) en CSV, format numérique italien.']),
            'BANK_IMPORT.PRESET.AMERICAN_EXPRESS.DESC' => $describe(['Estratto conto American Express in CSV (spese positive, migliaia con la virgola).', 'American Express statement as CSV (charges shown positive, comma thousands).', 'American-Express-Abrechnung als CSV (Belastungen positiv, Tausender mit Komma).', 'Relevé American Express en CSV (débits positifs, milliers avec virgule).']),
            'BANK_IMPORT.PRESET.PAYPAL.DESC' => $describe(['Attività PayPal Business in CSV: la colonna netto è l\'importo, la commissione è separata, ID transazione come riferimento.', 'PayPal Business activity as CSV: the net column is the amount, the fee is kept apart, transaction ID as reference.', 'PayPal-Business-Aktivität als CSV: die Nettospalte ist der Betrag, die Gebühr getrennt, Transaktionscode als Referenz.', 'Activité PayPal Business en CSV : la colonne net est le montant, les frais sont à part, l\'ID de transaction sert de référence.']),
            'BANK_IMPORT.PRESET.STRIPE.DESC' => $describe(['Movimenti di saldo Stripe in CSV: netto, commissione, valuta e ID del movimento.', 'Stripe balance transactions as CSV: net, fee, currency and transaction ID.', 'Stripe-Guthabentransaktionen als CSV: Netto, Gebühr, Währung und Transaktions-ID.', 'Transactions de solde Stripe en CSV : net, frais, devise et ID de transaction.']),
            'BANK_IMPORT.PRESET.WISE_BUSINESS.DESC' => $describe(['Estratto conto multivaluta Wise Business in CSV: importo, commissioni totali, tasso di cambio e riferimento di pagamento.', 'Wise Business multi-currency statement as CSV: amount, total fees, exchange rate and payment reference.', 'Wise-Business-Mehrwährungsauszug als CSV: Betrag, Gesamtgebühren, Wechselkurs und Zahlungsreferenz.', 'Relevé multidevise Wise Business en CSV : montant, frais totaux, taux de change et référence de paiement.']),
            'BANK_IMPORT.PRESET.WISE_BUSINESS_MT940.DESC' => [
                'Estratto conto Wise Business in formato SWIFT MT940, letto senza associazione di colonne.',
                'Wise Business statement in SWIFT MT940 format, read without a column mapping.',
                'Wise-Business-Kontoauszug im SWIFT-MT940-Format, ohne Spaltenzuordnung gelesen.',
                'Relevé Wise Business au format SWIFT MT940, lu sans association de colonnes.',
            ],
            'BANK_IMPORT.PRESET.REVOLUT_BUSINESS.DESC' => $describe(['Estratto conto multivaluta Revolut Business in CSV: data di completamento, importo e commissione (dedotta dal saldo).', 'Revolut Business multi-currency statement as CSV: completed date, amount and fee (deducted from the balance).', 'Revolut-Business-Mehrwährungsauszug als CSV: Abschlussdatum, Betrag und Gebühr (vom Saldo abgezogen).', 'Relevé multidevise Revolut Business en CSV : date d\'exécution, montant et frais (déduits du solde).']),
            'BANK_IMPORT.PRESET.REVOLUT_BUSINESS_MT940.DESC' => [
                'Estratto conto Revolut Business in formato SWIFT MT940, letto senza associazione di colonne.',
                'Revolut Business statement in SWIFT MT940 format, read without a column mapping.',
                'Revolut-Business-Kontoauszug im SWIFT-MT940-Format, ohne Spaltenzuordnung gelesen.',
                'Relevé Revolut Business au format SWIFT MT940, lu sans association de colonnes.',
            ],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function warnings(): array
    {
        return [
            'BANK_IMPORT.WARN.other_accounts_skipped' => ['Il file contiene anche estratti di altri conti: sono stati ignorati.', 'The file also holds statements of other accounts: they were skipped.', 'Die Datei enthält auch Auszüge anderer Konten: sie wurden übersprungen.', 'Le fichier contient aussi des relevés d\'autres comptes : ils ont été ignorés.'],
            'BANK_IMPORT.WARN.other_currencies_skipped' => ['Il file contiene anche estratti in altre valute: sono stati ignorati.', 'The file also holds statements in other currencies: they were skipped.', 'Die Datei enthält auch Auszüge in anderen Währungen: sie wurden übersprungen.', 'Le fichier contient aussi des relevés dans d\'autres devises : ils ont été ignorés.'],
            'BANK_IMPORT.WARN.statement_gap' => ['Il saldo finale di un estratto non coincide con il saldo iniziale del successivo: potrebbe mancare un periodo.', 'The closing balance of a statement differs from the opening balance of the next: a period may be missing.', 'Der Schlusssaldo eines Auszugs weicht vom Anfangssaldo des nächsten ab: möglicherweise fehlt ein Zeitraum.', 'Le solde final d\'un relevé diffère du solde initial du suivant : une période manque peut-être.'],
            'BANK_IMPORT.WARN.account_mismatch' => ['L\'IBAN dell\'estratto non coincide con quello del conto bancario selezionato.', 'The IBAN of the statement differs from the IBAN of the selected bank account.', 'Die IBAN des Auszugs weicht von der IBAN des gewählten Bankkontos ab.', 'L\'IBAN du relevé diffère de celui du compte bancaire sélectionné.'],
            'BANK_IMPORT.WARN.currency_mismatch' => ['La valuta dell\'estratto ({detail}) non coincide con quella del conto bancario selezionato.', 'The statement currency ({detail}) differs from the currency of the selected bank account.', 'Die Währung des Auszugs ({detail}) weicht von der Währung des gewählten Bankkontos ab.', 'La devise du relevé ({detail}) diffère de celle du compte bancaire sélectionné.'],
            'BANK_IMPORT.WARN.balance_not_in_file' => ['Il file non riporta saldo iniziale o finale: la quadratura non può essere verificata.', 'The file carries no opening or closing balance: the balance cannot be verified.', 'Die Datei enthält keinen Anfangs- oder Schlusssaldo: die Saldoprüfung ist nicht möglich.', 'Le fichier ne contient pas de solde initial ou final : le solde ne peut pas être vérifié.'],
            'BANK_IMPORT.WARN.rule_error' => ['Una regola non è stata eseguita: {detail}', 'A rule could not run: {detail}', 'Eine Regel konnte nicht ausgeführt werden: {detail}', 'Une règle n\'a pas pu s\'exécuter : {detail}'],
            'BANK_IMPORT.WARN.handoff_failed' => ['I movimenti sono stati salvati, ma l\'invio alla riconciliazione bancaria (Mod 012) non è riuscito.', 'The movements were saved, but sending them to the bank reconciliation (Mod 012) failed.', 'Die Umsätze wurden gespeichert, die Übergabe an die Bankabstimmung (Mod 012) ist jedoch fehlgeschlagen.', 'Les mouvements ont été enregistrés, mais leur envoi au rapprochement bancaire (Mod 012) a échoué.'],
            'BANK_IMPORT.WARN.tabular_optional_column_missing' => ['Il file non ha la colonna facoltativa «{detail}»: il campo resta vuoto.', 'The file has no optional column for "{detail}": the field stays empty.', 'Die Datei hat keine optionale Spalte für «{detail}»: das Feld bleibt leer.', 'Le fichier n\'a pas de colonne facultative pour « {detail} » : le champ reste vide.'],
            'BANK_IMPORT.WARN.bai2_missing_account_trailer' => ['Manca il record di chiusura conto (49) nel file BAI2.', 'The BAI2 file has no account trailer record (49).', 'In der BAI2-Datei fehlt der Kontoabschlusssatz (49).', 'Le fichier BAI2 n\'a pas d\'enregistrement de fin de compte (49).'],
            'BANK_IMPORT.WARN.bai2_control_total_mismatch' => ['Il totale di controllo del record 49 non coincide con la somma dei movimenti.', 'The control total of record 49 differs from the sum of the amounts.', 'Die Kontrollsumme des Satzes 49 weicht von der Summe der Beträge ab.', 'Le total de contrôle de l\'enregistrement 49 diffère de la somme des montants.'],
            'BANK_IMPORT.WARN.bai2_record_count_mismatch' => ['Il numero di record del record 49 non coincide con quelli letti.', 'The record count of record 49 differs from the records read.', 'Die Satzanzahl des Satzes 49 weicht von den gelesenen Sätzen ab.', 'Le nombre d\'enregistrements du 49 diffère de celui des enregistrements lus.'],
            'BANK_IMPORT.WARN.bai2_unclassified_type_code' => ['Il codice tipo BAI {detail} non indica se è un\'entrata o un\'uscita: è stato trattato come entrata.', 'The BAI type code {detail} does not say whether it is a credit or a debit: it was treated as a credit.', 'Der BAI-Typcode {detail} sagt nicht, ob es ein Eingang oder Ausgang ist: er wurde als Eingang behandelt.', 'Le code type BAI {detail} n\'indique pas s\'il s\'agit d\'un crédit ou d\'un débit : il a été traité comme un crédit.'],
        ];
    }
}
