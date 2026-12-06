import json

p = r"C:\Users\david\source\repos\FatturaFacile.Api.w5\FatturaFacile.Infrastructure\Persistence\Seeding\Data\translations\buying-sourcing.json"
data = json.load(open(p, encoding="utf-8"))
keys = ["rfqs_listed", "rfq_created", "rfq_retrieved", "rfq_updated", "rfq_published", "rfq_deadline_extended", "rfq_comparison",
        "rfq_quote_recorded", "rfq_awarded", "rfq_cancelled", "rfq_attachment_stored", "rfq_attachment_updated",
        "rfq_attachment_deleted", "rfq_portal_retrieved", "rfq_portal_bid_received", "rfq_portal_declined", "rfq_portal_invalid", "rfq_portal_gone"]
texts = {
    "en": ["Requests for quotation retrieved successfully", "Request for quotation created", "Request for quotation retrieved successfully",
           "Request for quotation updated", "Request for quotation published", "Deadline extended", "Comparison computed", "Quote recorded",
           "Request for quotation awarded", "Request for quotation cancelled", "Attachment uploaded", "Attachment updated", "Attachment deleted",
           "Request for quotation retrieved successfully", "Bid received", "Invitation declined", "This link is not valid",
           "This link has expired or the request is closed"],
    "it-IT": ["Richieste di offerta recuperate con successo", "Richiesta di offerta creata", "Richiesta di offerta recuperata con successo",
              "Richiesta di offerta aggiornata", "Richiesta di offerta pubblicata", "Scadenza prorogata", "Confronto calcolato", "Offerta registrata",
              "Richiesta di offerta aggiudicata", "Richiesta di offerta annullata", "Allegato caricato", "Allegato aggiornato", "Allegato eliminato",
              "Richiesta di offerta recuperata con successo", "Offerta ricevuta", "Invito rifiutato", "Questo link non è valido",
              "Questo link è scaduto o la richiesta è chiusa"],
    "de-CH": ["Offertanfragen erfolgreich abgerufen", "Offertanfrage erstellt", "Offertanfrage erfolgreich abgerufen", "Offertanfrage aktualisiert",
              "Offertanfrage veröffentlicht", "Frist verlängert", "Vergleich berechnet", "Offerte erfasst", "Offertanfrage vergeben",
              "Offertanfrage storniert", "Anhang hochgeladen", "Anhang aktualisiert", "Anhang gelöscht", "Offertanfrage erfolgreich abgerufen",
              "Offerte erhalten", "Einladung abgelehnt", "Dieser Link ist ungültig", "Dieser Link ist abgelaufen oder die Anfrage ist geschlossen"],
    "fr-CH": ["Demandes d'offre récupérées avec succès", "Demande d'offre créée", "Demande d'offre récupérée avec succès", "Demande d'offre mise à jour",
              "Demande d'offre publiée", "Échéance prolongée", "Comparaison calculée", "Offre enregistrée", "Demande d'offre attribuée",
              "Demande d'offre annulée", "Pièce jointe téléversée", "Pièce jointe mise à jour", "Pièce jointe supprimée",
              "Demande d'offre récupérée avec succès", "Offre reçue", "Invitation refusée", "Ce lien n'est pas valide",
              "Ce lien a expiré ou la demande est clôturée"],
}
texts["it-CH"] = texts["it-IT"]
for locale, values in texts.items():
    for key, value in zip(keys, values):
        data[locale]["buying.messages." + key] = value
json.dump(data, open(p, "w", encoding="utf-8"), ensure_ascii=False, indent=2)
print({k: len(v) for k, v in data.items()})
