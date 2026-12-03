<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;
use Modules\PrintDesigner\Domain\Services\BindingCatalog;

/**
 * Catalogue texts of the print designer (issue 388): the labels of the enumerations (document types, sheets, zones, data types, element types), the
 * binding field categories and every standard binding field (`PRINTD.FIELD.<path with underscores>`), the table column captions and the texts of the
 * layout violations and API errors. The violation, error and column texts are read from lang/<locale>/print_designer.php (one source) with the
 * placeholders written {name}. Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT. The screens of the designer are
 * PrintDesignerUiFrontendTranslations (PRINTD.UI.*).
 */
final class PrintDesignerCatalogFrontendTranslations
{
    private const array LOCALES = ['it', 'en', 'de', 'fr'];

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(self::enumerations(), self::categories(), self::fields(), self::fromLang('violations', 'VIOLATION'), self::fromLang('errors', 'ERR'), self::fromLang('columns', 'COL'), self::captionFields());
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = array_search($locale, self::LOCALES, true);

        if ($index === false) {
            throw new InvalidArgumentException("Unsupported locale [{$locale}].");
        }

        $resolved = [];

        foreach (self::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        return $resolved;
    }

    /**
     * The texts of a section of lang/<locale>/print_designer.php, `:name` becoming `{name}`.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fromLang(string $section, string $prefix): array
    {
        $texts = [];

        foreach (self::LOCALES as $index => $locale) {
            $lines = require dirname(__DIR__, 3).'/lang/'.$locale.'/print_designer.php';

            foreach ($lines[$section] as $key => $text) {
                $texts[$key][$index] = (string) preg_replace('/:([a-z_]+)/', '{$1}', (string) $text);
            }
        }

        $rows = [];

        foreach ($texts as $key => $tuple) {
            ksort($tuple);
            $rows['PRINTD.'.$prefix.'.'.$key] = [$tuple[0], $tuple[1], $tuple[2], $tuple[3]];
        }

        return $rows;
    }

    /**
     * The captions of the recipient language double as the labels of the `Caption.*` binding fields (`PRINTD.FIELD.Caption_PaymentTerms`).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function captionFields(): array
    {
        $rows = [];

        foreach (BindingCatalog::CAPTIONS as $caption) {
            $tuple = [];

            foreach (self::LOCALES as $index => $locale) {
                $lines = require dirname(__DIR__, 3).'/lang/'.$locale.'/print_designer.php';
                $tuple[$index] = (string) $lines['captions'][BindingCatalog::captionLangKey($caption)];
            }

            $rows[BindingCatalog::translationKey('Caption.'.$caption)] = [$tuple[0], $tuple[1], $tuple[2], $tuple[3]];
        }

        return $rows;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return [
            'PRINTD.DOCTYPE.invoice' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'PRINTD.DOCTYPE.quote' => ['Offerta', 'Quote', 'Offerte', 'Devis'],
            'PRINTD.DOCTYPE.delivery_note_ddt' => ['DDT (documento di trasporto)', 'Delivery note (DDT)', 'Lieferschein (DDT)', 'Bon de livraison (DDT)'],
            'PRINTD.DOCTYPE.dunning_letter' => ['Sollecito di pagamento', 'Dunning letter', 'Mahnung', 'Lettre de rappel'],
            'PRINTD.DOCTYPE.payslip' => ['Cedolino paga', 'Payslip', 'Lohnabrechnung', 'Fiche de paie'],
            'PRINTD.DOCTYPE.zpl_label' => ['Etichetta ZPL', 'ZPL label', 'ZPL-Etikett', 'Étiquette ZPL'],
            'PRINTD.DOCTYPE.funeral_poster' => ['Manifesto funebre', 'Funeral poster', 'Traueranzeige-Plakat', 'Affiche funéraire'],
            'PRINTD.PAGESIZE.a4' => ['A4 (210 × 297 mm)', 'A4 (210 × 297 mm)', 'A4 (210 × 297 mm)', 'A4 (210 × 297 mm)'],
            'PRINTD.PAGESIZE.a5' => ['A5 (148 × 210 mm)', 'A5 (148 × 210 mm)', 'A5 (148 × 210 mm)', 'A5 (148 × 210 mm)'],
            'PRINTD.PAGESIZE.thermal_80mm' => ['Termico 80 mm', 'Thermal 80 mm', 'Thermo 80 mm', 'Thermique 80 mm'],
            'PRINTD.PAGESIZE.custom_label' => ['Etichetta personalizzata', 'Custom label', 'Benutzerdefiniertes Etikett', 'Étiquette personnalisée'],
            'PRINTD.ORIENTATION.portrait' => ['Verticale', 'Portrait', 'Hochformat', 'Portrait'],
            'PRINTD.ORIENTATION.landscape' => ['Orizzontale', 'Landscape', 'Querformat', 'Paysage'],
            'PRINTD.ZONE.swiss_qr_bill_bottom_105mm' => [
                'Sezione di pagamento QR-bill svizzera (105 mm)', 'Swiss QR-bill payment part (105 mm)', 'Schweizer QR-Rechnung, Zahlteil (105 mm)', 'Section paiement QR-facture suisse (105 mm)',
            ],
            'PRINTD.ZONE.italian_fattura_pa_courtesy_footer' => [
                'Piè di pagina copia di cortesia FatturaPA', 'FatturaPA courtesy copy footer', 'Fusszeile der Kulanzkopie FatturaPA', 'Pied de page de la copie de courtoisie FatturaPA',
            ],
            'PRINTD.DATATYPE.string' => ['Testo', 'Text', 'Text', 'Texte'],
            'PRINTD.DATATYPE.currency' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'PRINTD.DATATYPE.date' => ['Data', 'Date', 'Datum', 'Date'],
            'PRINTD.DATATYPE.number' => ['Numero', 'Number', 'Zahl', 'Nombre'],
            'PRINTD.DATATYPE.qr_code' => ['Codice QR', 'QR code', 'QR-Code', 'Code QR'],
            'PRINTD.DATATYPE.barcode' => ['Codice a barre', 'Barcode', 'Barcode', 'Code-barres'],
            'PRINTD.DATATYPE.image' => ['Immagine', 'Image', 'Bild', 'Image'],
            'PRINTD.DATATYPE.html_rich_text' => ['Testo formattato', 'Rich text', 'Formatierter Text', 'Texte enrichi'],
            'PRINTD.DATATYPE.boolean' => ['Sì / No', 'Yes / No', 'Ja / Nein', 'Oui / Non'],
            'PRINTD.FORMAT.pdf' => ['PDF', 'PDF', 'PDF', 'PDF'],
            'PRINTD.FORMAT.zpl' => ['ZPL II', 'ZPL II', 'ZPL II', 'ZPL II'],
            'PRINTD.FORMAT.escpos' => ['ESC/POS', 'ESC/POS', 'ESC/POS', 'ESC/POS'],
            'PRINTD.ELEMENT.text' => ['Testo', 'Text', 'Text', 'Texte'],
            'PRINTD.ELEMENT.rich_text' => ['Testo formattato', 'Rich text block', 'Formatierter Textblock', 'Bloc de texte enrichi'],
            'PRINTD.ELEMENT.field' => ['Campo dati', 'Data field', 'Datenfeld', 'Champ de données'],
            'PRINTD.ELEMENT.table' => ['Tabella righe documento', 'Line-items table', 'Positionstabelle', 'Tableau des lignes'],
            'PRINTD.ELEMENT.image' => ['Immagine / logo', 'Image / logo', 'Bild / Logo', 'Image / logo'],
            'PRINTD.ELEMENT.barcode' => ['Codice a barre', 'Barcode', 'Barcode', 'Code-barres'],
            'PRINTD.ELEMENT.qr_code' => ['Codice QR', 'QR code', 'QR-Code', 'Code QR'],
            'PRINTD.ELEMENT.container' => ['Contenitore condizionale', 'Conditional container', 'Bedingter Container', 'Conteneur conditionnel'],
            'PRINTD.ELEMENT.divider' => ['Linea di separazione', 'Divider', 'Trennlinie', 'Séparateur'],
            'PRINTD.ELEMENT.page_number' => ['Numerazione pagine', 'Page numbering', 'Seitennummerierung', 'Numérotation des pages'],
            'PRINTD.ELEMENT.swiss_qr_bill' => ['Sezione di pagamento QR-bill', 'QR-bill payment part', 'QR-Rechnung, Zahlteil', 'Section paiement QR-facture'],
            'PRINTD.ELEMENT.signature_box' => ['Riquadro firma', 'Signature box', 'Unterschriftsfeld', 'Cadre de signature'],
            'PRINTD.ELEMENT.legal_footer' => ['Piè di pagina legale', 'Legal footer', 'Rechtliche Fusszeile', 'Pied de page légal'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function categories(): array
    {
        $names = [
            'header' => ['Intestazione documento', 'Document header', 'Dokumentkopf', 'En-tête du document'],
            'customer' => ['Cliente / fornitore', 'Customer / supplier', 'Kunde / Lieferant', 'Client / fournisseur'],
            'company' => ['Azienda e marchio', 'Company and brand', 'Unternehmen und Marke', 'Entreprise et marque'],
            'lines' => ['Righe documento', 'Line items', 'Positionen', 'Lignes du document'],
            'vat' => ['Riepilogo IVA', 'VAT breakdown', 'MwSt-Aufschlüsselung', 'Récapitulatif TVA'],
            'totals' => ['Totali', 'Totals', 'Summen', 'Totaux'],
            'transport' => ['Trasporto / DDT', 'Transport / delivery note', 'Transport / Lieferschein', 'Transport / bon de livraison'],
            'payment' => ['Pagamento / QR', 'Payment / QR', 'Zahlung / QR', 'Paiement / QR'],
            'captions' => ['Didascalie nella lingua del destinatario', 'Captions in the recipient language', 'Beschriftungen in der Sprache des Empfängers', 'Libellés dans la langue du destinataire'],
            'legal' => ['Diciture legali', 'Legal notices', 'Rechtliche Hinweise', 'Mentions légales'],
            'page' => ['Pagina', 'Page', 'Seite', 'Page'],
            'label' => ['Etichetta', 'Label', 'Etikett', 'Étiquette'],
            'payslip' => ['Cedolino paga', 'Payslip', 'Lohnabrechnung', 'Fiche de paie'],
            'calculated' => ['Campi calcolati', 'Calculated fields', 'Berechnete Felder', 'Champs calculés'],
        ];
        $rows = [];

        foreach (BindingCatalog::CATEGORIES as $category) {
            $rows['PRINTD.CAT.'.$category] = $names[$category];
        }

        return $rows;
    }

    /**
     * One label per standard binding path, keyed by the translation key of the catalogue.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        $labels = [
            'Document.Number' => ['Numero documento', 'Document number', 'Dokumentnummer', 'Numéro du document'],
            'Document.Date' => ['Data documento', 'Document date', 'Dokumentdatum', 'Date du document'],
            'Document.DueDate' => ['Scadenza', 'Due date', 'Fälligkeitsdatum', 'Échéance'],
            'Document.Type' => ['Tipo documento', 'Document type', 'Dokumenttyp', 'Type de document'],
            'Document.Currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'Document.Language' => ['Lingua del documento', 'Document language', 'Dokumentsprache', 'Langue du document'],
            'Document.Notes' => ['Note', 'Notes', 'Bemerkungen', 'Remarques'],
            'Document.Reference' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'Document.SplitPayment' => ['Scissione dei pagamenti', 'Split payment', 'Split Payment', 'Paiement scindé'],
            'Document.StampDuty' => ['Bollo virtuale', 'Virtual stamp duty', 'Virtuelle Stempelsteuer', 'Timbre fiscal virtuel'],
            'Document.ReverseCharge' => ['Inversione contabile', 'Reverse charge', 'Reverse Charge', 'Autoliquidation'],
            'Document.Customer.Name' => ['Ragione sociale cliente', 'Customer name', 'Kundenname', 'Nom du client'],
            'Document.Customer.VatNumber' => ['Partita IVA cliente', 'Customer VAT number', 'MwSt-Nummer des Kunden', 'N° de TVA du client'],
            'Document.Customer.TaxCode' => ['Codice fiscale cliente', 'Customer tax code', 'Steuernummer des Kunden', 'Code fiscal du client'],
            'Document.Customer.SdiCode' => ['Codice destinatario SDI', 'SDI recipient code', 'SDI-Empfängercode', 'Code destinataire SDI'],
            'Document.Customer.Pec' => ['PEC cliente', 'Customer PEC', 'PEC des Kunden', 'PEC du client'],
            'Document.Customer.Address' => ['Indirizzo cliente', 'Customer address', 'Adresse des Kunden', 'Adresse du client'],
            'Document.Customer.Zip' => ['CAP cliente', 'Customer postal code', 'PLZ des Kunden', 'Code postal du client'],
            'Document.Customer.City' => ['Città cliente', 'Customer city', 'Ort des Kunden', 'Ville du client'],
            'Document.Customer.Country' => ['Paese cliente', 'Customer country', 'Land des Kunden', 'Pays du client'],
            'Document.Customer.Email' => ['E-mail cliente', 'Customer email', 'E-Mail des Kunden', 'E-mail du client'],
            'Company.Name' => ['Ragione sociale azienda', 'Company name', 'Firmenname', 'Raison sociale'],
            'Company.VatNumber' => ['Partita IVA azienda', 'Company VAT number', 'MwSt-Nummer des Unternehmens', 'N° de TVA de l’entreprise'],
            'Company.Address' => ['Indirizzo azienda', 'Company address', 'Firmenadresse', 'Adresse de l’entreprise'],
            'Company.Zip' => ['CAP azienda', 'Company postal code', 'PLZ des Unternehmens', 'Code postal de l’entreprise'],
            'Company.City' => ['Città azienda', 'Company city', 'Ort des Unternehmens', 'Ville de l’entreprise'],
            'Company.Country' => ['Paese azienda', 'Company country', 'Land des Unternehmens', 'Pays de l’entreprise'],
            'Company.Phone' => ['Telefono azienda', 'Company phone', 'Telefon des Unternehmens', 'Téléphone de l’entreprise'],
            'Company.Email' => ['E-mail azienda', 'Company email', 'E-Mail des Unternehmens', 'E-mail de l’entreprise'],
            'Brand.Name' => ['Nome del marchio', 'Brand name', 'Markenname', 'Nom de la marque'],
            'Brand.Logo' => ['Logo principale', 'Main logo', 'Hauptlogo', 'Logo principal'],
            'Brand.SecondaryLogo' => ['Logo secondario', 'Secondary logo', 'Zweites Logo', 'Logo secondaire'],
            'Brand.IbanChf' => ['IBAN in CHF', 'CHF IBAN', 'IBAN in CHF', 'IBAN en CHF'],
            'Brand.IbanEur' => ['IBAN in EUR', 'EUR IBAN', 'IBAN in EUR', 'IBAN en EUR'],
            'Brand.QrIban' => ['QR-IBAN', 'QR-IBAN', 'QR-IBAN', 'QR-IBAN'],
            'Line.Position' => ['Posizione riga', 'Line number', 'Positionsnummer', 'N° de ligne'],
            'Line.Description' => ['Descrizione riga', 'Line description', 'Positionsbeschreibung', 'Désignation de la ligne'],
            'Line.Quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'Line.Unit' => ['Unità di misura', 'Unit of measure', 'Masseinheit', 'Unité de mesure'],
            'Line.UnitPrice' => ['Prezzo unitario', 'Unit price', 'Einzelpreis', 'Prix unitaire'],
            'Line.TaxRate' => ['Aliquota IVA', 'VAT rate', 'MwSt-Satz', 'Taux de TVA'],
            'Line.Discount' => ['Sconto %', 'Discount %', 'Rabatt %', 'Remise %'],
            'Line.Total' => ['Totale riga', 'Line total', 'Positionssumme', 'Total de la ligne'],
            'Line.Natura' => ['Natura IVA (N1–N7)', 'VAT nature code (N1–N7)', 'MwSt-Natura-Code (N1–N7)', 'Code nature TVA (N1–N7)'],
            'Line.Batch' => ['Lotto', 'Batch', 'Charge', 'Lot'],
            'Vat.Description' => ['Descrizione IVA', 'VAT description', 'MwSt-Bezeichnung', 'Désignation TVA'],
            'Vat.Rate' => ['Aliquota', 'Rate', 'Satz', 'Taux'],
            'Vat.Taxable' => ['Imponibile', 'Taxable amount', 'Steuerbasis', 'Base imposable'],
            'Vat.Tax' => ['Imposta', 'VAT amount', 'MwSt-Betrag', 'Montant de TVA'],
            'Vat.Natura' => ['Natura IVA', 'VAT nature', 'MwSt-Natura', 'Nature TVA'],
            'Document.Totals.Net' => ['Totale imponibile', 'Net total', 'Nettosumme', 'Total net'],
            'Document.Totals.Discount' => ['Sconto totale', 'Total discount', 'Gesamtrabatt', 'Remise totale'],
            'Document.Totals.Tax' => ['Totale IVA', 'Total VAT', 'MwSt-Summe', 'Total TVA'],
            'Document.Totals.GrandTotal' => ['Totale documento', 'Grand total', 'Gesamtbetrag', 'Total général'],
            'Document.Totals.StampDutyAmount' => ['Importo bollo', 'Stamp duty amount', 'Stempelsteuerbetrag', 'Montant du timbre'],
            'Document.Totals.WithholdingAmount' => ['Ritenuta d’acconto', 'Withholding tax', 'Quellensteuer', 'Retenue à la source'],
            'Document.Totals.AmountDue' => ['Importo da pagare', 'Amount due', 'Zu zahlender Betrag', 'Montant à payer'],
            'Transport.Reason' => ['Causale del trasporto', 'Reason for transport', 'Transportgrund', 'Motif du transport'],
            'Transport.GoodsAppearance' => ['Aspetto esteriore dei beni', 'Appearance of the goods', 'Äusseres Erscheinungsbild der Güter', 'Aspect extérieur des biens'],
            'Transport.PackagesCount' => ['Numero colli', 'Number of packages', 'Anzahl Packstücke', 'Nombre de colis'],
            'Transport.GrossWeight' => ['Peso lordo', 'Gross weight', 'Bruttogewicht', 'Poids brut'],
            'Transport.NetWeight' => ['Peso netto', 'Net weight', 'Nettogewicht', 'Poids net'],
            'Transport.StartDateTime' => ['Data e ora inizio trasporto', 'Transport start date and time', 'Datum und Zeit des Transportbeginns', 'Date et heure de début du transport'],
            'Transport.Port' => ['Porto', 'Carriage terms', 'Frachtkosten (Porto)', 'Port'],
            'Transport.Carrier' => ['Vettore', 'Carrier', 'Frachtführer', 'Transporteur'],
            'Transport.LicensePlate' => ['Targa', 'License plate', 'Kennzeichen', 'Plaque d’immatriculation'],
            'Transport.DestinationAddress' => ['Indirizzo di destinazione', 'Destination address', 'Lieferadresse', 'Adresse de destination'],
            'Document.Payment.Method' => ['Metodo di pagamento', 'Payment method', 'Zahlungsart', 'Mode de paiement'],
            'Document.Payment.Terms' => ['Termini di pagamento', 'Payment terms', 'Zahlungsbedingungen', 'Conditions de paiement'],
            'Document.Payment.Iban' => ['IBAN di pagamento', 'Payment IBAN', 'Zahlungs-IBAN', 'IBAN de paiement'],
            'Document.Payment.Reference' => ['Riferimento di pagamento', 'Payment reference', 'Zahlungsreferenz', 'Référence de paiement'],
            'Payment.QrBill' => ['QR-bill svizzera', 'Swiss QR-bill', 'Schweizer QR-Rechnung', 'QR-facture suisse'],
            'Payment.Qr' => ['Codice QR di pagamento', 'Payment QR code', 'Zahlungs-QR-Code', 'Code QR de paiement'],
            'Legal.CourtesyDisclaimer' => ['Dicitura copia di cortesia', 'Courtesy copy disclaimer', 'Kulanzkopie-Hinweis', 'Mention de copie de courtoisie'],
            'Legal.SplitPaymentNotice' => ['Dicitura scissione dei pagamenti', 'Split payment notice', 'Split-Payment-Hinweis', 'Mention de paiement scindé'],
            'Legal.StampDutyNotice' => ['Dicitura bollo virtuale', 'Virtual stamp duty notice', 'Hinweis virtuelle Stempelsteuer', 'Mention du timbre virtuel'],
            'Page.Number' => ['Numero di pagina', 'Page number', 'Seitennummer', 'Numéro de page'],
            'Page.Total' => ['Pagine totali', 'Total pages', 'Seiten insgesamt', 'Nombre total de pages'],
            'Page.BroughtForwardLabel' => ['Dicitura riporto', 'Brought forward label', 'Beschriftung Übertrag', 'Libellé du report'],
            'Page.CarriedForwardLabel' => ['Dicitura segue', 'Carried forward label', 'Beschriftung Fortsetzung', 'Libellé « à suivre »'],
            'Label.Sku' => ['Codice articolo', 'Item code', 'Artikelnummer', 'Code article'],
            'Label.Description' => ['Descrizione etichetta', 'Label description', 'Etikettenbeschreibung', 'Désignation de l’étiquette'],
            'Label.Barcode' => ['Codice a barre etichetta', 'Label barcode', 'Etiketten-Barcode', 'Code-barres de l’étiquette'],
            'Label.Quantity' => ['Quantità etichetta', 'Label quantity', 'Etikettenmenge', 'Quantité de l’étiquette'],
            'Label.ShipToName' => ['Destinatario spedizione', 'Ship-to name', 'Lieferempfänger', 'Destinataire de l’expédition'],
            'Label.ShipToAddress' => ['Indirizzo di spedizione', 'Ship-to address', 'Lieferadresse', 'Adresse d’expédition'],
            'Label.TrackingCode' => ['Codice di tracking', 'Tracking code', 'Tracking-Code', 'Code de suivi'],
            'Payslip.EmployeeName' => ['Nome dipendente', 'Employee name', 'Name des Mitarbeitenden', 'Nom du salarié'],
            'Payslip.EmployeeCode' => ['Matricola', 'Employee code', 'Personalnummer', 'Matricule'],
            'Payslip.Period' => ['Periodo', 'Period', 'Zeitraum', 'Période'],
            'Payslip.Gross' => ['Retribuzione lorda', 'Gross pay', 'Bruttolohn', 'Salaire brut'],
            'Payslip.Deductions' => ['Trattenute', 'Deductions', 'Abzüge', 'Retenues'],
            'Payslip.Net' => ['Netto in busta', 'Net pay', 'Nettolohn', 'Salaire net'],
            'Payslip.PaymentDate' => ['Data di pagamento', 'Payment date', 'Zahlungsdatum', 'Date de paiement'],
        ];
        $rows = [];

        foreach (BindingCatalog::paths() as $path) {
            if (isset($labels[$path])) {
                $rows[BindingCatalog::translationKey($path)] = $labels[$path];
            }
        }

        return $rows;
    }
}
