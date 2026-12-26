// <copyright file="MigrationSchema.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.DataMigration;

/// <summary>The fields of every target entity, with their header aliases in several languages.</summary>
public static class MigrationSchema
{
    private static readonly IReadOnlyList<MigrationSchemaField> Contacts =
    [
        F("company_name", required: true, MigrationFieldType.Text, "Acme Sagl", 255, "ragione_sociale denominazione name firma company nome_azienda nom raison_sociale client_name vendor_name"),
        F("country", required: true, MigrationFieldType.Country, "CH", 2, "paese nazione land pays country_code id_paese"),
        F("vat_number", required: false, MigrationFieldType.ItalianVat, string.Empty, 30, "partita_iva piva p_iva vat mwst_nr id_fiscale_iva tva"),
        F("fiscal_code", required: false, MigrationFieldType.ItalianFiscalCode, string.Empty, 30, "codice_fiscale cf cod_fiscale tax_code"),
        F("uid_number", required: false, MigrationFieldType.SwissUid, "CHE-105.805.239", 30, "uid idi che_uid uid_nummer ide"),
        F("email", required: false, MigrationFieldType.Email, "info@acme.ch", 255, "e_mail mail posta_elettronica email_address"),
        F("phone", required: false, MigrationFieldType.Text, "091 555 01 00", 50, "telefono tel telefon mobile"),
        F("iban", required: false, MigrationFieldType.Iban, "CH9300762011623852957", 34, "conto_bancario bank_iban"),
        F("qr_iban", required: false, MigrationFieldType.QrIban, "CH4431999123000889012", 34, "qriban swiss_qr_iban"),
        F("sdi_code", required: false, MigrationFieldType.Text, string.Empty, 7, "codice_sdi codice_destinatario sdi"),
        F("pec", required: false, MigrationFieldType.Email, string.Empty, 255, "pec_email"),
        F("street", required: false, MigrationFieldType.Text, "Via Nassa 21", 255, "indirizzo via address strasse rue adresse"),
        F("postal_code", required: false, MigrationFieldType.Text, "6900", 20, "cap plz zip npa code_postal"),
        F("city", required: false, MigrationFieldType.Text, "Lugano", 255, "citta comune ort ville localita"),
        F("payment_terms_days", required: false, MigrationFieldType.Days, "30", 4, "giorni_pagamento payment_terms zahlungsfrist delai_paiement"),
    ];

    private static readonly Dictionary<string, IReadOnlyList<MigrationSchemaField>> Fields = new(StringComparer.Ordinal)
    {
        [MigrationEntities.ChartOfAccounts] =
        [
            F("code", required: true, MigrationFieldType.Text, "1020", 50, "account_code conto codice_conto numero_conto kto konto kontonummer account nr"),
            F("name", required: true, MigrationFieldType.Text, "Banca UBS CHF", 255, "account_name descrizione nome_conto bezeichnung kontobezeichnung libelle"),
            F("type", required: true, MigrationFieldType.Choice, "asset", 20, "account_type tipo sezione bclass klasse categorie gr") with { Accepted = LedgerAccountTypes.All },
            F("currency", required: false, MigrationFieldType.Currency, "CHF", 3, "valuta divisa waehrung monnaie"),
            F("parent_code", required: false, MigrationFieldType.Text, string.Empty, 50, "mastro gruppo gruppe parent oberkonto"),
            F("standard", required: false, MigrationFieldType.Text, "ch_kmu", 50, "piano_conti chart_standard"),
        ],
        [MigrationEntities.Customers] = Contacts,
        [MigrationEntities.Vendors] = Contacts,
        [MigrationEntities.Products] =
        [
            F("sku", required: true, MigrationFieldType.Text, "SKU-1001", 50, "codice codice_articolo code default_code artikelnummer reference cod"),
            F("name", required: true, MigrationFieldType.Text, "Consulenza ERP", 255, "nome articolo bezeichnung product_name nom titolo"),
            F("description", required: false, MigrationFieldType.Text, "Servizio di consulenza", 2000, "descrizione beschreibung notes"),
            F("unit_measure", required: false, MigrationFieldType.Text, "H", 20, "um unita_misura uom einheit unite"),
            F("sale_price", required: true, MigrationFieldType.Amount, "150.00", 20, "prezzo_vendita prezzo list_price verkaufspreis prix_vente price"),
            F("cost_price", required: false, MigrationFieldType.Amount, "80.00", 20, "prezzo_acquisto costo standard_price einkaufspreis prix_achat"),
            F("tax_rate", required: false, MigrationFieldType.Rate, "8.10", 10, "aliquota_iva iva mwst tva vat_rate"),
            F("barcode", required: false, MigrationFieldType.Text, "7612345678900", 50, "ean gtin codice_barre"),
        ],
        [MigrationEntities.Employees] =
        [
            F("email", required: true, MigrationFieldType.Email, "mario.rossi@acme.ch", 255, "work_email email_aziendale e_mail mail"),
            F("first_name", required: true, MigrationFieldType.Text, "Mario", 100, "nome vorname prenom"),
            F("last_name", required: true, MigrationFieldType.Text, "Rossi", 100, "cognome nachname nom"),
            F("social_security_number", required: false, MigrationFieldType.Text, "756.1234.5678.97", 30, "avs ahv ahv_nummer nss numero_avs"),
            F("fiscal_code", required: false, MigrationFieldType.ItalianFiscalCode, string.Empty, 30, "codice_fiscale cf"),
            F("hire_date", required: true, MigrationFieldType.Date, "2025-01-01", 30, "data_assunzione eintrittsdatum date_entree"),
            F("base_salary", required: false, MigrationFieldType.Amount, "6500.00", 20, "stipendio_base ral lohn bruttolohn salaire_brut"),
            F("currency", required: false, MigrationFieldType.Currency, "CHF", 3, "valuta waehrung monnaie"),
            F("iban", required: false, MigrationFieldType.Iban, "CH9300762011623852957", 34, "conto_stipendio bank_iban"),
        ],
        [MigrationEntities.OpeningGlBalances] =
        [
            F("entry_date", required: true, MigrationFieldType.Date, "2026-01-01", 30, "data data_registrazione datum date posting_date"),
            F("account_code", required: true, MigrationFieldType.Text, "1020", 50, "conto codice_conto konto kt_soll account conto_dare"),
            F("description", required: true, MigrationFieldType.Text, "Saldo apertura Banca", 255, "descrizione causale buchungstext libelle text"),
            F("debit_amount", required: false, MigrationFieldType.Amount, "10000.00", 20, "dare soll debit importo_dare importo"),
            F("credit_amount", required: false, MigrationFieldType.Amount, "0.00", 20, "avere haben credit importo_avere"),
            F("currency", required: false, MigrationFieldType.Currency, "CHF", 3, "valuta waehrung monnaie"),
            F("document_number", required: false, MigrationFieldType.Text, "OPEN-2026", 50, "numero_documento beleg belegnummer doc piece"),
        ],
        [MigrationEntities.OpenArApItems] =
        [
            F("ledger_side", required: true, MigrationFieldType.Choice, "AR", 2, "tipo_partita side ar_ap sezionale") with { Accepted = ["AR", "AP"] },
            F("counterparty_name", required: true, MigrationFieldType.Text, "Cliente Alpha Srl", 255, "controparte ragione_sociale cliente_fornitore partner name"),
            F("counterparty_tax_id", required: false, MigrationFieldType.Text, "01234567897", 30, "partita_iva piva uid tax_id"),
            F("document_number", required: true, MigrationFieldType.Text, "FT-2025-098", 100, "numero_documento numero_fattura rechnungsnummer invoice_number"),
            F("posting_date", required: true, MigrationFieldType.Date, "2025-12-15", 30, "data_documento data_fattura rechnungsdatum date"),
            F("due_date", required: true, MigrationFieldType.Date, "2026-01-15", 30, "data_scadenza scadenza faelligkeit echeance"),
            F("original_amount", required: true, MigrationFieldType.Amount, "1220.00", 20, "importo_originale totale_documento betrag amount"),
            F("open_amount", required: true, MigrationFieldType.Amount, "1220.00", 20, "importo_aperto residuo offener_betrag balance"),
            F("currency", required: false, MigrationFieldType.Currency, "EUR", 3, "valuta waehrung monnaie"),
        ],
        [MigrationEntities.HistoricalInvoices] =
        [
            F("direction", required: true, MigrationFieldType.Choice, "active", 10, "direzione tipo_ciclo active_passive") with { Accepted = ["active", "passive"] },
            F("invoice_number", required: true, MigrationFieldType.Text, "FT-2025-001", 100, "numero numero_fattura rechnungsnummer number nr"),
            F("date", required: true, MigrationFieldType.Date, "2025-03-10", 30, "data data_fattura rechnungsdatum invoice_date"),
            F("due_date", required: false, MigrationFieldType.Date, "2025-04-09", 30, "data_scadenza scadenza faelligkeit"),
            F("counterparty_name", required: true, MigrationFieldType.Text, "Beta Srl", 255, "cliente fornitore ragione_sociale partner_name name"),
            F("counterparty_vat", required: false, MigrationFieldType.Text, "01234567897", 30, "partita_iva piva uid vat_number"),
            F("counterparty_country", required: false, MigrationFieldType.Country, "IT", 2, "paese country"),
            F("currency", required: false, MigrationFieldType.Currency, "EUR", 3, "valuta divisa waehrung"),
            F("total_net", required: true, MigrationFieldType.Amount, "1000.00", 20, "imponibile netto net_amount amount_untaxed"),
            F("total_tax", required: true, MigrationFieldType.Amount, "220.00", 20, "iva imposta mwst tax_amount amount_tax"),
            F("total_gross", required: true, MigrationFieldType.Amount, "1220.00", 20, "totale lordo brutto total_amount amount_total"),
            F("line_description", required: false, MigrationFieldType.Text, "Consulenza tecnica", 1000, "descrizione_riga descrizione oggetto"),
        ],
    };

    /// <summary>Gets the fields of an entity.</summary>
    /// <param name="entity">The entity code.</param>
    /// <returns>The fields; empty for an unknown entity.</returns>
    public static IReadOnlyList<MigrationSchemaField> Of(string entity) => Fields.GetValueOrDefault(entity) ?? [];

    private static MigrationSchemaField F(string field, bool required, MigrationFieldType type, string sample, int maxLength, string aliases) =>
        new(field, required, type, sample, maxLength, aliases.Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
